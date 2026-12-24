using InvoiceManager.Models.Entities;
using System;
using System.Collections.Generic;

namespace InvoiceManager.Models.ViewModels
{
    public class InvoiceFilterViewModel
    {
        public string InvoiceType { get; set; } = "MuaVao"; // MuaVao / BanRa
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? QuickDateRange { get; set; } // today, thisMonth, lastMonth, thisQuarter, thisYear, custom
        public string? Keyword { get; set; }
        public string? SellerTaxCode { get; set; }
        public string? SellerName { get; set; }
        public string? InvoiceSymbol { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? TemplateType { get; set; } // 1, 2, 3, 4, 5, 6 (Ký hiệu mẫu số HĐ)
        public string? FileDownloadStatus { get; set; } // HasPdf, MissingPdf, HasXml, MissingXml, HasBoth
        public string? ValidationResult { get; set; } // Normal, Warning, HasTaxCode, NoTaxCode, CashRegister
        public bool? HasTaxCode { get; set; }
        public bool? IsCashRegister { get; set; }
        public string? Status { get; set; }
        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }
        public bool? IsReconciled { get; set; }
        public string SortBy { get; set; } = "DateDesc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 15;
    }

    public class InvoiceSummaryViewModel
    {
        public int TotalCount { get; set; }
        public int WithTaxCodeCount { get; set; }
        public int WithoutTaxCodeCount { get; set; }
        public int CashRegisterCount { get; set; }
        public DateTime? LastSyncedAt { get; set; }
        public decimal TotalAmountBeforeTax { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class InvoiceIndexViewModel
    {
        public InvoiceFilterViewModel Filter { get; set; } = new();
        public InvoiceSummaryViewModel Summary { get; set; } = new();
        public List<Invoice> Invoices { get; set; } = new();
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public TaxAccount? CurrentTaxAccount { get; set; }
        public List<TaxAccount> AccessibleTaxAccounts { get; set; } = new();
    }

    public class SupplierRiskItemDto
    {
        public string TaxCode { get; set; } = "";
        public string Name { get; set; } = "";
        public string? Address { get; set; }
        public int InvoiceCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Chưa kiểm tra";
        public string RiskLevel { get; set; } = "Normal"; // Normal, Warning, HighRisk
        public string? RiskReason { get; set; }
        public string? CheckedAt { get; set; }
    }

    public class SupplierCheckRequest
    {
        public string TaxCode { get; set; } = "";
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
    }

    public class SupplierRiskExportRequest
    {
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public List<SupplierRiskItemDto> Suppliers { get; set; } = new();
    }

    public class DeleteAllInvoicesRequest
    {
        /// <summary>
        /// "currentType" (chỉ Mua vào hoặc chỉ Bán ra) hoặc "all" (toàn bộ cả Mua vào & Bán ra)
        /// </summary>
        public string Scope { get; set; } = "all";
        public string? InvoiceType { get; set; }
    }
}
