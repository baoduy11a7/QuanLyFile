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

        [StringLength(30)]
        public string BusinessStatus { get; set; } = "Active"; // "Active", "TemporarilyCeased", "Ceased", "NewlyEstablished"

        public bool HasECommerce { get; set; } = false; // Bán hàng qua sàn TMĐT (Shopee, TikTok, Lazada...)
        public bool HasThirdPartyWithholding { get; set; } = false; // Có tổ chức khác khấu trừ, nộp thuế thay

        [Column(TypeName = "decimal(18,2)")]
        public decimal DeductionThresholdAnnual { get; set; } = 500000000m; // Ngưỡng trừ thuế TNCN/GTGT theo văn bản hiện hành (500tr)

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<HouseholdBusinessIndustry> Industries { get; set; } = new List<HouseholdBusinessIndustry>();
        public ICollection<HouseholdGroupChangeLog> ChangeLogs { get; set; } = new List<HouseholdGroupChangeLog>();
        public ICollection<HouseholdLocation> Locations { get; set; } = new List<HouseholdLocation>();
        public ICollection<HouseholdRevenueChannel> RevenueChannels { get; set; } = new List<HouseholdRevenueChannel>();
        public ICollection<HouseholdRevenueEntry> RevenueEntries { get; set; } = new List<HouseholdRevenueEntry>();
        public ICollection<HouseholdExpenseItem> ExpenseItems { get; set; } = new List<HouseholdExpenseItem>();
        public ICollection<HouseholdInventoryItem> InventoryItems { get; set; } = new List<HouseholdInventoryItem>();
        public ICollection<HouseholdLedgerEntry> LedgerEntries { get; set; } = new List<HouseholdLedgerEntry>();
        public ICollection<HouseholdTaxDeclaration> TaxDeclarations { get; set; } = new List<HouseholdTaxDeclaration>();
    }

    /// <summary>
    /// Địa điểm kinh doanh / Chi nhánh / Kho hàng của Hộ kinh doanh (Hỗ trợ đa địa điểm)
    /// </summary>
    public class HouseholdLocation
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        [Required]
        [StringLength(50)]
        public string LocationCode { get; set; } = string.Empty; // "DD01", "KHO01"

        [Required]
        [StringLength(255)]
        public string LocationName { get; set; } = string.Empty; // Tên địa điểm kinh doanh / cửa hàng / kho

        [Required]
        [StringLength(255)]
        public string Address { get; set; } = string.Empty;

        [StringLength(100)]
        public string ProvinceCity { get; set; } = string.Empty;

        [StringLength(100)]
        public string District { get; set; } = string.Empty;

        [StringLength(100)]
        public string Ward { get; set; } = string.Empty;

        [StringLength(150)]
        public string HeadPersonName { get; set; } = string.Empty; // Trưởng địa điểm / Quản lý

        [StringLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;

        public bool IsPrimary { get; set; } = false; // Địa điểm trụ sở chính
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Kênh thu / nguồn doanh thu của hộ (Hóa đơn điện tử, POS, Shopee, TikTok Shop, Ngân hàng, Tiền mặt)
    /// </summary>
    public class HouseholdRevenueChannel
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        public int? LocationId { get; set; }

        [ForeignKey("LocationId")]
        public HouseholdLocation? Location { get; set; }

        [Required]
        [StringLength(50)]
        public string ChannelType { get; set; } = "Invoice"; // "Invoice", "POS", "Shopee", "TikTok", "Lazada", "BankTransfer", "Cash", "ThirdPartyWithheld"

        [Required]
        [StringLength(255)]
        public string ChannelName { get; set; } = string.Empty;

        [StringLength(100)]
        public string AccountNumberOrShopId { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Giao dịch doanh thu tổng hợp từ đa nguồn có cơ chế CHỐNG TRÙNG LẶP 2 LỚP
    /// </summary>
    public class HouseholdRevenueEntry
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        public int? LocationId { get; set; }

        [ForeignKey("LocationId")]
        public HouseholdLocation? Location { get; set; }

        public int? ChannelId { get; set; }

        [ForeignKey("ChannelId")]
        public HouseholdRevenueChannel? Channel { get; set; }

        public DateTime TransactionDate { get; set; }

        [Required]
        [StringLength(100)]
        public string DocumentNo { get; set; } = string.Empty; // Số HĐ hoặc Mã đơn hàng hoặc Mã giao dịch

        [StringLength(50)]
        public string DocumentType { get; set; } = "Invoice"; // "Invoice", "BankStatement", "POSReceipt", "ECommerceOrder", "CashReceipt"

        [Required]
        [StringLength(50)]
        public string IndustryCode { get; set; } = "PP_HANGHOA";

        [StringLength(255)]
        public string? CustomerName { get; set; }

        [StringLength(20)]
        public string? CustomerTaxCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrossRevenue { get; set; } // Doanh thu gộp

        [Column(TypeName = "decimal(18,2)")]
        public decimal DeductionAmount { get; set; } // Giảm giá, trả lại hàng

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxableRevenue { get; set; } // Doanh thu tính thuế

        [Column(TypeName = "decimal(5,2)")]
        public decimal VatRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatAmount { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal PitRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PitAmount { get; set; }

        // === CHỐNG TRÙNG LẶP 2 LỚP THEO MASTER SPECIFICATION ===
        // Lớp 1: Đã xuất HĐĐT (nếu sao kê ngân hàng hay POS đã có HĐ thì cờ này = true, không tính 2 lần)
        public bool IsFromInvoice { get; set; } = false;

        public int? InvoiceId { get; set; }

        [ForeignKey("InvoiceId")]
        public Invoice? Invoice { get; set; }

        // Lớp 2: Hash duy nhất chống import lặp cùng kỳ/chứng từ (SHA-256)
        [StringLength(64)]
        public string DeduplicationHash { get; set; } = string.Empty;

        // Khấu trừ / nộp thuế thay (sàn TMĐT, đối tác)
        public bool IsThirdPartyWithheld { get; set; } = false;

        [StringLength(255)]
        public string? WithholdingPartnerName { get; set; }

        [StringLength(20)]
        public string? WithholdingPartnerTaxCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal WithheldVatAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal WithheldPitAmount { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Quản lý chi phí hợp lý của Hộ kinh doanh với QUY TRÌNH 5 TRẠNG THÁI
    /// Trạng thái: PendingVerification, Qualified, Unqualified, NeedsSupplement, Approved
    /// </summary>
    public class HouseholdExpenseItem
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        public int? LocationId { get; set; }

        [ForeignKey("LocationId")]
        public HouseholdLocation? Location { get; set; }

        public DateTime ExpenseDate { get; set; }

        [Required]
        [StringLength(50)]
        public string ExpenseCategory { get; set; } = "RawMaterial"; // "RawMaterial", "Salary", "PremisesRent", "Utilities", "Marketing", "Other"

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; } // Chi phí trước thuế

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatAmount { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; } = "BankTransfer"; // "BankTransfer", "Cash"

        public bool HasNonCashPaymentProof { get; set; } = true; // Chứng từ thanh toán không dùng tiền mặt (cho khoản >= 20 triệu)

        [StringLength(20)]
        public string? InvoiceSymbol { get; set; }

        [StringLength(20)]
        public string? InvoiceNumber { get; set; }

        public DateTime? InvoiceIssueDate { get; set; }

        [StringLength(20)]
        public string? SellerTaxCode { get; set; }

        [StringLength(255)]
        public string? SellerName { get; set; }

        // QUY TRÌNH 5 TRẠNG THÁI THEO MASTER SPECIFICATION
        [Required]
        [StringLength(50)]
        public string VerificationStatus { get; set; } = "PendingVerification"; 
        // "PendingVerification" (Chờ xác minh), "Qualified" (Hợp lệ), "Unqualified" (Không hợp lệ), "NeedsSupplement" (Cần bổ sung), "Approved" (Đã duyệt vào chi phí trừ thuế)

        [StringLength(500)]
        public string? UnqualifiedReason { get; set; } // Lý do không hợp lý nếu bị từ chối

        [StringLength(500)]
        public string? ReviewerNote { get; set; }

        [StringLength(100)]
        public string? ReviewedBy { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Danh mục vật liệu, dụng cụ, sản phẩm, hàng hóa (Phục vụ Sổ S2d-HKD theo Thông tư 152/2025/TT-BTC)
    /// </summary>
    public class HouseholdInventoryItem
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        [Required]
        [StringLength(50)]
        public string ItemCode { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string ItemName { get; set; } = string.Empty;

        [StringLength(50)]
        public string Unit { get; set; } = string.Empty; // Cái, Hộp, Kg, Thùng...

        [StringLength(50)]
        public string Category { get; set; } = "Hàng hóa"; // "Vật liệu", "Dụng cụ", "Sản phẩm", "Hàng hóa"

        [Column(TypeName = "decimal(18,4)")]
        public decimal OpeningQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OpeningValue { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal CurrentQuantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentValue { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<HouseholdInventoryTransaction> Transactions { get; set; } = new List<HouseholdInventoryTransaction>();
    }

    /// <summary>
    /// Giao dịch nhập/xuất kho (Sổ S2d-HKD theo TT 152/2025/TT-BTC)
    /// </summary>
    public class HouseholdInventoryTransaction
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        public int InventoryItemId { get; set; }

        [ForeignKey("InventoryItemId")]
        public HouseholdInventoryItem? InventoryItem { get; set; }

        public int? LocationId { get; set; }

        [ForeignKey("LocationId")]
        public HouseholdLocation? Location { get; set; }

        public DateTime TransactionDate { get; set; }

        [Required]
        [StringLength(50)]
        public string TransactionType { get; set; } = "Import"; // "Import" (Nhập kho), "Export" (Xuất kho)

        [Required]
        [StringLength(100)]
        public string DocumentNo { get; set; } = string.Empty; // Số phiếu nhập/xuất, HĐ

        [Column(TypeName = "decimal(18,4)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Bản ghi Sổ kế toán Hộ kinh doanh theo THÔNG TƯ 152/2025/TT-BTC
    /// Hỗ trợ 7 loại sổ: S1a-HKD, S2a-HKD, S2b-HKD, S2c-HKD, S2d-HKD, S2e-HKD, S3a-HKD
    /// </summary>
    public class HouseholdLedgerEntry
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        public int? LocationId { get; set; }

        [ForeignKey("LocationId")]
        public HouseholdLocation? Location { get; set; }

        [Required]
        [StringLength(20)]
        public string LedgerCode { get; set; } = "S2a-HKD"; // "S1a-HKD", "S2a-HKD", "S2b-HKD", "S2c-HKD", "S2d-HKD", "S2e-HKD", "S3a-HKD"

        public DateTime TransactionDate { get; set; }

        [Required]
        [StringLength(100)]
        public string DocumentNo { get; set; } = string.Empty;

        public DateTime DocumentDate { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [StringLength(50)]
        public string? IndustryCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RevenueAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExpenseAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CashIn { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CashOut { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BankIn { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BankOut { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxPayable { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxPaid { get; set; }

        [StringLength(30)]
        public string? TaxType { get; set; } // "GTGT", "TNCN", "BVMT", "TN", "TTDB"

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Hồ sơ khai thuế điện tử của Hộ kinh doanh (Mẫu 01/CNKD, 01/TKN-CNKD, Bảng kê)
    /// </summary>
    public class HouseholdTaxDeclaration
    {
        [Key]
        public int Id { get; set; }

        public int HouseholdProfileId { get; set; }

        [ForeignKey("HouseholdProfileId")]
        public HouseholdBusinessProfile? HouseholdProfile { get; set; }

        [Required]
        [StringLength(50)]
        public string DeclarationForm { get; set; } = "01/CNKD"; // "01/CNKD", "01/TKN-CNKD"

        [Required]
        [StringLength(30)]
        public string TaxPeriodType { get; set; } = "Quarter"; // "Month", "Quarter", "Year"

        [Required]
        [StringLength(30)]
        public string TaxPeriod { get; set; } = "Q1/2026"; // "Q1/2026", "T03/2026"

        public int Year { get; set; } = 2026;
        public bool IsFirstSubmission { get; set; } = true;
        public int AdditionalTimes { get; set; } = 0;

        [StringLength(50)]
        public string FormVersion { get; set; } = "TT152_2025";

        [StringLength(50)]
        public string RuleSetVersion { get; set; } = "2026.1";

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalGrossRevenue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalTaxableRevenue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalVatPayable { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPitPayable { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalWithheldTax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingVatToPay { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingPitToPay { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Draft"; // "Draft", "Validated", "Submitted", "Accepted", "Rejected"

        public string? XmlPayload { get; set; }

        [StringLength(100)]
        public string? SubmissionReferenceCode { get; set; }

        public DateTime? SubmissionDate { get; set; }

        [StringLength(500)]
        public string? SubmissionResponse { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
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

