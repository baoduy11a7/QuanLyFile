using System;

namespace InvoiceManager.Models.ViewModels
{
    public class TaxAccountListItemViewModel
    {
        public int Id { get; set; }
        public string TaxCode { get; set; } = string.Empty;
        public string BusinessType { get; set; } = "DoanhNghiep";
        public string? ShortName { get; set; }
        public string? AccountantName { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Representative { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public string AccountingSoftware { get; set; } = "SMART PRO";
        public int PurchaseInvoiceCount { get; set; }
        public int SoldInvoiceCount { get; set; }
        public int TotalInvoiceCount => PurchaseInvoiceCount + SoldInvoiceCount;
        public bool IsCurrent { get; set; }
        public bool HasEInvoiceConnected { get; set; }
        public bool HasETaxConnected { get; set; }
    }

    public class VerifyGovLoginRequest
    {
        public string TaxCode { get; set; } = string.Empty;
        public string? Username { get; set; }
        public string Password { get; set; } = string.Empty;
        public string? CaptchaCode { get; set; }
        public string? CaptchaKey { get; set; }
        public string Provider { get; set; } = "Gdt";
    }
}
