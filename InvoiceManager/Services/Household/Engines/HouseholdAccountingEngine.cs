using InvoiceManager.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InvoiceManager.Services.Household.Engines
{
    public interface IHouseholdAccountingEngine
    {
        HouseholdLedgerBookResult BuildLedgerBook(
            string ledgerCode,
            HouseholdBusinessProfile profile,
            IEnumerable<HouseholdRevenueEntry> revenues,
            IEnumerable<HouseholdExpenseItem> expenses,
            IEnumerable<HouseholdInventoryItem> inventoryItems,
            IEnumerable<HouseholdInventoryTransaction> inventoryTxs,
            DateTime fromDate,
            DateTime toDate,
            string? industryFilter = null,
            int? locationFilter = null);
    }

    public class HouseholdLedgerBookResult
    {
        public string LedgerCode { get; set; } = string.Empty;
        public string LedgerName { get; set; } = string.Empty;
        public string LegalBasis { get; set; } = "Thông tư 152/2025/TT-BTC";
        public string HouseholdName { get; set; } = string.Empty;
        public string TaxCode { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TotalOpeningBalance { get; set; }
        public decimal TotalDebitInPeriod { get; set; } // Thu / Nhập / Phát sinh tăng
        public decimal TotalCreditInPeriod { get; set; } // Chi / Xuất / Phát sinh giảm
        public decimal TotalClosingBalance { get; set; }
        public List<HouseholdLedgerRowViewModel> Rows { get; set; } = new();
    }

    public class HouseholdLedgerRowViewModel
    {
        public int Index { get; set; }
        public DateTime TransactionDate { get; set; }
        public string DocumentNo { get; set; } = string.Empty;
        public DateTime DocumentDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string IndustryCode { get; set; } = string.Empty;
        public decimal RevenueAmount { get; set; }
        public decimal ExpenseAmount { get; set; }
        public decimal CashIn { get; set; }
        public decimal CashOut { get; set; }
        public decimal BankIn { get; set; }
        public decimal BankOut { get; set; }
        public decimal TaxPayable { get; set; }
        public decimal TaxPaid { get; set; }
        public decimal RunningBalance { get; set; }
        public string? Note { get; set; }
    }

    /// <summary>
    /// Engine tổng hợp số liệu lên 7 mẫu Sổ kế toán theo THÔNG TƯ 152/2025/TT-BTC
    /// S1a-HKD, S2a-HKD, S2b-HKD, S2c-HKD, S2d-HKD, S2e-HKD, S3a-HKD
    /// </summary>
    public class HouseholdAccountingEngine : IHouseholdAccountingEngine
    {
        public HouseholdLedgerBookResult BuildLedgerBook(
            string ledgerCode,
            HouseholdBusinessProfile profile,
            IEnumerable<HouseholdRevenueEntry> revenues,
            IEnumerable<HouseholdExpenseItem> expenses,
            IEnumerable<HouseholdInventoryItem> inventoryItems,
            IEnumerable<HouseholdInventoryTransaction> inventoryTxs,
            DateTime fromDate,
            DateTime toDate,
            string? industryFilter = null,
            int? locationFilter = null)
        {
            var result = new HouseholdLedgerBookResult
            {
                LedgerCode = ledgerCode,
                HouseholdName = profile?.TaxAccount?.CompanyName ?? profile?.OwnerName ?? "HỘ KINH DOANH",
                TaxCode = profile?.TaxAccount?.TaxCode ?? profile?.IdNumber ?? "",
                Address = profile?.TaxAccount?.Address ?? "",
                FromDate = fromDate,
                ToDate = toDate
            };

            // Gán tên và chức năng sổ theo Thông tư 152/2025/TT-BTC
            switch (ledgerCode)
            {
                case "S1a-HKD":
                    result.LedgerName = "Sổ doanh thu bán hàng hóa, dịch vụ (Đối tượng không chịu thuế GTGT, không phải nộp thuế TNCN)";
                    BuildS1aLedger(result, revenues, fromDate, toDate, industryFilter, locationFilter);
                    break;
                case "S2a-HKD":
                    result.LedgerName = "Sổ doanh thu bán hàng hóa, dịch vụ (Phương pháp tính thuế theo tỷ lệ % trên doanh thu)";
                    BuildS2aLedger(result, revenues, fromDate, toDate, industryFilter, locationFilter);
                    break;
                case "S2b-HKD":
                    result.LedgerName = "Sổ doanh thu bán hàng hóa, dịch vụ (Phương pháp tính thuế theo thu nhập)";
                    BuildS2bLedger(result, revenues, fromDate, toDate, industryFilter, locationFilter);
                    break;
                case "S2c-HKD":
                    result.LedgerName = "Sổ chi tiết doanh thu và chi phí";
                    BuildS2cLedger(result, revenues, expenses, fromDate, toDate, industryFilter, locationFilter);
                    break;
                case "S2d-HKD":
                    result.LedgerName = "Sổ chi tiết vật liệu, dụng cụ, sản phẩm, hàng hóa";
                    BuildS2dLedger(result, inventoryItems, inventoryTxs, fromDate, toDate, locationFilter);
                    break;
                case "S2e-HKD":
                    result.LedgerName = "Sổ chi tiết tiền (Tiền mặt và Tiền gửi ngân hàng)";
                    BuildS2eLedger(result, revenues, expenses, fromDate, toDate, locationFilter);
                    break;
                case "S3a-HKD":
                    result.LedgerName = "Sổ theo dõi nghĩa vụ thuế khác";
                    BuildS3aLedger(result, revenues, fromDate, toDate);
                    break;
                default:
                    result.LedgerName = "Sổ kế toán hộ kinh doanh";
                    BuildS2aLedger(result, revenues, fromDate, toDate, industryFilter, locationFilter);
                    break;
            }

            return result;
        }

        private void BuildS1aLedger(HouseholdLedgerBookResult result, IEnumerable<HouseholdRevenueEntry> revenues, DateTime fromDate, DateTime toDate, string? industryFilter, int? locationFilter)
        {
            var query = revenues.Where(r => r.TransactionDate >= fromDate && r.TransactionDate <= toDate);
            if (!string.IsNullOrWhiteSpace(industryFilter)) query = query.Where(r => r.IndustryCode == industryFilter);
            if (locationFilter.HasValue) query = query.Where(r => r.LocationId == locationFilter.Value);

            int idx = 1;
            decimal runningBalance = 0;
            foreach (var rev in query.OrderBy(r => r.TransactionDate))
            {
                runningBalance += rev.GrossRevenue;
                result.Rows.Add(new HouseholdLedgerRowViewModel
                {
                    Index = idx++,
                    TransactionDate = rev.TransactionDate,
                    DocumentNo = rev.DocumentNo,
                    DocumentDate = rev.TransactionDate,
                    Description = rev.CustomerName != null ? $"Bán hàng cho {rev.CustomerName}" : "Doanh thu bán hàng hóa, dịch vụ",
                    IndustryCode = rev.IndustryCode,
                    RevenueAmount = rev.GrossRevenue,
                    RunningBalance = runningBalance,
                    Note = rev.DocumentType
                });
            }
            result.TotalDebitInPeriod = runningBalance;
            result.TotalClosingBalance = runningBalance;
        }

        private void BuildS2aLedger(HouseholdLedgerBookResult result, IEnumerable<HouseholdRevenueEntry> revenues, DateTime fromDate, DateTime toDate, string? industryFilter, int? locationFilter)
        {
            var query = revenues.Where(r => r.TransactionDate >= fromDate && r.TransactionDate <= toDate);
            if (!string.IsNullOrWhiteSpace(industryFilter)) query = query.Where(r => r.IndustryCode == industryFilter);
            if (locationFilter.HasValue) query = query.Where(r => r.LocationId == locationFilter.Value);

            int idx = 1;
            decimal totalRevenue = 0;
            foreach (var rev in query.OrderBy(r => r.TransactionDate))
            {
                totalRevenue += rev.TaxableRevenue;
                result.Rows.Add(new HouseholdLedgerRowViewModel
                {
                    Index = idx++,
                    TransactionDate = rev.TransactionDate,
                    DocumentNo = rev.DocumentNo,
                    DocumentDate = rev.TransactionDate,
                    Description = $"Doanh thu ngành {rev.IndustryCode} (GTGT {rev.VatRate}%, TNCN {rev.PitRate}%)",
                    IndustryCode = rev.IndustryCode,
                    RevenueAmount = rev.TaxableRevenue,
                    TaxPayable = rev.VatAmount + rev.PitAmount,
                    RunningBalance = totalRevenue,
                    Note = rev.IsFromInvoice ? "Đã xuất HĐĐT" : rev.DocumentType
                });
            }
            result.TotalDebitInPeriod = totalRevenue;
            result.TotalClosingBalance = totalRevenue;
        }

        private void BuildS2bLedger(HouseholdLedgerBookResult result, IEnumerable<HouseholdRevenueEntry> revenues, DateTime fromDate, DateTime toDate, string? industryFilter, int? locationFilter)
        {
            // Tương tự S2a nhưng ghi nhận doanh thu phục vụ tính theo thu nhập
            BuildS2aLedger(result, revenues, fromDate, toDate, industryFilter, locationFilter);
        }

        private void BuildS2cLedger(HouseholdLedgerBookResult result, IEnumerable<HouseholdRevenueEntry> revenues, IEnumerable<HouseholdExpenseItem> expenses, DateTime fromDate, DateTime toDate, string? industryFilter, int? locationFilter)
        {
            var revQuery = revenues.Where(r => r.TransactionDate >= fromDate && r.TransactionDate <= toDate);
            var expQuery = expenses.Where(e => e.ExpenseDate >= fromDate && e.ExpenseDate <= toDate && e.VerificationStatus == "Approved");

            if (!string.IsNullOrWhiteSpace(industryFilter)) revQuery = revQuery.Where(r => r.IndustryCode == industryFilter);
            if (locationFilter.HasValue)
            {
                revQuery = revQuery.Where(r => r.LocationId == locationFilter.Value);
                expQuery = expQuery.Where(e => e.LocationId == locationFilter.Value);
            }

            var merged = new List<HouseholdLedgerRowViewModel>();

            foreach (var rev in revQuery)
            {
                merged.Add(new HouseholdLedgerRowViewModel
                {
                    TransactionDate = rev.TransactionDate,
                    DocumentNo = rev.DocumentNo,
                    DocumentDate = rev.TransactionDate,
                    Description = $"[Doanh thu] {rev.CustomerName ?? rev.IndustryCode}",
                    IndustryCode = rev.IndustryCode,
                    RevenueAmount = rev.TaxableRevenue,
                    ExpenseAmount = 0
                });
            }

            foreach (var exp in expQuery)
            {
                merged.Add(new HouseholdLedgerRowViewModel
                {
                    TransactionDate = exp.ExpenseDate,
                    DocumentNo = exp.InvoiceNumber ?? $"EXP-{exp.Id}",
                    DocumentDate = exp.InvoiceIssueDate ?? exp.ExpenseDate,
                    Description = $"[Chi phí {exp.ExpenseCategory}] {exp.Description}",
                    IndustryCode = "",
                    RevenueAmount = 0,
                    ExpenseAmount = exp.Amount
                });
            }

            int idx = 1;
            decimal totalRev = 0;
            decimal totalExp = 0;
            foreach (var row in merged.OrderBy(m => m.TransactionDate))
            {
                row.Index = idx++;
                totalRev += row.RevenueAmount;
                totalExp += row.ExpenseAmount;
                row.RunningBalance = totalRev - totalExp;
                result.Rows.Add(row);
            }

            result.TotalDebitInPeriod = totalRev;
            result.TotalCreditInPeriod = totalExp;
            result.TotalClosingBalance = totalRev - totalExp;
        }

        private void BuildS2dLedger(HouseholdLedgerBookResult result, IEnumerable<HouseholdInventoryItem> items, IEnumerable<HouseholdInventoryTransaction> txs, DateTime fromDate, DateTime toDate, int? locationFilter)
        {
            var engine = new HouseholdInventoryEngine();
            var summary = engine.CalculateTotalInventory(items, txs, fromDate, toDate);

            int idx = 1;
            foreach (var d in summary.Details)
            {
                result.Rows.Add(new HouseholdLedgerRowViewModel
                {
                    Index = idx++,
                    TransactionDate = toDate,
                    DocumentNo = d.ItemCode,
                    DocumentDate = toDate,
                    Description = $"{d.ItemName} ({d.Unit}) - Tồn: {d.ClosingQuantity:N2}",
                    RevenueAmount = d.TotalImportValue, // Giá trị nhập
                    ExpenseAmount = d.TotalExportValue, // Giá trị xuất
                    RunningBalance = d.ClosingValue,    // Tồn kho cuối kỳ
                    Note = $"Nhập {d.TotalImportQuantity:N2} | Xuất {d.TotalExportQuantity:N2}"
                });
            }

            result.TotalOpeningBalance = summary.TotalOpeningValue;
            result.TotalDebitInPeriod = summary.TotalImportValue;
            result.TotalCreditInPeriod = summary.TotalExportValue;
            result.TotalClosingBalance = summary.TotalClosingValue;
        }

        private void BuildS2eLedger(HouseholdLedgerBookResult result, IEnumerable<HouseholdRevenueEntry> revenues, IEnumerable<HouseholdExpenseItem> expenses, DateTime fromDate, DateTime toDate, int? locationFilter)
        {
            var revQuery = revenues.Where(r => r.TransactionDate >= fromDate && r.TransactionDate <= toDate);
            var expQuery = expenses.Where(e => e.ExpenseDate >= fromDate && e.ExpenseDate <= toDate && e.VerificationStatus == "Approved");

            var movements = new List<HouseholdLedgerRowViewModel>();

            foreach (var rev in revQuery)
            {
                bool isBank = string.Equals(rev.DocumentType, "BankStatement", StringComparison.OrdinalIgnoreCase);
                movements.Add(new HouseholdLedgerRowViewModel
                {
                    TransactionDate = rev.TransactionDate,
                    DocumentNo = rev.DocumentNo,
                    DocumentDate = rev.TransactionDate,
                    Description = $"Thu tiền bán hàng: {rev.DocumentNo}",
                    CashIn = isBank ? 0 : rev.GrossRevenue,
                    BankIn = isBank ? rev.GrossRevenue : 0,
                    CashOut = 0,
                    BankOut = 0
                });
            }

            foreach (var exp in expQuery)
            {
                bool isBank = string.Equals(exp.PaymentMethod, "BankTransfer", StringComparison.OrdinalIgnoreCase);
                movements.Add(new HouseholdLedgerRowViewModel
                {
                    TransactionDate = exp.ExpenseDate,
                    DocumentNo = exp.InvoiceNumber ?? $"PC-{exp.Id}",
                    DocumentDate = exp.ExpenseDate,
                    Description = $"Chi tiền: {exp.Description}",
                    CashIn = 0,
                    BankIn = 0,
                    CashOut = isBank ? 0 : exp.Amount,
                    BankOut = isBank ? exp.Amount : 0
                });
            }

            int idx = 1;
            decimal runningCash = 0;
            decimal runningBank = 0;
            foreach (var m in movements.OrderBy(m => m.TransactionDate))
            {
                m.Index = idx++;
                runningCash += (m.CashIn - m.CashOut);
                runningBank += (m.BankIn - m.BankOut);
                m.RunningBalance = runningCash + runningBank;
                result.Rows.Add(m);
            }

            result.TotalDebitInPeriod = movements.Sum(m => m.CashIn + m.BankIn);
            result.TotalCreditInPeriod = movements.Sum(m => m.CashOut + m.BankOut);
            result.TotalClosingBalance = runningCash + runningBank;
        }

        private void BuildS3aLedger(HouseholdLedgerBookResult result, IEnumerable<HouseholdRevenueEntry> revenues, DateTime fromDate, DateTime toDate)
        {
            // Sổ theo dõi nghĩa vụ thuế khác (BVMT, TN, TTĐB)
            var query = revenues.Where(r => r.TransactionDate >= fromDate && r.TransactionDate <= toDate && r.IndustryCode == "HOATDONGKHAC");
            int idx = 1;
            foreach (var rev in query)
            {
                result.Rows.Add(new HouseholdLedgerRowViewModel
                {
                    Index = idx++,
                    TransactionDate = rev.TransactionDate,
                    DocumentNo = rev.DocumentNo,
                    DocumentDate = rev.TransactionDate,
                    Description = "Thuế bảo vệ môi trường / Tài nguyên phát sinh",
                    TaxPayable = Math.Round(rev.TaxableRevenue * 0.01m, 0),
                    TaxPaid = 0,
                    Note = "Cần nộp tờ khai riêng theo từng sắc thuế"
                });
            }
        }
    }
}

