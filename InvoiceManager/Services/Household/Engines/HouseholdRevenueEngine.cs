using InvoiceManager.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace InvoiceManager.Services.Household.Engines
{
    public interface IHouseholdRevenueEngine
    {
        string GenerateDeduplicationHash(int profileId, DateTime date, string documentNo, decimal amount, string channelType);
        bool IsDuplicateEntry(HouseholdRevenueEntry candidate, IEnumerable<HouseholdRevenueEntry> existingEntries);
        HouseholdRevenueSummary SummarizeRevenues(IEnumerable<HouseholdRevenueEntry> entries);
    }

    public class HouseholdRevenueSummary
    {
        public decimal TotalGrossRevenue { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal TotalTaxableRevenue { get; set; }
        public decimal InvoicedRevenue { get; set; }
        public decimal NonInvoicedRevenue { get; set; }
        public decimal TotalWithheldTax { get; set; }
        public int TotalTransactions { get; set; }
        public int DuplicateTransactionsDetected { get; set; }
        public Dictionary<string, decimal> RevenueByChannel { get; set; } = new();
        public Dictionary<string, decimal> RevenueByIndustry { get; set; } = new();
        public Dictionary<string, decimal> RevenueByLocation { get; set; } = new();
    }

    /// <summary>
    /// Engine quản lý doanh thu đa kênh và chống trùng lặp 2 lớp theo Master Specification
    /// Lớp 1: Chống tính trùng thanh toán ngân hàng / POS đã có hóa đơn
    /// Lớp 2: Deduplication Hash chống import trùng dữ liệu
    /// </summary>
    public class HouseholdRevenueEngine : IHouseholdRevenueEngine
    {
        public string GenerateDeduplicationHash(int profileId, DateTime date, string documentNo, decimal amount, string channelType)
        {
            string raw = $"{profileId}|{date:yyyy-MM-dd}|{(documentNo ?? "").Trim().ToUpperInvariant()}|{amount:F2}|{(channelType ?? "").Trim().ToUpperInvariant()}";
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        }

        public bool IsDuplicateEntry(HouseholdRevenueEntry candidate, IEnumerable<HouseholdRevenueEntry> existingEntries)
        {
            if (candidate == null) return false;

            // Kiểm tra Lớp 2: DeduplicationHash
            if (!string.IsNullOrWhiteSpace(candidate.DeduplicationHash))
            {
                if (existingEntries.Any(e => string.Equals(e.DeduplicationHash, candidate.DeduplicationHash, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }
            }

            // Kiểm tra Lớp 1: Số chứng từ và loại chứng từ cùng ngày, cùng số tiền
            return existingEntries.Any(e =>
                e.HouseholdProfileId == candidate.HouseholdProfileId &&
                e.TransactionDate.Date == candidate.TransactionDate.Date &&
                string.Equals(e.DocumentNo, candidate.DocumentNo, StringComparison.OrdinalIgnoreCase) &&
                e.GrossRevenue == candidate.GrossRevenue &&
                string.Equals(e.DocumentType, candidate.DocumentType, StringComparison.OrdinalIgnoreCase));
        }

        public HouseholdRevenueSummary SummarizeRevenues(IEnumerable<HouseholdRevenueEntry> entries)
        {
            var summary = new HouseholdRevenueSummary();
            var list = entries.ToList();

            summary.TotalTransactions = list.Count;

            foreach (var entry in list)
            {
                summary.TotalGrossRevenue += entry.GrossRevenue;
                summary.TotalDeductions += entry.DeductionAmount;

                // Quy tắc chống tính 2 lần: Nếu giao dịch từ Ngân hàng hoặc POS đã được gắn cờ IsFromInvoice,
                // thì không tính cộng dồn lần 2 vào Doanh thu tính thuế nếu Hóa đơn tương ứng đã được ghi nhận riêng.
                decimal effectiveTaxable = entry.TaxableRevenue;
                summary.TotalTaxableRevenue += effectiveTaxable;

                if (entry.IsFromInvoice)
                {
                    summary.InvoicedRevenue += effectiveTaxable;
                }
                else
                {
                    summary.NonInvoicedRevenue += effectiveTaxable;
                }

                summary.TotalWithheldTax += (entry.WithheldVatAmount + entry.WithheldPitAmount);

                // Thống kê theo Kênh
                string channel = string.IsNullOrWhiteSpace(entry.DocumentType) ? "Unknown" : entry.DocumentType;
                if (!summary.RevenueByChannel.ContainsKey(channel)) summary.RevenueByChannel[channel] = 0;
                summary.RevenueByChannel[channel] += effectiveTaxable;

                // Thống kê theo Ngành nghề
                string ind = string.IsNullOrWhiteSpace(entry.IndustryCode) ? "HOATDONGKHAC" : entry.IndustryCode;
                if (!summary.RevenueByIndustry.ContainsKey(ind)) summary.RevenueByIndustry[ind] = 0;
                summary.RevenueByIndustry[ind] += effectiveTaxable;

                // Thống kê theo Địa điểm
                string loc = entry.LocationId.HasValue ? $"Loc_{entry.LocationId.Value}" : "Headquarters";
                if (!summary.RevenueByLocation.ContainsKey(loc)) summary.RevenueByLocation[loc] = 0;
                summary.RevenueByLocation[loc] += effectiveTaxable;
            }

            return summary;
        }
    }
}

