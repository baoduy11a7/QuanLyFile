using InvoiceManager.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InvoiceManager.Services.Household.Engines
{
    public interface IHouseholdVATEngine
    {
        HouseholdVatCalculationResult CalculateVat(
            IEnumerable<HouseholdRevenueEntry> entries,
            IDictionary<string, decimal> industryRates,
            bool isExempt = false);
    }

    public class HouseholdVatCalculationResult
    {
        public decimal TotalGrossRevenue { get; set; }
        public decimal TotalTaxableRevenue { get; set; }
        public decimal TotalVatPayable { get; set; }
        public decimal TotalWithheldVat { get; set; }
        public decimal RemainingVatToPay { get; set; }
        public List<HouseholdIndustryTaxBreakdown> IndustryBreakdowns { get; set; } = new();
    }

    public class HouseholdIndustryTaxBreakdown
    {
        public string IndustryCode { get; set; } = string.Empty;
        public string IndustryName { get; set; } = string.Empty;
        public decimal GrossRevenue { get; set; }
        public decimal TaxableRevenue { get; set; }
        public decimal VatRate { get; set; }
        public decimal VatAmount { get; set; }
        public decimal PitRate { get; set; }
        public decimal PitAmount { get; set; }
        public decimal WithheldVat { get; set; }
        public decimal WithheldPit { get; set; }
    }

    /// <summary>
    /// Engine tính thuế GTGT cho hộ kinh doanh theo phương pháp trực tiếp trên doanh thu
    /// Tuyệt đối dùng Decimal arithmetic, tuân thủ Thông tư 40/2021/TT-BTC & Thông tư 152/2025/TT-BTC
    /// </summary>
    public class HouseholdVATEngine : IHouseholdVATEngine
    {
        public HouseholdVatCalculationResult CalculateVat(
            IEnumerable<HouseholdRevenueEntry> entries,
            IDictionary<string, decimal> industryRates,
            bool isExempt = false)
        {
            var result = new HouseholdVatCalculationResult();

            if (isExempt)
            {
                result.TotalGrossRevenue = entries.Sum(e => e.GrossRevenue);
                result.TotalTaxableRevenue = 0;
                result.TotalVatPayable = 0;
                result.TotalWithheldVat = 0;
                result.RemainingVatToPay = 0;
                return result;
            }

            // Nhóm theo ngành nghề
            var grouped = entries.GroupBy(e => e.IndustryCode ?? "HOATDONGKHAC");

            decimal totalGross = 0;
            decimal totalTaxable = 0;
            decimal totalVat = 0;
            decimal totalWithheld = 0;

            foreach (var grp in grouped)
            {
                string indCode = grp.Key;
                // Nếu giao dịch đã có cờ IsFromInvoice thì kiểm tra đối soát, ở đây tính theo TaxableRevenue
                decimal grpGross = grp.Sum(e => e.GrossRevenue);
                decimal grpTaxable = grp.Sum(e => e.TaxableRevenue);

                decimal rate = 0;
                if (industryRates != null && industryRates.TryGetValue(indCode, out decimal r))
                {
                    rate = r;
                }
                else
                {
                    // Lấy rate từ bản ghi đầu tiên nếu không có dictionary
                    rate = grp.FirstOrDefault()?.VatRate ?? 0;
                }

                // Thuế GTGT = Doanh thu tính thuế * Tỷ lệ % GTGT
                decimal vat = Math.Round(grpTaxable * (rate / 100m), 0, MidpointRounding.AwayFromZero);
                decimal withheld = grp.Where(e => e.IsThirdPartyWithheld).Sum(e => e.WithheldVatAmount);

                totalGross += grpGross;
                totalTaxable += grpTaxable;
                totalVat += vat;
                totalWithheld += withheld;

                result.IndustryBreakdowns.Add(new HouseholdIndustryTaxBreakdown
                {
                    IndustryCode = indCode,
                    GrossRevenue = grpGross,
                    TaxableRevenue = grpTaxable,
                    VatRate = rate,
                    VatAmount = vat,
                    WithheldVat = withheld
                });
            }

            result.TotalGrossRevenue = totalGross;
            result.TotalTaxableRevenue = totalTaxable;
            result.TotalVatPayable = totalVat;
            result.TotalWithheldVat = totalWithheld;
            result.RemainingVatToPay = Math.Max(0, totalVat - totalWithheld);

            return result;
        }
    }
}

