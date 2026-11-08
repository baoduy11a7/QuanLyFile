using InvoiceManager.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace InvoiceManager.Services.Household.Engines
{
    public interface IHouseholdExpenseEngine
    {
        HouseholdExpenseVerificationResult VerifyExpense(HouseholdExpenseItem expense);
        HouseholdExpenseSummary SummarizeExpenses(IEnumerable<HouseholdExpenseItem> expenses);
        void TransitionState(HouseholdExpenseItem expense, string newStatus, string? reason, string reviewer);
    }

    public class HouseholdExpenseVerificationResult
    {
        public bool IsEligibleForApproval { get; set; }
        public string RecommendedStatus { get; set; } = "PendingVerification";
        public List<string> ValidationErrors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
    }

    public class HouseholdExpenseSummary
    {
        public decimal TotalExpenseAmount { get; set; }
        public decimal ApprovedExpenses { get; set; }
        public decimal PendingExpenses { get; set; }
        public decimal QualifiedExpenses { get; set; }
        public decimal UnqualifiedExpenses { get; set; }
        public decimal NeedsSupplementExpenses { get; set; }
        public int TotalItems { get; set; }
        public Dictionary<string, decimal> ExpenseByCategory { get; set; } = new();
    }

    /// <summary>
    /// Engine quản lý chi phí của hộ kinh doanh với QUY TRÌNH 5 TRẠNG THÁI:
    /// PendingVerification -> Qualified / Unqualified / NeedsSupplement -> Approved
    /// Tuân thủ quy định về hóa đơn hợp pháp và chứng từ thanh toán không dùng tiền mặt >= 20 triệu
    /// </summary>
    public class HouseholdExpenseEngine : IHouseholdExpenseEngine
    {
        public static readonly string StatusPendingVerification = "PendingVerification";
        public static readonly string StatusQualified = "Qualified";
        public static readonly string StatusUnqualified = "Unqualified";
        public static readonly string StatusNeedsSupplement = "NeedsSupplement";
        public static readonly string StatusApproved = "Approved";

        public HouseholdExpenseVerificationResult VerifyExpense(HouseholdExpenseItem expense)
        {
            var result = new HouseholdExpenseVerificationResult();

            if (expense == null)
            {
                result.ValidationErrors.Add("Dữ liệu chi phí không hợp lệ.");
                return result;
            }

            // 1. Kiểm tra số tiền
            if (expense.Amount <= 0)
            {
                result.ValidationErrors.Add("Số tiền chi phí phải lớn hơn 0.");
            }

            // 2. Quy tắc thanh toán không dùng tiền mặt (ngưỡng 20.000.000 đ)
            if (expense.Amount >= 20000000m && !expense.HasNonCashPaymentProof)
            {
                if (string.Equals(expense.PaymentMethod, "Cash", StringComparison.OrdinalIgnoreCase))
                {
                    result.ValidationErrors.Add("Khoản chi từ 20 triệu đồng trở lên thanh toán bằng tiền mặt không đủ điều kiện khấu trừ/tính vào chi phí hợp lý.");
                }
                else
                {
                    result.Warnings.Add("Khoản chi từ 20 triệu đồng cần đính kèm ủy nhiệm chi / sao kê ngân hàng đối soát.");
                }
            }

            // 3. Kiểm tra thông tin hóa đơn chứng từ
            bool hasInvoice = !string.IsNullOrWhiteSpace(expense.InvoiceNumber) &&
                              !string.IsNullOrWhiteSpace(expense.SellerTaxCode);

            if (!hasInvoice)
            {
                if (string.Equals(expense.ExpenseCategory, "Salary", StringComparison.OrdinalIgnoreCase))
                {
                    // Lương nhân viên có thể dùng bảng thanh toán lương kèm CCCD/HĐLĐ
                    result.Warnings.Add("Chi phí lương cần có bảng chấm công, bảng thanh toán lương có chữ ký người nhận.");
                }
                else
                {
                    result.Warnings.Add("Khoản chi chưa có thông tin hóa đơn hợp pháp của người bán.");
                }
            }

            // Quyết định trạng thái đề xuất
            if (result.ValidationErrors.Count > 0)
            {
                result.IsEligibleForApproval = false;
                result.RecommendedStatus = StatusUnqualified;
            }
            else if (result.Warnings.Count > 0)
            {
                result.IsEligibleForApproval = false;
                result.RecommendedStatus = StatusNeedsSupplement;
            }
            else
            {
                result.IsEligibleForApproval = true;
                result.RecommendedStatus = StatusQualified;
            }

            return result;
        }

        public void TransitionState(HouseholdExpenseItem expense, string newStatus, string? reason, string reviewer)
        {
            if (expense == null) return;

            string oldStatus = expense.VerificationStatus;
            expense.VerificationStatus = newStatus;
            expense.ReviewedBy = reviewer;
            expense.ReviewedAt = DateTime.Now;

            if (string.Equals(newStatus, StatusUnqualified, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(newStatus, StatusNeedsSupplement, StringComparison.OrdinalIgnoreCase))
            {
                expense.UnqualifiedReason = reason;
            }
            else
            {
                expense.UnqualifiedReason = null;
            }

            expense.ReviewerNote = $"Chuyển từ [{oldStatus}] sang [{newStatus}] bởi {reviewer} lúc {DateTime.Now:dd/MM/yyyy HH:mm}. Ghi chú: {reason}";
        }

        public HouseholdExpenseSummary SummarizeExpenses(IEnumerable<HouseholdExpenseItem> expenses)
        {
            var summary = new HouseholdExpenseSummary();
            var list = expenses.ToList();

            summary.TotalItems = list.Count;

            foreach (var item in list)
            {
                summary.TotalExpenseAmount += item.Amount;

                if (string.Equals(item.VerificationStatus, StatusApproved, StringComparison.OrdinalIgnoreCase))
                {
                    summary.ApprovedExpenses += item.Amount;
                }
                else if (string.Equals(item.VerificationStatus, StatusQualified, StringComparison.OrdinalIgnoreCase))
                {
                    summary.QualifiedExpenses += item.Amount;
                }
                else if (string.Equals(item.VerificationStatus, StatusPendingVerification, StringComparison.OrdinalIgnoreCase))
                {
                    summary.PendingExpenses += item.Amount;
                }
                else if (string.Equals(item.VerificationStatus, StatusNeedsSupplement, StringComparison.OrdinalIgnoreCase))
                {
                    summary.NeedsSupplementExpenses += item.Amount;
                }
                else if (string.Equals(item.VerificationStatus, StatusUnqualified, StringComparison.OrdinalIgnoreCase))
                {
                    summary.UnqualifiedExpenses += item.Amount;
                }

                // Nhóm theo phân loại chi phí
                string cat = string.IsNullOrWhiteSpace(item.ExpenseCategory) ? "Other" : item.ExpenseCategory;
                if (!summary.ExpenseByCategory.ContainsKey(cat)) summary.ExpenseByCategory[cat] = 0;
                summary.ExpenseByCategory[cat] += item.Amount;
            }

            return summary;
        }
    }
}

