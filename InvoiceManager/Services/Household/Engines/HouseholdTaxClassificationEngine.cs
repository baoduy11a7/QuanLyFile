using InvoiceManager.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InvoiceManager.Services.Household.Engines
{
    public interface IHouseholdTaxClassificationEngine
    {
        HouseholdClassificationResult ClassifyHousehold(
            HouseholdBusinessProfile profile,
            IEnumerable<HouseholdRevenueEntry> allLocationsRevenue,
            DateTime currentTaxYearDate,
            string periodType = "Year");
    }

    public class HouseholdClassificationResult
    {
        public string RecommendedGroup { get; set; } = string.Empty;
        public string RecommendedMethod { get; set; } = string.Empty;
        public decimal TotalAnnualRevenue { get; set; }
        public decimal AdjustedExemptionThreshold { get; set; }
        public decimal ApplicablePitRate { get; set; }
        public bool IsExempt { get; set; }
        public bool IsMethodLockedByStabilityRule { get; set; }
        public int RemainingStabilityYears { get; set; }
        public List<string> SpecialObligations { get; set; } = new();
        public List<string> RequiredLedgerCodes { get; set; } = new();
        public string Explanation { get; set; } = string.Empty;
    }

    /// <summary>
    /// Engine phân loại hộ kinh doanh và xác định nghĩa vụ thuế tự động
    /// Dựa trên tổng doanh thu toàn bộ hoạt động (đa địa điểm, đa kênh, đa ngành)
    /// </summary>
    public class HouseholdTaxClassificationEngine : IHouseholdTaxClassificationEngine
    {
        public HouseholdClassificationResult ClassifyHousehold(
            HouseholdBusinessProfile profile,
            IEnumerable<HouseholdRevenueEntry> allLocationsRevenue,
            DateTime currentTaxYearDate,
            string periodType = "Year")
        {
            var result = new HouseholdClassificationResult();

            // Tổng hợp doanh thu của TOÀN BỘ các địa điểm, không lấy 1 cửa hàng đại diện
            decimal totalRevenue = allLocationsRevenue.Sum(e => e.TaxableRevenue);
            if (totalRevenue == 0)
            {
                totalRevenue = profile.EstimatedAnnualRevenue > 0
                    ? profile.EstimatedAnnualRevenue
                    : profile.PreviousYearRevenue;
            }
            result.TotalAnnualRevenue = totalRevenue;

            // Xử lý hộ mới kinh doanh: phân bổ ngưỡng 500tr theo số tháng hoạt động trong năm
            decimal baseThreshold = profile.DeductionThresholdAnnual > 0 ? profile.DeductionThresholdAnnual : 500000000m;
            decimal adjustedThreshold = baseThreshold;

            if (profile.BusinessStartDate.HasValue && profile.BusinessStartDate.Value.Year == currentTaxYearDate.Year)
            {
                int activeMonths = Math.Max(1, 12 - profile.BusinessStartDate.Value.Month + 1);
                adjustedThreshold = Math.Round(baseThreshold * activeMonths / 12m, 0);
                result.SpecialObligations.Add($"Hộ mới kinh doanh từ tháng {profile.BusinessStartDate.Value.Month}/{profile.BusinessStartDate.Value.Year}: Ngưỡng miễn thuế phân bổ cho {activeMonths} tháng là {adjustedThreshold:N0} đ.");
            }

            result.AdjustedExemptionThreshold = adjustedThreshold;

            // Xử lý hộ ngừng kinh doanh
            if (string.Equals(profile.BusinessStatus, "TemporarilyCeased", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(profile.BusinessStatus, "Ceased", StringComparison.OrdinalIgnoreCase))
            {
                result.SpecialObligations.Add("Hộ kinh doanh đang tạm ngừng / ngừng kinh doanh: Miễn nộp tờ khai định kỳ trong thời gian tạm ngừng theo quy định của Luật Quản lý thuế.");
            }

            // Xử lý TMĐT và Khấu trừ nộp thay
            if (profile.HasECommerce)
            {
                result.SpecialObligations.Add("Bán hàng qua Sàn TMĐT: Phải cung cấp thông tin tài khoản sàn, đối chiếu số liệu sàn báo cáo CQT theo NĐ 91/2022/NĐ-CP.");
            }
            if (profile.HasThirdPartyWithholding)
            {
                result.SpecialObligations.Add("Có đối tác / sàn khấu trừ và nộp thuế thay: Cần thu thập chứng từ khấu trừ thuế để cấn trừ vào số thuế phải nộp.");
            }

            // Xác định nhóm doanh thu
            if (totalRevenue <= adjustedThreshold)
            {
                result.RecommendedGroup = "Nhom1";
                result.RecommendedMethod = "MienThue";
                result.ApplicablePitRate = 0m;
                result.IsExempt = true;
                result.RequiredLedgerCodes = new List<string> { "S1a-HKD" };
                result.Explanation = $"Doanh thu {totalRevenue:N0} đ không quá ngưỡng miễn thuế ({adjustedThreshold:N0} đ): Không phải nộp thuế GTGT & TNCN.";
            }
            else if (totalRevenue <= 3000000000m) // 500tr - 3 tỷ
            {
                result.RecommendedGroup = "Nhom2";
                // Nếu người dùng đã chọn PP2 thì giữ PP2, mặc định PP1
                result.RecommendedMethod = profile.SelectedMethod == "PP2_ChiPhi" ? "PP2_ChiPhi" : "PP1_TyLe";
                result.ApplicablePitRate = profile.SelectedMethod == "PP2_ChiPhi" ? 15m : 0m;
                result.IsExempt = false;

                if (result.RecommendedMethod == "PP1_TyLe")
                {
                    result.RequiredLedgerCodes = new List<string> { "S2a-HKD" };
                    result.Explanation = $"Doanh thu {totalRevenue:N0} đ (từ {adjustedThreshold:N0} đ đến 3 tỷ): Áp dụng Phương pháp 1 (Tỷ lệ % trên doanh thu).";
                }
                else
                {
                    result.RequiredLedgerCodes = new List<string> { "S2b-HKD", "S2c-HKD", "S2d-HKD", "S2e-HKD" };
                    result.Explanation = $"Doanh thu {totalRevenue:N0} đ (từ {adjustedThreshold:N0} đ đến 3 tỷ): Áp dụng Phương pháp 2 (Doanh thu - Chi phí, thuế suất TNCN 15%).";
                }
            }
            else if (totalRevenue <= 50000000000m) // 3 tỷ - 50 tỷ
            {
                result.RecommendedGroup = "Nhom3";
                result.RecommendedMethod = "PP3_ChiPhi";
                result.ApplicablePitRate = 17m;
                result.IsExempt = false;
                result.RequiredLedgerCodes = new List<string> { "S2b-HKD", "S2c-HKD", "S2d-HKD", "S2e-HKD" };
                result.Explanation = $"Doanh thu {totalRevenue:N0} đ trên 3 tỷ đến 50 tỷ: Bắt buộc áp dụng Phương pháp Doanh thu - Chi phí (Thuế suất TNCN 17%).";
            }
            else // Trên 50 tỷ
            {
                result.RecommendedGroup = "Nhom4";
                result.RecommendedMethod = "PP3_ChiPhi_Tren50Ty";
                result.ApplicablePitRate = 20m;
                result.IsExempt = false;
                result.RequiredLedgerCodes = new List<string> { "S2b-HKD", "S2c-HKD", "S2d-HKD", "S2e-HKD" };
                result.Explanation = $"Doanh thu {totalRevenue:N0} đ trên 50 tỷ: Áp dụng Phương pháp Doanh thu - Chi phí (Thuế suất TNCN 20%).";
            }

            // Thêm S3a nếu có thuế khác
            if (profile.HasOtherTaxes)
            {
                result.RequiredLedgerCodes.Add("S3a-HKD");
                result.SpecialObligations.Add("Phát sinh thuế khác (BVMT, TN, TTĐB): Phải theo dõi bổ sung sổ S3a-HKD.");
            }

            // Kiểm tra quy định ổn định phương pháp 2 năm liên tục
            int stabilityYears = profile.MethodStabilityYears > 0 ? profile.MethodStabilityYears : 2;
            int yearsPassed = currentTaxYearDate.Year - profile.MethodEffectiveFrom.Year;
            if (yearsPassed < stabilityYears)
            {
                result.IsMethodLockedByStabilityRule = true;
                result.RemainingStabilityYears = stabilityYears - yearsPassed;
            }

            return result;
        }
    }
}

