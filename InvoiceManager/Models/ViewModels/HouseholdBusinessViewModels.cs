using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using InvoiceManager.Models.Entities;

namespace InvoiceManager.Models.ViewModels
{
    /// <summary>
    /// Yêu cầu tạo mới hoặc cập nhật Hộ kinh doanh từ Modal Wizard
    /// </summary>
    public class HouseholdCreationRequest
    {
        public string BusinessType { get; set; } = "HoKinhDoanh"; // "HoKinhDoanh" hoặc "DoanhNghiep"

        [Required(ErrorMessage = "Mã số thuế hoặc số CCCD là bắt buộc")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Mã số thuế / CCCD phải có từ 10 đến 20 ký tự")]
        public string TaxCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên hộ kinh doanh là bắt buộc")]
        [StringLength(255)]
        public string BusinessName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên gợi nhớ là bắt buộc")]
        [StringLength(150)]
        public string ShortName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên chủ hộ kinh doanh là bắt buộc")]
        [StringLength(150)]
        public string OwnerName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? IdNumber { get; set; } // Số CCCD

        [StringLength(500)]
        public string? BusinessAddress { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? PhoneNumber { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }

        public DateTime? BusinessStartDate { get; set; }

        [StringLength(255)]
        public string? TaxAuthority { get; set; }

        public decimal EstimatedAnnualRevenue { get; set; }
        public decimal PreviousYearRevenue { get; set; }

        // Danh sách mã ngành nghề được chọn
        public List<string> SelectedIndustryCodes { get; set; } = new();

        // Nhóm và phương pháp tính thuế đã chọn
        [Required(ErrorMessage = "Vui lòng chọn nhóm tính thuế")]
        public string SelectedGroup { get; set; } = string.Empty; // "Nhom1", "Nhom2", "Nhom3"

        [Required(ErrorMessage = "Vui lòng chọn phương pháp tính thuế")]
        public string SelectedMethod { get; set; } = string.Empty; // "MienThue", "PP1_TyLe", "PP2_ChiPhi", "PP3_ChiPhi"

        public bool HasOtherTaxes { get; set; } // Có phát sinh thuế tài nguyên, BVMT, TTĐB...

        // Kết nối tài khoản HĐĐT & Thuế điện tử
        public string? EInvoiceUsername { get; set; }
        public string? EInvoicePassword { get; set; }
        public string? ETaxUsername { get; set; }
        public string? ETaxPassword { get; set; }
    }

    /// <summary>
    /// Kết quả tự động phân tích & gợi ý nhóm theo doanh thu
    /// </summary>
    public class HouseholdGroupRecommendation
    {
        public string RecommendedGroupCode { get; set; } = "Nhom2";
        public string RecommendedGroupName { get; set; } = string.Empty;
        public string RecommendedMethodCode { get; set; } = "PP1_TyLe";
        public string Reason { get; set; } = string.Empty;
        public bool IsOverThreshold { get; set; }
        public decimal AppliedThreshold { get; set; }
        public string WarningMessage { get; set; } = string.Empty;
    }

    /// <summary>
    /// Dữ liệu tổng hợp cấu hình trả về cho Modal Frontend
    /// </summary>
    public class HouseholdConfigCatalogViewModel
    {
        public List<HouseholdTaxRuleConfig> RuleConfigs { get; set; } = new();
        public List<IndustryRateConfig> IndustryList { get; set; } = new();
        public List<LedgerAssignmentConfig> LedgerAssignments { get; set; } = new();
        public decimal CurrentExemptionThreshold { get; set; } = 500000000m; // 500 triệu (CẦN XÁC MINH)
        public string ExemptionThresholdLegalBasis { get; set; } = "CẦN XÁC MINH theo Luật thuế hiện hành";
    }

    /// <summary>
    /// Thông tin tóm tắt hiển thị ở Bước 4 (Xác nhận & Lưu)
    /// </summary>
    public class HouseholdSummaryViewModel
    {
        public string BusinessName { get; set; } = string.Empty;
        public string TaxCode { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string TaxAuthority { get; set; } = string.Empty;
        public decimal EstimatedAnnualRevenue { get; set; }
        public List<string> SelectedIndustriesWithRates { get; set; } = new();
        public string GroupName { get; set; } = string.Empty;
        public string MethodName { get; set; } = string.Empty;
        public string VatFormula { get; set; } = string.Empty;
        public string PitFormula { get; set; } = string.Empty;
        public List<string> GeneratedLedgers { get; set; } = new();
        public string TaxDeclarationForm { get; set; } = "01/CNKD (Thông tư 40/2021/TT-BTC)";
        public string TaxPeriod { get; set; } = "Kê khai theo Quý (hoặc Tháng)";
        public string StabilityNote { get; set; } = "Phương pháp tính thuế áp dụng ổn định 02 năm liên tục";
    }

    /// <summary>
    /// Yêu cầu thay đổi nhóm giữa năm
    /// </summary>
    public class ChangeHouseholdGroupRequest
    {
        public int TaxAccountId { get; set; }
        public string TargetGroup { get; set; } = string.Empty;
        public string TargetMethod { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public DateTime EffectiveDate { get; set; } = DateTime.Today;
    }
}

