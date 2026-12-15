using InvoiceManager.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InvoiceManager.Services.Household.Engines
{
    public interface IHouseholdPITEngine
    {
        HouseholdPitCalculationResult CalculatePitByRevenueMethod(
            IEnumerable<HouseholdRevenueEntry> entries,
            IDictionary<string, decimal> industryPitRates,
            decimal annualExemptionThreshold = 500000000m,
            decimal previouslyUsedExemption = 0m,
            bool isExempt = false);

        HouseholdPitCalculationResult CalculatePitByNetIncomeMethod(
            decimal totalRevenue,
            decimal approvedExpenses,
            decimal pitRate = 15m,
            decimal totalWithheldPit = 0m,
            bool isExempt = false);
    }

    public class HouseholdPitCalculationResult
    {
        public string MethodCode { get; set; } = string.Empty;
        public decimal TotalGrossRevenue { get; set; }
        public decimal TotalTaxableRevenue { get; set; }
        public decimal TotalApprovedExpenses { get; set; }
        public decimal NetTaxableIncome { get; set; }
        public decimal ApplicablePitRate { get; set; }
        public decimal TotalPitPayable { get; set; }
        public decimal TotalWithheldPit { get; set; }
        public decimal RemainingPitToPay { get; set; }
        public decimal ExemptionDeductionUsed { get; set; }
        public List<HouseholdIndustryTaxBreakdown> IndustryBreakdowns { get; set; } = new();
    }

    /// <summary>
    /// Engine tính thuế Thu nhập cá nhân (TNCN) cho hộ kinh doanh
    /// Hỗ trợ cả 2 phương pháp: Tỷ lệ trên doanh thu & Doanh thu trừ chi phí (15%, 17%, 20%)
    /// </summary>
    public class HouseholdPITEngine : IHouseholdPITEngine
    {
        public HouseholdPitCalculationResult CalculatePitByRevenueMethod(
            IEnumerable<HouseholdRevenueEntry> entries,
            IDictionary<string, decimal> industryPitRates,
            decimal annualExemptionThreshold = 500000000m,
            decimal previouslyUsedExemption = 0m,
            bool isExempt = false)
        {
            var result = new HouseholdPitCalculationResult
            {
                MethodCode = "PP1_TyLe"
            };

            decimal grossTotal = entries.Sum(e => e.GrossRevenue);
            decimal taxableTotal = entries.Sum(e => e.TaxableRevenue);
            result.TotalGrossRevenue = grossTotal;
            result.TotalTaxableRevenue = taxableTotal;

            if (isExempt || grossTotal <= annualExemptionThreshold)
            {
                result.TotalPitPayable = 0;
                result.TotalWithheldPit = 0;
                result.RemainingPitToPay = 0;
                result.ExemptionDeductionUsed = Math.Min(taxableTotal, annualExemptionThreshold);
                foreach (var grp in entries.GroupBy(e => e.IndustryCode ?? "HOATDONGKHAC"))
                {
                    decimal rate = industryPitRates != null && industryPitRates.TryGetValue(grp.Key, out decimal r) ? r : (grp.FirstOrDefault()?.PitRate ?? 0);
                    result.IndustryBreakdowns.Add(new HouseholdIndustryTaxBreakdown
                    {
                        IndustryCode = grp.Key,
                        GrossRevenue = grp.Sum(e => e.GrossRevenue),
                        TaxableRevenue = grp.Sum(e => e.TaxableRevenue),
                        PitRate = rate,
                        PitAmount = 0m,
                        WithheldPit = 0m
                    });
                }
                return result;
            }

            // Phân bổ mức trừ 500tr không trùng lặp qua các ngành nghề (ưu tiên ngành có thuế suất cao nhất trước hoặc theo thứ tự)
            decimal remainingExemption = Math.Max(0, annualExemptionThreshold - previouslyUsedExemption);
            decimal totalExemptionUsed = 0;

            var grouped = entries.GroupBy(e => e.IndustryCode ?? "HOATDONGKHAC")
                .OrderByDescending(g => industryPitRates.TryGetValue(g.Key, out decimal r) ? r : g.FirstOrDefault()?.PitRate ?? 0);

            decimal totalPit = 0;
            decimal totalWithheld = 0;

            foreach (var grp in grouped)
            {
                string indCode = grp.Key;
                decimal grpRevenue = grp.Sum(e => e.TaxableRevenue);

                decimal rate = 0;
                if (industryPitRates != null && industryPitRates.TryGetValue(indCode, out decimal r))
                {
                    rate = r;
                }
                else
                {
                    rate = grp.FirstOrDefault()?.PitRate ?? 0;
                }

                // Trừ ngưỡng miễn thuế vào doanh thu tính thuế
                decimal deduction = Math.Min(grpRevenue, remainingExemption);
                remainingExemption -= deduction;
                totalExemptionUsed += deduction;

                decimal netRevenueToTax = Math.Max(0, grpRevenue - deduction);
                decimal pit = Math.Round(netRevenueToTax * (rate / 100m), 0, MidpointRounding.AwayFromZero);
                decimal withheld = grp.Where(e => e.IsThirdPartyWithheld).Sum(e => e.WithheldPitAmount);

                totalPit += pit;
                totalWithheld += withheld;

                result.IndustryBreakdowns.Add(new HouseholdIndustryTaxBreakdown
                {
                    IndustryCode = indCode,
                    GrossRevenue = grp.Sum(e => e.GrossRevenue),
                    TaxableRevenue = grpRevenue,
                    PitRate = rate,
                    PitAmount = pit,
                    WithheldPit = withheld
                });
            }

            result.ExemptionDeductionUsed = totalExemptionUsed;
            result.TotalPitPayable = totalPit;
            result.TotalWithheldPit = totalWithheld;
            result.RemainingPitToPay = Math.Max(0, totalPit - totalWithheld);

            return result;
        }

        public HouseholdPitCalculationResult CalculatePitByNetIncomeMethod(
            decimal totalRevenue,
            decimal approvedExpenses,
            decimal pitRate = 15m,
            decimal totalWithheldPit = 0m,
            bool isExempt = false)
        {
            var result = new HouseholdPitCalculationResult
            {
                MethodCode = pitRate >= 20m ? "PP3_ChiPhi_Tren50Ty" : (pitRate >= 17m ? "PP3_ChiPhi" : "PP2_ChiPhi"),
                TotalGrossRevenue = totalRevenue,
                TotalTaxableRevenue = totalRevenue,
                TotalApprovedExpenses = approvedExpenses,
                ApplicablePitRate = pitRate
            };

            if (isExempt)
            {
                result.NetTaxableIncome = 0;
                result.TotalPitPayable = 0;
                result.RemainingPitToPay = 0;
                return result;
            }

            // Thu nhập tính thuế = Doanh thu - Chi phí hợp lý được trừ
            decimal netIncome = Math.Max(0, totalRevenue - approvedExpenses);
            result.NetTaxableIncome = netIncome;

            decimal pitPayable = Math.Round(netIncome * (pitRate / 100m), 0, MidpointRounding.AwayFromZero);
            result.TotalPitPayable = pitPayable;
            result.TotalWithheldPit = totalWithheldPit;
            result.RemainingPitToPay = Math.Max(0, pitPayable - totalWithheldPit);

            return result;
        }
    }
}

