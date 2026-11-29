using InvoiceManager.Data;
using InvoiceManager.Models.Entities;
using InvoiceManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InvoiceManager.Controllers
{
    [Authorize]
    public class FeedbackController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ITaxAccountContext _taxAccountContext;
        private readonly IAuditLogService _auditLog;
        private readonly UserManager<ApplicationUser> _userManager;

        public FeedbackController(
            ApplicationDbContext db,
            ITaxAccountContext taxAccountContext,
            IAuditLogService auditLog,
            UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _taxAccountContext = taxAccountContext;
            _auditLog = auditLog;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? requestType, string? status, string? keyword, int? companyId)
        {
            var currentTaxAccountId = await _taxAccountContext.GetCurrentTaxAccountIdAsync();
            var currentTaxAccount = await _taxAccountContext.GetCurrentTaxAccountAsync();
            var accessibleAccounts = await _taxAccountContext.GetAccessibleTaxAccountsAsync();

            bool isAccountant = User.IsInRole("Accountant");
            bool isAdmin = User.IsInRole("Admin") && !isAccountant;

            var accessibleIds = accessibleAccounts.Select(a => a.Id).ToList();

            var query = _db.FeatureRequests
                .Include(f => f.TaxAccount)
                .AsQueryable();

            // Phân quyền thích ứng theo vai trò:
            // - Admin công ty: chỉ nhìn thấy phản hồi thuộc duy nhất công ty của mình
            // - Kế toán: nhìn thấy phản hồi của toàn bộ các công ty trong hệ thống (có thể lọc theo từng công ty)
            if (isAdmin)
            {
                if (currentTaxAccountId.HasValue)
                {
                    query = query.Where(f => f.TaxAccountId == currentTaxAccountId.Value);
                }
                else if (accessibleIds.Any())
                {
                    query = query.Where(f => accessibleIds.Contains(f.TaxAccountId));
                }
                else
                {
                    query = query.Where(f => false);
                }
            }
            else
            {
                if (accessibleIds.Any())
                {
                    query = query.Where(f => accessibleIds.Contains(f.TaxAccountId));
                }

                if (companyId.HasValue && companyId.Value > 0)
                {
                    query = query.Where(f => f.TaxAccountId == companyId.Value);
                }
            }

            if (!string.IsNullOrWhiteSpace(requestType))
            {
                query = query.Where(f => f.RequestType == requestType);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(f => f.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var kw = keyword.Trim();
                query = query.Where(f =>
                    f.Title.Contains(kw) ||
                    f.Description.Contains(kw) ||
                    (f.ContactName != null && f.ContactName.Contains(kw)) ||
                    (f.TaxAccount != null && (f.TaxAccount.CompanyName.Contains(kw) || f.TaxAccount.TaxCode.Contains(kw))));
            }

            var requests = await query.OrderByDescending(f => f.CreatedAt).ToListAsync();

            // Tổng hợp thống kê
            ViewBag.TotalCount = requests.Count;
            ViewBag.PendingCount = requests.Count(r => r.Status == "Chờ tiếp nhận");
            ViewBag.ProcessingCount = requests.Count(r => r.Status == "Đang xử lý");
            ViewBag.CompletedCount = requests.Count(r => r.Status == "Đã xử lý");
            ViewBag.CurrentTaxAccount = currentTaxAccount;
            ViewBag.AccessibleCompanies = accessibleAccounts;
            ViewBag.CompanyIdFilter = companyId;
            ViewBag.RequestTypeFilter = requestType;
            ViewBag.StatusFilter = status;
            ViewBag.Keyword = keyword;
            ViewBag.IsAdmin = isAdmin;
            ViewBag.IsAccountant = isAccountant;
            ViewBag.CanManageStatus = isAccountant || isAdmin;

            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int? taxAccountId,
            string requestType,
            string title,
            string description,
            string? contactName,
            string? contactPhone,
            string? stateSnapshot)
        {
            var accessibleAccounts = await _taxAccountContext.GetAccessibleTaxAccountsAsync();
            var accessibleIds = accessibleAccounts.Select(a => a.Id).ToList();

            int? targetTaxAccountId = null;
            if (taxAccountId.HasValue && taxAccountId.Value > 0 && accessibleIds.Contains(taxAccountId.Value))
            {
                targetTaxAccountId = taxAccountId.Value;
            }
            else
            {
                targetTaxAccountId = await _taxAccountContext.GetCurrentTaxAccountIdAsync();
            }

            if (!targetTaxAccountId.HasValue || !accessibleIds.Contains(targetTaxAccountId.Value))
            {
                if (accessibleAccounts.Any())
                {
                    targetTaxAccountId = accessibleAccounts.First().Id;
                }
                else
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, message = "Chưa chọn tài khoản thuế." });

                    TempData["ErrorMessage"] = "Chưa chọn tài khoản thuế làm việc.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var user = await _userManager.GetUserAsync(User);
            var cleanDesc = description?.Trim() ?? "";
            if (!string.IsNullOrWhiteSpace(stateSnapshot))
            {
                cleanDesc = $"{cleanDesc}\n[Trạng thái chụp]: {stateSnapshot.Trim()}".Trim();
            }

            var item = new FeatureRequest
            {
                TaxAccountId = targetTaxAccountId.Value,
                RequestType = string.IsNullOrWhiteSpace(requestType) ? "Báo lỗi" : requestType.Trim(),
                Title = string.IsNullOrWhiteSpace(title) ? "Yêu cầu từ người dùng" : title.Trim(),
                Description = cleanDesc,
                ContactName = !string.IsNullOrWhiteSpace(contactName) ? contactName.Trim() : (user?.FullName ?? User.Identity?.Name),
                ContactPhone = !string.IsNullOrWhiteSpace(contactPhone) ? contactPhone.Trim() : (user?.PhoneNumber ?? "0903.888.999"),
                Status = "Chờ tiếp nhận",
                CreatedAt = DateTime.Now
            };

            _db.FeatureRequests.Add(item);
            await _db.SaveChangesAsync();

            await _auditLog.LogActionAsync("Gửi phản hồi / yêu cầu", $"{item.RequestType}: {item.Title}", item.Description, targetTaxAccountId.Value);

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, message = "Đã gửi phản hồi kèm trạng thái chụp hệ thống thành công!" });
            }

            TempData["SuccessMessage"] = "Đã gửi phản hồi / báo lỗi kèm chụp trạng thái hệ thống thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var item = await _db.FeatureRequests.FindAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy yêu cầu.";
                return RedirectToAction(nameof(Index));
            }

            if (!await _taxAccountContext.HasAccessToTaxAccountAsync(item.TaxAccountId))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền cập nhật yêu cầu của đơn vị này.";
                return RedirectToAction(nameof(Index));
            }

            item.Status = status;
            await _db.SaveChangesAsync();

            await _auditLog.LogActionAsync("Cập nhật trạng thái yêu cầu", $"ID {item.Id}: {item.Title}", $"Trạng thái mới: {status}", item.TaxAccountId);

            TempData["SuccessMessage"] = $"Đã cập nhật trạng thái phản hồi #{item.Id} thành: {status}";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _db.FeatureRequests.FindAsync(id);
            if (item != null)
            {
                if (!await _taxAccountContext.HasAccessToTaxAccountAsync(item.TaxAccountId))
                {
                    TempData["ErrorMessage"] = "Bạn không có quyền xóa yêu cầu của đơn vị này.";
                    return RedirectToAction(nameof(Index));
                }

                _db.FeatureRequests.Remove(item);
                await _db.SaveChangesAsync();
                await _auditLog.LogActionAsync("Xóa yêu cầu", $"ID {item.Id}: {item.Title}", null, item.TaxAccountId);
                TempData["SuccessMessage"] = "Đã xóa phản hồi / yêu cầu thành công.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
