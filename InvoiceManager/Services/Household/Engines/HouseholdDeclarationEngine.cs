using InvoiceManager.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InvoiceManager.Services.Household.Engines
{
    public interface IHouseholdDeclarationEngine
    {
        HouseholdDeclarationModel BuildDeclaration(
            HouseholdBusinessProfile profile,
            IEnumerable<HouseholdRevenueEntry> revenues,
            IEnumerable<HouseholdExpenseItem> expenses,
            string formCode, // "01/CNKD" hoặc "01/TKN-CNKD"
            string periodType, // "Quarter", "Month", "Year"
            int periodNumber,
            int year,
            IDictionary<string, decimal> industryVatRates,
            IDictionary<string, decimal> industryPitRates);
    }

    public class HouseholdDeclarationModel
    {
        public string FormCode { get; set; } = "01/CNKD";
        public string LegalBasis { get; set; } = "Thông tư 152/2025/TT-BTC";
        public string HouseholdName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string TaxCode { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string TaxAuthority { get; set; } = string.Empty;
        public string PeriodType { get; set; } = "Quarter";
        public int PeriodNumber { get; set; } = 1;
        public int Year { get; set; } = 2026;
        public bool IsFirstSubmission { get; set; } = true;
        public int AdditionalTimes { get; set; } = 0;

        // Tổng hợp nghĩa vụ
        public decimal TotalGrossRevenue { get; set; }
        public decimal TotalTaxableRevenue { get; set; }
        public decimal TotalVatPayable { get; set; }
        public decimal TotalPitPayable { get; set; }
        public decimal TotalWithheldTax { get; set; }
        public decimal RemainingVatToPay { get; set; }
        public decimal RemainingPitToPay { get; set; }

        public List<HouseholdIndustryTaxBreakdown> IndustryBreakdowns { get; set; } = new();
        public List<HouseholdBankAccountAnnex> BankAccounts { get; set; } = new(); // 01/BK-STK
        public List<HouseholdInventoryItemSummary> InventoryAnnex { get; set; } = new(); // 01/BK-HTK
    }

    public class HouseholdBankAccountAnnex
    {
        public string BankName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountHolder { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
    }

    /// <summary>
    /// Engine lập Tờ khai thuế Hộ kinh doanh (Mẫu 01/CNKD & 01/TKN-CNKD) theo Thông tư 152/2025/TT-BTC
    /// </summary>
    public class HouseholdDeclarationEngine : IHouseholdDeclarationEngine
    {
        private readonly IHouseholdVATEngine _vatEngine;
        private readonly IHouseholdPITEngine _pitEngine;
        private readonly IHouseholdTaxClassificationEngine _classificationEngine;

        public HouseholdDeclarationEngine(
            IHouseholdVATEngine vatEngine,
            IHouseholdPITEngine pitEngine,
            IHouseholdTaxClassificationEngine classificationEngine)
        {
            _vatEngine = vatEngine;
            _pitEngine = pitEngine;
            _classificationEngine = classificationEngine;
        }

        public HouseholdDeclarationModel BuildDeclaration(
            HouseholdBusinessProfile profile,
            IEnumerable<HouseholdRevenueEntry> revenues,
            IEnumerable<HouseholdExpenseItem> expenses,
            string formCode,
            string periodType,
            int periodNumber,
            int year,
            IDictionary<string, decimal> industryVatRates,
            IDictionary<string, decimal> industryPitRates)
        {
            var model = new HouseholdDeclarationModel
            {
                FormCode = formCode,
                HouseholdName = profile?.TaxAccount?.CompanyName ?? profile?.OwnerName ?? "HỘ KINH DOANH",
                OwnerName = profile?.OwnerName ?? "",
                TaxCode = profile?.TaxAccount?.TaxCode ?? profile?.IdNumber ?? "",
                Address = profile?.TaxAccount?.Address ?? "",
                TaxAuthority = profile?.TaxAuthority ?? "",
                PeriodType = periodType,
                PeriodNumber = periodNumber,
                Year = year
            };

            // Xác định phân loại và điều kiện miễn thuế
            var classification = _classificationEngine.ClassifyHousehold(profile!, revenues, new DateTime(year, 1, 1), periodType);
            bool isExempt = classification.IsExempt;

            // 1. Tính thuế GTGT
            var vatResult = _vatEngine.CalculateVat(revenues, industryVatRates, isExempt);
            model.TotalGrossRevenue = vatResult.TotalGrossRevenue;
            model.TotalTaxableRevenue = vatResult.TotalTaxableRevenue;
            model.TotalVatPayable = vatResult.TotalVatPayable;
            model.RemainingVatToPay = vatResult.RemainingVatToPay;
            model.IndustryBreakdowns = vatResult.IndustryBreakdowns;

            // 2. Tính thuế TNCN
            HouseholdPitCalculationResult pitResult;
            if (profile?.SelectedMethod == "PP2_ChiPhi" || profile?.SelectedMethod == "PP3_ChiPhi" || profile?.SelectedMethod == "PP3_ChiPhi_Tren50Ty")
            {
                decimal approvedExp = expenses.Where(e => e.VerificationStatus == "Approved").Sum(e => e.Amount);
                decimal pitRate = classification.ApplicablePitRate;
                decimal withheldPit = revenues.Where(r => r.IsThirdPartyWithheld).Sum(r => r.WithheldPitAmount);
                pitResult = _pitEngine.CalculatePitByNetIncomeMethod(model.TotalTaxableRevenue, approvedExp, pitRate, withheldPit, isExempt);
            }
            else
            {
                decimal periodDeduction = (profile?.DeductionThresholdAnnual ?? 500000000m) / (string.Equals(periodType, "Year", StringComparison.OrdinalIgnoreCase) ? 1m : 4m);
                pitResult = _pitEngine.CalculatePitByRevenueMethod(revenues, industryPitRates, periodDeduction, 0m, isExempt);
            }

            model.TotalPitPayable = pitResult.TotalPitPayable;
            model.RemainingPitToPay = pitResult.RemainingPitToPay;
            model.TotalWithheldTax = vatResult.TotalWithheldVat + pitResult.TotalWithheldPit;

            // Gắn thông tin tài khoản ngân hàng phụ lục 01/BK-STK
            if (profile?.RevenueChannels != null)
            {
                foreach (var ch in profile.RevenueChannels.Where(c => c.ChannelType == "BankTransfer"))
                {
                    model.BankAccounts.Add(new HouseholdBankAccountAnnex
                    {
                        BankName = ch.ChannelName,
                        AccountNumber = ch.AccountNumberOrShopId,
                        AccountHolder = profile.OwnerName,
                        Branch = ""
                    });
                }
            }

            return model;
        }
    }
}

