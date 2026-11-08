using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoiceManager.Models.Entities
{
    /// <summary>
    /// Cấu hình nhóm hộ kinh doanh, ngưỡng doanh thu và phương pháp tính thuế theo thời gian
    /// Tuyệt đối KHÔNG hard-code; lưu phiên bản có ngày hiệu lực
    /// </summary>
    public class HouseholdTaxRuleConfig
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string GroupCode { get; set; } = string.Empty; // "Nhom1", "Nhom2_PP1", "Nhom2_PP2", "Nhom3", "Nhom4"

        [Required]
        [StringLength(150)]
        public string GroupName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThresholdFrom { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ThresholdTo { get; set; }

        [Required]
        [StringLength(50)]
        public string MethodCode { get; set; } = string.Empty; // "MienThue", "TyLeDoanhThu", "DoanhThuChiPhi"

        [Required]
        [StringLength(255)]
        public string MethodName { get; set; } = string.Empty;

        [StringLength(255)]
        public string VatFormulaDescription { get; set; } = string.Empty;

        [StringLength(255)]
        public string PitFormulaDescription { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal PitRate { get; set; } // 0, 15, 17, 20

        public DateTime EffectiveFrom { get; set; } = new DateTime(2022, 1, 1);
        public DateTime? EffectiveTo { get; set; }

        [StringLength(255)]
        public string LegalBasis { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// Danh mục ngành nghề kinh doanh và tỷ lệ thuế GTGT / TNCN theo Thông tư 40/2021/TT-BTC
    /// </summary>
    public class IndustryRateConfig
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string IndustryCode { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string IndustryName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal VatRate { get; set; } // 1.0, 5.0, 3.0, 2.0...

        [Column(TypeName = "decimal(5,2)")]
        public decimal PitRate { get; set; } // 0.5, 2.0, 1.5, 5.0, 1.0...

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public DateTime EffectiveFrom { get; set; } = new DateTime(2021, 8, 1);
        public DateTime? EffectiveTo { get; set; }

        [StringLength(255)]
        public string LegalBasis { get; set; } = "Thông tư 40/2021/TT-BTC, Phụ lục I";

        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// Cấu hình gán sổ kế toán theo nhóm và phương pháp (Thông tư 88/2021/TT-BTC)
    /// </summary>
    public class LedgerAssignmentConfig
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string TargetGroupOrMethod { get; set; } = string.Empty; // "Nhom1", "Nhom2_PP1", "Nhom2_PP2", "Nhom3", "Common_OtherTax"

        [Required]
        [StringLength(30)]
        public string LedgerCode { get; set; } = string.Empty; // S1a-HKD, S2a-HKD, S2b-HKD, S2c-HKD, S2d-HKD, S2e-HKD, S3a-HKD

        [Required]
        [StringLength(255)]
        public string LedgerName { get; set; } = string.Empty;

        [StringLength(500)]
        public string Purpose { get; set; } = string.Empty;

        [StringLength(255)]
        public string LegalBasis { get; set; } = "Thông tư 88/2021/TT-BTC";

        public bool IsMandatory { get; set; } = true;
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// Hồ sơ chi tiết của Hộ kinh doanh / cá nhân kinh doanh gắn với TaxAccount
    /// </summary>
    public class HouseholdBusinessProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TaxAccountId { get; set; }

        [ForeignKey("TaxAccountId")]
        public TaxAccount? TaxAccount { get; set; }

        [Required]
        [StringLength(150)]
        public string OwnerName { get; set; } = string.Empty; // Tên chủ hộ kinh doanh

        [Required]
        [StringLength(20)]
        public string IdNumber { get; set; } = string.Empty; // CCCD / Định danh cá nhân (dùng làm MST)

        public DateTime? BusinessStartDate { get; set; } // Ngày bắt đầu kinh doanh

        [StringLength(255)]
        public string TaxAuthority { get; set; } = string.Empty; // Chi cục thuế quản lý (gợi ý theo địa chỉ)

        [Column(TypeName = "decimal(18,2)")]
        public decimal EstimatedAnnualRevenue { get; set; } // Doanh thu năm dự kiến

        [Column(TypeName = "decimal(18,2)")]
        public decimal PreviousYearRevenue { get; set; } // Doanh thu thực tế năm trước

        [Required]
        [StringLength(30)]
        public string SelectedGroup { get; set; } = "Nhom2"; // "Nhom1", "Nhom2", "Nhom3"

        [Required]
        [StringLength(50)]
        public string SelectedMethod { get; set; } = "PP1_TyLe"; // "MienThue", "PP1_TyLe", "PP2_ChiPhi", "PP3_ChiPhi"

        public bool HasOtherTaxes { get; set; } // Có phát sinh thuế tài nguyên, BVMT, TTĐB... -> sổ S3a-HKD

        [StringLength(30)]
        public string TaxDeclarationPeriod { get; set; } = "Quarter"; // "Quarter" hoặc "Month"

        [StringLength(50)]
        public string TaxDeclarationForm { get; set; } = "01/CNKD"; // Mẫu 01/CNKD kèm TT 40/2021/TT-BTC

        public int MethodStabilityYears { get; set; } = 2; // Quy định ổn định 2 năm liên tục

        public DateTime MethodEffectiveFrom { get; set; } = DateTime.Today;

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<HouseholdBusinessIndustry> Industries { get; set; } = new List<HouseholdBusinessIndustry>();
        public ICollection<HouseholdGroupChangeLog> ChangeLogs { get; set; } = new List<HouseholdGroupChangeLog>();
    }

    /// <summary>
    /// Các ngành nghề kinh doanh được hộ kinh doanh đăng ký (1 hộ có thể chọn nhiều ngành)
    /// </summary>
    public class HouseholdBusinessIndustry
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        [Required]
        [StringLength(50)]
        public string IndustryCode { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string IndustryName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal VatRate { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal PitRate { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? RevenuePercentageEstimate { get; set; } // Tỷ trọng doanh thu ước tính (%)
    }

    /// <summary>
    /// Lịch sử thay đổi nhóm / phương pháp tính thuế giữa năm hoặc theo kỳ (Audit Trail)
    /// </summary>
    public class HouseholdGroupChangeLog
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        [Required]
        [StringLength(30)]
        public string FromGroup { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string ToGroup { get; set; } = string.Empty;

        [StringLength(50)]
        public string FromMethod { get; set; } = string.Empty;

        [StringLength(50)]
        public string ToMethod { get; set; } = string.Empty;

        public DateTime EffectiveDate { get; set; } = DateTime.Today;

        [StringLength(500)]
        public string Reason { get; set; } = string.Empty; // Doanh thu vượt ngưỡng, người nộp thuế đăng ký đổi...

        [StringLength(100)]
        public string ChangedBy { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

