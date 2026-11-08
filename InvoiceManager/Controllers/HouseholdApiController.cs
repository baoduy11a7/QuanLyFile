using InvoiceManager.Data;
using InvoiceManager.Models.Entities;
using InvoiceManager.Services;
using InvoiceManager.Services.Household;
using InvoiceManager.Services.Household.Engines;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceManager.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/household")]
    public class HouseholdApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ITaxAccountContext _taxAccountContext;
        private readonly IHouseholdVATEngine _vatEngine;
        private readonly IHouseholdPITEngine _pitEngine;
        private readonly IHouseholdTaxClassificationEngine _classificationEngine;
        private readonly IHouseholdRevenueEngine _revenueEngine;
        private readonly IHouseholdExpenseEngine _expenseEngine;
        private readonly IHouseholdInventoryEngine _inventoryEngine;
        private readonly IHouseholdAccountingEngine _accountingEngine;
        private readonly IHouseholdDeclarationEngine _declarationEngine;
        private readonly IHouseholdTaxSubmissionEngine _submissionEngine;

        public HouseholdApiController(
            ApplicationDbContext db,
            ITaxAccountContext taxAccountContext,
            IHouseholdVATEngine vatEngine,
            IHouseholdPITEngine pitEngine,
            IHouseholdTaxClassificationEngine classificationEngine,
            IHouseholdRevenueEngine revenueEngine,
            IHouseholdExpenseEngine expenseEngine,
            IHouseholdInventoryEngine inventoryEngine,
            IHouseholdAccountingEngine accountingEngine,
            IHouseholdDeclarationEngine declarationEngine,
            IHouseholdTaxSubmissionEngine submissionEngine)
        {
            _db = db;
            _taxAccountContext = taxAccountContext;
            _vatEngine = vatEngine;
            _pitEngine = pitEngine;
            _classificationEngine = classificationEngine;
            _revenueEngine = revenueEngine;
            _expenseEngine = expenseEngine;
            _inventoryEngine = inventoryEngine;
            _accountingEngine = accountingEngine;
            _declarationEngine = declarationEngine;
            _submissionEngine = submissionEngine;
        }

        private async Task<(TaxAccount? Account, HouseholdBusinessProfile? Profile)> GetCurrentContextAsync()
        {
            var account = await _taxAccountContext.GetCurrentTaxAccountAsync();
            if (account == null) return (null, null);

            var profile = await _db.HouseholdBusinessProfiles
                .Include(p => p.Industries)
                .Include(p => p.Locations)
                .Include(p => p.RevenueChannels)
                .FirstOrDefaultAsync(p => p.TaxAccountId == account.Id);

            return (account, profile);
        }

        // 1. Module HouseholdProfile
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (account == null) return NotFound(new { success = false, message = "Chưa chọn tài khoản làm việc." });

            return Ok(new
            {
                success = true,
                account = new { account.Id, account.TaxCode, account.CompanyName, account.BusinessType, account.Address },
                profile
            });
        }

        // 2. Module HouseholdLocations (Đa địa điểm kinh doanh, kho hàng)
        [HttpGet("locations")]
        public async Task<IActionResult> GetLocations()
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            var locations = await _db.HouseholdLocations
                .Where(l => l.HouseholdProfileId == profile.Id)
                .OrderByDescending(l => l.IsPrimary)
                .ThenBy(l => l.LocationCode)
                .ToListAsync();

            return Ok(new { success = true, data = locations });
        }

        [HttpPost("locations")]
        public async Task<IActionResult> SaveLocation([FromBody] HouseholdLocation model)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            if (model.Id > 0)
            {
                var existing = await _db.HouseholdLocations.FirstOrDefaultAsync(l => l.Id == model.Id && l.HouseholdProfileId == profile.Id);
                if (existing == null) return NotFound(new { success = false, message = "Không tìm thấy địa điểm kinh doanh." });

                existing.LocationCode = model.LocationCode;
                existing.LocationName = model.LocationName;
                existing.Address = model.Address;
                existing.ProvinceCity = model.ProvinceCity;
                existing.District = model.District;
                existing.Ward = model.Ward;
                existing.HeadPersonName = model.HeadPersonName;
                existing.PhoneNumber = model.PhoneNumber;
                existing.IsPrimary = model.IsPrimary;
                existing.IsActive = model.IsActive;
            }
            else
            {
                model.HouseholdProfileId = profile.Id;
                model.CreatedAt = DateTime.Now;
                _db.HouseholdLocations.Add(model);
            }

            await _db.SaveChangesAsync();
            return Ok(new { success = true, message = "Lưu địa điểm kinh doanh thành công.", data = model });
        }

        // 3. Module HouseholdRevenue (Đa nguồn doanh thu kèm chống trùng lặp 2 lớp)
        [HttpGet("revenues")]
        public async Task<IActionResult> GetRevenues([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] int? locationId)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            var query = _db.HouseholdRevenueEntries.Where(r => r.HouseholdProfileId == profile.Id);
            if (fromDate.HasValue) query = query.Where(r => r.TransactionDate >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(r => r.TransactionDate <= toDate.Value);
            if (locationId.HasValue) query = query.Where(r => r.LocationId == locationId.Value);

            var list = await query.OrderByDescending(r => r.TransactionDate).ToListAsync();
            var summary = _revenueEngine.SummarizeRevenues(list);

            return Ok(new { success = true, data = list, summary });
        }

        [HttpPost("revenues")]
        public async Task<IActionResult> AddRevenue([FromBody] HouseholdRevenueEntry entry)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            entry.HouseholdProfileId = profile.Id;
            entry.CreatedAt = DateTime.Now;

            // Sinh Hash chống trùng lặp Lớp 2
            entry.DeduplicationHash = _revenueEngine.GenerateDeduplicationHash(
                profile.Id, entry.TransactionDate, entry.DocumentNo, entry.GrossRevenue, entry.DocumentType);

            // Kiểm tra trùng lặp
            var existingEntries = await _db.HouseholdRevenueEntries
                .Where(r => r.HouseholdProfileId == profile.Id)
                .ToListAsync();

            if (_revenueEngine.IsDuplicateEntry(entry, existingEntries))
            {
                return BadRequest(new { success = false, message = "Giao dịch này bị trùng lặp chứng từ/ngày/số tiền (cơ chế chống trùng lặp 2 lớp)." });
            }

            _db.HouseholdRevenueEntries.Add(entry);
            await _db.SaveChangesAsync();

            return Ok(new { success = true, message = "Thêm giao dịch doanh thu thành công.", data = entry });
        }

        // 4. Module HouseholdExpense (Quy trình 5 trạng thái)
        [HttpGet("expenses")]
        public async Task<IActionResult> GetExpenses([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] string? status)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            var query = _db.HouseholdExpenseItems.Where(e => e.HouseholdProfileId == profile.Id);
            if (fromDate.HasValue) query = query.Where(e => e.ExpenseDate >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(e => e.ExpenseDate <= toDate.Value);
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(e => e.VerificationStatus == status);

            var list = await query.OrderByDescending(e => e.ExpenseDate).ToListAsync();
            var summary = _expenseEngine.SummarizeExpenses(list);

            return Ok(new { success = true, data = list, summary });
        }

        [HttpPost("expenses")]
        public async Task<IActionResult> AddExpense([FromBody] HouseholdExpenseItem item)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            item.HouseholdProfileId = profile.Id;
            item.CreatedAt = DateTime.Now;

            // Thẩm định tự động bước đầu
            var verifyResult = _expenseEngine.VerifyExpense(item);
            item.VerificationStatus = verifyResult.RecommendedStatus;
            if (!verifyResult.IsEligibleForApproval && verifyResult.ValidationErrors.Count > 0)
            {
                item.UnqualifiedReason = string.Join("; ", verifyResult.ValidationErrors);
            }

            _db.HouseholdExpenseItems.Add(item);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                message = "Đã lưu khoản chi phí và thẩm định trạng thái ban đầu.",
                data = item,
                verification = verifyResult
            });
        }

        [HttpPost("expenses/{id}/transition")]
        public async Task<IActionResult> TransitionExpenseState(int id, [FromBody] ExpenseTransitionRequest req)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            var expense = await _db.HouseholdExpenseItems.FirstOrDefaultAsync(e => e.Id == id && e.HouseholdProfileId == profile.Id);
            if (expense == null) return NotFound(new { success = false, message = "Không tìm thấy chi phí." });

            string reviewer = User.Identity?.Name ?? "Kế toán";
            _expenseEngine.TransitionState(expense, req.NewStatus, req.Reason, reviewer);

            await _db.SaveChangesAsync();
            return Ok(new { success = true, message = $"Đã chuyển chi phí sang trạng thái [{req.NewStatus}].", data = expense });
        }

        // 5. Module HouseholdInventory (Sổ S2d vật liệu, dụng cụ, hàng hóa)
        [HttpGet("inventory")]
        public async Task<IActionResult> GetInventory([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            var from = fromDate ?? new DateTime(DateTime.Now.Year, 1, 1);
            var to = toDate ?? DateTime.Now;

            var items = await _db.HouseholdInventoryItems.Where(i => i.HouseholdProfileId == profile.Id && i.IsActive).ToListAsync();
            var txs = await _db.HouseholdInventoryTransactions.Where(t => t.HouseholdProfileId == profile.Id).ToListAsync();

            var summary = _inventoryEngine.CalculateTotalInventory(items, txs, from, to);
            return Ok(new { success = true, data = summary });
        }

        // 6. Module HouseholdAccountingEngine (7 Sổ kế toán Thông tư 152/2025/TT-BTC)
        [HttpGet("ledgers/{ledgerCode}")]
        public async Task<IActionResult> GetLedgerBook(
            string ledgerCode,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] string? industryFilter,
            [FromQuery] int? locationFilter)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            var from = fromDate ?? new DateTime(DateTime.Now.Year, 1, 1);
            var to = toDate ?? DateTime.Now;

            var revs = await _db.HouseholdRevenueEntries.Where(r => r.HouseholdProfileId == profile.Id).ToListAsync();
            var exps = await _db.HouseholdExpenseItems.Where(e => e.HouseholdProfileId == profile.Id).ToListAsync();
            var invItems = await _db.HouseholdInventoryItems.Where(i => i.HouseholdProfileId == profile.Id).ToListAsync();
            var invTxs = await _db.HouseholdInventoryTransactions.Where(t => t.HouseholdProfileId == profile.Id).ToListAsync();

            var book = _accountingEngine.BuildLedgerBook(ledgerCode, profile, revs, exps, invItems, invTxs, from, to, industryFilter, locationFilter);
            return Ok(new { success = true, data = book });
        }

        // 7. Module HouseholdDeclarationEngine & SubmissionEngine (Tờ khai 01/CNKD & nộp điện tử)
        [HttpGet("declarations/calculate")]
        public async Task<IActionResult> CalculateDeclaration(
            [FromQuery] string formCode = "01/CNKD",
            [FromQuery] string periodType = "Quarter",
            [FromQuery] int periodNumber = 1,
            [FromQuery] int year = 2026)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            DateTime fromDate = periodType == "Quarter"
                ? new DateTime(year, (periodNumber - 1) * 3 + 1, 1)
                : new DateTime(year, periodNumber, 1);
            DateTime toDate = periodType == "Quarter"
                ? fromDate.AddMonths(3).AddDays(-1)
                : fromDate.AddMonths(1).AddDays(-1);

            var revs = await _db.HouseholdRevenueEntries
                .Where(r => r.HouseholdProfileId == profile.Id && r.TransactionDate >= fromDate && r.TransactionDate <= toDate)
                .ToListAsync();

            var exps = await _db.HouseholdExpenseItems
                .Where(e => e.HouseholdProfileId == profile.Id && e.ExpenseDate >= fromDate && e.ExpenseDate <= toDate)
                .ToListAsync();

            var indConfigs = await _db.IndustryRateConfigs.Where(i => i.IsActive).ToListAsync();
            var vatRates = indConfigs.ToDictionary(i => i.IndustryCode, i => i.VatRate);
            var pitRates = indConfigs.ToDictionary(i => i.IndustryCode, i => i.PitRate);

            var model = _declarationEngine.BuildDeclaration(profile, revs, exps, formCode, periodType, periodNumber, year, vatRates, pitRates);
            return Ok(new { success = true, data = model });
        }

        [HttpPost("declarations/submit")]
        public async Task<IActionResult> SubmitDeclaration([FromBody] HouseholdDeclarationModel model)
        {
            var (account, profile) = await GetCurrentContextAsync();
            if (profile == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ hộ kinh doanh." });

            // Sinh XML
            string xml = _submissionEngine.GenerateDeclarationXml(model);

            // Gửi nộp điện tử mô phỏng
            var subResult = _submissionEngine.SubmitDeclaration(xml, model.TaxCode, model.TaxAuthority);

            // Lưu hồ sơ tờ khai vào CSDL
            var entity = new HouseholdTaxDeclaration
            {
                HouseholdProfileId = profile.Id,
                DeclarationForm = model.FormCode,
                TaxPeriodType = model.PeriodType,
                TaxPeriod = $"{model.PeriodType[0]}{model.PeriodNumber}/{model.Year}",
                Year = model.Year,
                IsFirstSubmission = model.IsFirstSubmission,
                AdditionalTimes = model.AdditionalTimes,
                TotalGrossRevenue = model.TotalGrossRevenue,
                TotalTaxableRevenue = model.TotalTaxableRevenue,
                TotalVatPayable = model.TotalVatPayable,
                TotalPitPayable = model.TotalPitPayable,
                TotalWithheldTax = model.TotalWithheldTax,
                RemainingVatToPay = model.RemainingVatToPay,
                RemainingPitToPay = model.RemainingPitToPay,
                Status = subResult.IsSuccess ? "Submitted" : "Rejected",
                XmlPayload = xml,
                SubmissionReferenceCode = subResult.ReferenceCode,
                SubmissionDate = subResult.IsSuccess ? subResult.SubmissionTime : null,
                SubmissionResponse = subResult.Message,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _db.HouseholdTaxDeclarations.Add(entity);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                success = subResult.IsSuccess,
                message = subResult.Message,
                referenceCode = subResult.ReferenceCode,
                receiptNumber = subResult.ReceiptNumber,
                xmlPayload = xml
            });
        }

        [HttpPost("declarations/export-xml")]
        public IActionResult ExportDeclarationXml([FromBody] HouseholdDeclarationModel model)
        {
            string xml = _submissionEngine.GenerateDeclarationXml(model);
            byte[] bytes = Encoding.UTF8.GetBytes(xml);
            string filename = $"ToKhai_{model.FormCode.Replace("/", "_")}_{model.TaxCode}_{model.Year}_{model.PeriodNumber}.xml";
            return File(bytes, "application/xml", filename);
        }
    }

    public class ExpenseTransitionRequest
    {
        public string NewStatus { get; set; } = string.Empty;
        public string? Reason { get; set; }
    }
}

