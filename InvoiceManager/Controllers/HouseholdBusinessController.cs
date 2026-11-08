using InvoiceManager.Models.ViewModels;
using InvoiceManager.Services.Household;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace InvoiceManager.Controllers
{
    [Authorize]
    public class HouseholdBusinessController : Controller
    {
        private readonly IHouseholdBusinessService _householdService;

        public HouseholdBusinessController(IHouseholdBusinessService householdService)
        {
            _householdService = householdService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCatalog()
        {
            try
            {
                var catalog = await _householdService.GetCatalogAsync();
                return Json(new { success = true, data = catalog });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult RecommendGroup([FromBody] RevenueRecommendationRequest req)
        {
            try
            {
                decimal est = req?.EstimatedAnnualRevenue ?? 0;
                decimal prev = req?.PreviousYearRevenue ?? 0;
                var rec = _householdService.RecommendGroup(est, prev);
                return Json(new { success = true, data = rec });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> BuildSummary([FromBody] HouseholdCreationRequest req)
        {
            try
            {
                var summary = await _householdService.BuildSummaryAsync(req);
                return Json(new { success = true, data = summary });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] HouseholdCreationRequest req)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Dữ liệu nhập không hợp lệ. Vui lòng kiểm tra lại." });
                }

                if (string.IsNullOrWhiteSpace(req.SelectedGroup) || string.IsNullOrWhiteSpace(req.SelectedMethod))
                {
                    return Json(new { success = false, message = "Vui lòng chọn nhóm và phương pháp tính thuế cho hộ kinh doanh." });
                }

                string userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
                var account = await _householdService.CreateHouseholdBusinessAsync(req, userId);

                return Json(new
                {
                    success = true,
                    message = $"Thêm mới hộ kinh doanh '{account.CompanyName}' thành công!",
                    taxAccountId = account.Id,
                    taxCode = account.TaxCode,
                    companyName = account.CompanyName,
                    businessType = account.BusinessType
                });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi lưu hộ kinh doanh: " + ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeGroup([FromBody] ChangeHouseholdGroupRequest req)
        {
            try
            {
                string userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
                bool result = await _householdService.ChangeHouseholdGroupAsync(req, userId);
                if (result)
                {
                    return Json(new { success = true, message = "Chuyển nhóm tính thuế thành công và đã ghi nhận lịch sử." });
                }
                return Json(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh để chuyển nhóm." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    public class RevenueRecommendationRequest
    {
        public decimal EstimatedAnnualRevenue { get; set; }
        public decimal PreviousYearRevenue { get; set; }
    }
}

