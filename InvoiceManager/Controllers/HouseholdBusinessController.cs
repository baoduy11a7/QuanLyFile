using InvoiceManager.Models.ViewModels;
using InvoiceManager.Services.Household;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

using ClosedXML.Excel;
using InvoiceManager.Data;
using InvoiceManager.Models.Entities;
using InvoiceManager.Models.ViewModels;
using InvoiceManager.Services;
using InvoiceManager.Services.Household;
using InvoiceManager.Services.Household.Engines;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceManager.Controllers
{
    [Authorize]
    public class HouseholdBusinessController : Controller
    {
        private readonly IHouseholdBusinessService _householdService;
        private readonly ITaxAccountContext _taxAccountContext;
        private readonly ApplicationDbContext _db;
        private readonly IHouseholdAccountingEngine _accountingEngine;
        private readonly IHouseholdDeclarationEngine _declarationEngine;
        private readonly IHouseholdTaxSubmissionEngine _submissionEngine;

        public HouseholdBusinessController(
            IHouseholdBusinessService householdService,
            ITaxAccountContext taxAccountContext,
            ApplicationDbContext db,
            IHouseholdAccountingEngine accountingEngine,
            IHouseholdDeclarationEngine declarationEngine,
            IHouseholdTaxSubmissionEngine submissionEngine)
        {
            _householdService = householdService;
            _taxAccountContext = taxAccountContext;
            _db = db;
            _accountingEngine = accountingEngine;
            _declarationEngine = declarationEngine;
            _submissionEngine = submissionEngine;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string period = null, int year = 2026)
        {
            var currentAccount = await _taxAccountContext.GetCurrentTaxAccountAsync();
            if (currentAccount == null)
            {
                return RedirectToAction("Index", "TaxAccount");
            }

            var profile = await _db.HouseholdBusinessProfiles
                .Include(p => p.Industries)
                .Include(p => p.Locations)
                .Include(p => p.RevenueChannels)
                .FirstOrDefaultAsync(p => p.TaxAccountId == currentAccount.Id);

            // Tự động xác định Quý mặc định nếu người dùng chưa chọn
            if (string.IsNullOrWhiteSpace(period))
            {
                var latestInvoice = await _db.Invoices
                    .Where(i => i.TaxAccountId == currentAccount.Id)
                    .OrderByDescending(i => i.IssueDate)
                    .FirstOrDefaultAsync();

                if (latestInvoice != null && latestInvoice.IssueDate.Year == year)
                {
                    int q = (latestInvoice.IssueDate.Month - 1) / 3 + 1;
                    period = $"Q{q}";
                }
                else
                {
                    int q = (DateTime.Now.Month - 1) / 3 + 1;
                    period = $"Q{q}";
                }
            }

            DateTime fromDate;
            DateTime toDate;
            int periodNumber = 1;

            switch (period.ToUpperInvariant())
            {
                case "Q1":
                    periodNumber = 1;
                    fromDate = new DateTime(year, 1, 1);
                    toDate = new DateTime(year, 3, 31, 23, 59, 59);
                    break;
                case "Q2":
                    periodNumber = 2;
                    fromDate = new DateTime(year, 4, 1);
                    toDate = new DateTime(year, 6, 30, 23, 59, 59);
                    break;
                case "Q3":
                    periodNumber = 3;
                    fromDate = new DateTime(year, 7, 1);
                    toDate = new DateTime(year, 9, 30, 23, 59, 59);
                    break;
                case "Q4":
                    periodNumber = 4;
                    fromDate = new DateTime(year, 10, 1);
                    toDate = new DateTime(year, 12, 31, 23, 59, 59);
                    break;
                case "YEAR":
                    periodNumber = 1;
                    fromDate = new DateTime(year, 1, 1);
                    toDate = new DateTime(year, 12, 31, 23, 59, 59);
                    break;
                default:
                    period = "Q4";
                    periodNumber = 4;
                    fromDate = new DateTime(year, 10, 1);
                    toDate = new DateTime(year, 12, 31, 23, 59, 59);
                    break;
            }

            var salesInvoices = await _db.Invoices
                .Where(i => i.TaxAccountId == currentAccount.Id && i.InvoiceType == "BanRa" && i.IssueDate >= fromDate && i.IssueDate <= toDate)
                .OrderByDescending(i => i.IssueDate)
                .ToListAsync();

            var purchaseInvoices = await _db.Invoices
                .Where(i => i.TaxAccountId == currentAccount.Id && i.InvoiceType == "MuaVao" && i.IssueDate >= fromDate && i.IssueDate <= toDate)
                .OrderByDescending(i => i.IssueDate)
                .ToListAsync();

            ViewBag.CurrentAccount = currentAccount;
            ViewBag.Profile = profile;
            ViewBag.Period = period;
            ViewBag.Year = year;
            ViewBag.PeriodNumber = periodNumber;
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            ViewBag.SalesInvoices = salesInvoices;
            ViewBag.PurchaseInvoices = purchaseInvoices;

            return View(profile);
        }

        [HttpGet]
        public async Task<IActionResult> GetProfileData()
        {
            var currentAccount = await _taxAccountContext.GetCurrentTaxAccountAsync();
            if (currentAccount == null) return Json(new { success = false, message = "Chưa chọn tài khoản." });

            var profile = await _db.HouseholdBusinessProfiles
                .Include(p => p.Industries)
                .FirstOrDefaultAsync(p => p.TaxAccountId == currentAccount.Id);

            return Json(new
            {
                success = true,
                account = new
                {
                    currentAccount.Id,
                    currentAccount.TaxCode,
                    currentAccount.CompanyName,
                    currentAccount.Representative,
                    currentAccount.Address,
                    currentAccount.BusinessType
                },
                profile = profile != null ? new
                {
                    profile.Id,
                    profile.OwnerName,
                    profile.IdNumber,
                    profile.TaxAuthority,
                    profile.EstimatedAnnualRevenue,
                    profile.PreviousYearRevenue,
                    profile.SelectedGroup,
                    profile.SelectedMethod,
                    profile.HasOtherTaxes,
                    profile.BusinessStartDate,
                    Industries = profile.Industries.Select(i => new { i.IndustryCode, i.IndustryName, i.VatRate, i.PitRate }).ToList()
                } : null
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateHouseholdProfileRequest req)
        {
            try
            {
                var currentAccount = await _taxAccountContext.GetCurrentTaxAccountAsync();
                if (currentAccount == null) return Json(new { success = false, message = "Chưa chọn tài khoản." });

                var profile = await _db.HouseholdBusinessProfiles
                    .Include(p => p.Industries)
                    .Include(p => p.ChangeLogs)
                    .FirstOrDefaultAsync(p => p.TaxAccountId == currentAccount.Id);

                if (profile == null)
                {
                    profile = new HouseholdBusinessProfile
                    {
                        TaxAccountId = currentAccount.Id,
                        OwnerName = currentAccount.Representative ?? currentAccount.CompanyName,
                        IdNumber = currentAccount.TaxCode,
                        CreatedAt = DateTime.Now
                    };
                    _db.HouseholdBusinessProfiles.Add(profile);
                }

                // Ghi audit log nếu đổi nhóm
                if (!string.Equals(profile.SelectedGroup, req.SelectedGroup) || !string.Equals(profile.SelectedMethod, req.SelectedMethod))
                {
                    profile.ChangeLogs.Add(new HouseholdGroupChangeLog
                    {
                        HouseholdProfileId = profile.Id,
                        FromGroup = profile.SelectedGroup,
                        ToGroup = req.SelectedGroup,
                        FromMethod = profile.SelectedMethod,
                        ToMethod = req.SelectedMethod,
                        EffectiveDate = DateTime.Today,
                        Reason = "Người dùng cập nhật từ Thiết lập nhóm HKD",
                        ChangedBy = User.Identity?.Name ?? "User",
                        CreatedAt = DateTime.Now
                    });
                }

                profile.SelectedGroup = req.SelectedGroup;
                profile.SelectedMethod = req.SelectedMethod;
                profile.EstimatedAnnualRevenue = req.EstimatedAnnualRevenue;
                profile.PreviousYearRevenue = req.PreviousYearRevenue;
                profile.HasOtherTaxes = req.HasOtherTaxes;
                profile.UpdatedAt = DateTime.Now;

                // Cập nhật ngành nghề
                if (req.IndustryCodes != null && req.IndustryCodes.Any())
                {
                    _db.HouseholdBusinessIndustries.RemoveRange(profile.Industries);
                    var indConfigs = await _db.IndustryRateConfigs.Where(i => req.IndustryCodes.Contains(i.IndustryCode)).ToListAsync();
                    foreach (var cfg in indConfigs)
                    {
                        profile.Industries.Add(new HouseholdBusinessIndustry
                        {
                            IndustryCode = cfg.IndustryCode,
                            IndustryName = cfg.IndustryName,
                            VatRate = cfg.VatRate,
                            PitRate = cfg.PitRate
                        });
                    }
                }

                await _db.SaveChangesAsync();

                return Json(new { success = true, message = "Cập nhật thiết lập nhóm và phương pháp tính thuế thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi khi cập nhật: " + ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportLedgerExcel(string ledgerCode = "S1a", DateTime? fromDate = null, DateTime? toDate = null)
        {
            var currentAccount = await _taxAccountContext.GetCurrentTaxAccountAsync();
            if (currentAccount == null) return RedirectToAction("Index");

            var profile = await _db.HouseholdBusinessProfiles
                .Include(p => p.Industries)
                .FirstOrDefaultAsync(p => p.TaxAccountId == currentAccount.Id);

            var from = fromDate ?? new DateTime(DateTime.Now.Year, 1, 1);
            var to = toDate ?? new DateTime(DateTime.Now.Year, 12, 31, 23, 59, 59);

            // Lấy giao dịch theo đúng khoảng thời gian
            var revs = await _db.HouseholdRevenueEntries
                .Where(r => r.HouseholdProfileId == (profile != null ? profile.Id : 0) && r.TransactionDate >= from && r.TransactionDate <= to)
                .ToListAsync();
            // Nếu chưa có trong bảng HouseholdRevenueEntries, tự động đổ từ hóa đơn bán ra trong khoảng thời gian
            if (!revs.Any())
            {
                var salesInvoices = await _db.Invoices
                    .Where(i => i.TaxAccountId == currentAccount.Id && i.InvoiceType == "BanRa" && i.IssueDate >= from && i.IssueDate <= to)
                    .OrderBy(i => i.IssueDate)
                    .ToListAsync();

                revs = salesInvoices.Select(i => new HouseholdRevenueEntry
                {
                    TransactionDate = i.IssueDate,
                    DocumentNo = i.InvoiceNumber,
                    DocumentType = "Invoice",
                    IndustryCode = "PP_HANGHOA",
                    CustomerName = i.BuyerName,
                    CustomerTaxCode = i.BuyerTaxCode,
                    GrossRevenue = i.TotalAmount,
                    TaxableRevenue = i.AmountBeforeTax > 0 ? i.AmountBeforeTax : i.TotalAmount,
                    VatRate = 1.0m,
                    VatAmount = i.TaxAmount,
                    PitRate = 0.5m,
                    PitAmount = Math.Round((i.AmountBeforeTax > 0 ? i.AmountBeforeTax : i.TotalAmount) * 0.005m, 0),
                    IsFromInvoice = true
                }).ToList();
            }

            var exps = await _db.HouseholdExpenseItems.Where(e => e.HouseholdProfileId == (profile != null ? profile.Id : 0)).ToListAsync();
            var invItems = await _db.HouseholdInventoryItems.Where(i => i.HouseholdProfileId == (profile != null ? profile.Id : 0)).ToListAsync();
            var invTxs = await _db.HouseholdInventoryTransactions.Where(t => t.HouseholdProfileId == (profile != null ? profile.Id : 0)).ToListAsync();

            var book = _accountingEngine.BuildLedgerBook(
                ledgerCode.EndsWith("-HKD") ? ledgerCode : $"{ledgerCode}-HKD",
                profile ?? new HouseholdBusinessProfile { OwnerName = currentAccount.Representative ?? currentAccount.CompanyName },
                revs, exps, invItems, invTxs, from, to);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add($"So_{ledgerCode}_HKD");
            ws.ShowGridLines = true;

            // Thông tin đơn vị (Merge ngang nhiều cột để không làm phình cột STT)
            ws.Cell("A1").Value = $"ĐƠN VỊ: {currentAccount.CompanyName.ToUpperInvariant()}";
            ws.Range("A1:G1").Merge().Style.Font.SetBold(true).Font.SetFontSize(11);
            ws.Cell("A2").Value = $"MÃ SỐ THUẾ: {currentAccount.TaxCode} - ĐỊA CHỈ: {currentAccount.Address}";
            ws.Range("A2:I2").Merge().Style.Font.SetItalic(true).Font.SetFontSize(10);

            // Tiêu đề sổ
            ws.Cell("A4").Value = book.LedgerName.ToUpperInvariant();
            ws.Range("A4:I4").Merge().Style.Font.SetBold(true).Font.SetFontSize(13).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell("A5").Value = $"(Ban hành kèm theo {book.LegalBasis})";
            ws.Range("A5:I5").Merge().Style.Font.SetItalic(true).Font.SetFontSize(9.5).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell("A6").Value = $"Kỳ ghi sổ: Từ ngày {from:dd/MM/yyyy} đến ngày {to:dd/MM/yyyy}";
            ws.Range("A6:I6").Merge().Style.Font.SetItalic(true).Font.SetFontSize(10).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // Header bảng
            int startRow = 8;
            string[] headers = { "STT", "Ngày ghi sổ", "Số hiệu CT", "Ngày CT", "Diễn giải", "Doanh thu (đ)", "Thuế GTGT (đ)", "Tổng thanh toán (đ)", "Ghi chú" };
            for (int col = 0; col < headers.Length; col++)
            {
                var cell = ws.Cell(startRow, col + 1);
                cell.Value = headers[col];
                cell.Style.Font.SetBold(true).Font.SetFontSize(10);
                cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#F1F5F9"));
                cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                cell.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
            }

            int rowIdx = startRow + 1;
            decimal sumRev = 0, sumVat = 0, sumTotal = 0;

            foreach (var r in book.Rows)
            {
                ws.Cell(rowIdx, 1).SetValue(r.Index).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(rowIdx, 2).SetValue(r.TransactionDate.ToString("dd/MM/yyyy")).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(rowIdx, 3).SetValue(r.DocumentNo).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(rowIdx, 4).SetValue(r.DocumentDate.ToString("dd/MM/yyyy")).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(rowIdx, 5).SetValue(r.Description);
                ws.Cell(rowIdx, 6).SetValue(r.RevenueAmount).Style.NumberFormat.Format = "#,##0";
                ws.Cell(rowIdx, 7).SetValue(r.TaxPayable).Style.NumberFormat.Format = "#,##0";
                ws.Cell(rowIdx, 8).SetValue(r.RunningBalance).Style.NumberFormat.Format = "#,##0";
                ws.Cell(rowIdx, 9).SetValue(r.Note ?? "");

                for (int c = 1; c <= 9; c++)
                {
                    ws.Cell(rowIdx, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    ws.Cell(rowIdx, c).Style.Font.SetFontSize(9.5);
                }

                sumRev += r.RevenueAmount;
                sumVat += r.TaxPayable;
                sumTotal += r.RunningBalance;
                rowIdx++;
            }

            // Dòng tổng cộng
            ws.Cell(rowIdx, 1).Value = "TỔNG CỘNG PHÁT SINH TRONG KỲ";
            ws.Range(rowIdx, 1, rowIdx, 5).Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell(rowIdx, 6).SetValue(sumRev).Style.Font.SetBold(true).NumberFormat.Format = "#,##0";
            ws.Cell(rowIdx, 7).SetValue(sumVat).Style.Font.SetBold(true).NumberFormat.Format = "#,##0";
            ws.Cell(rowIdx, 8).SetValue(sumTotal).Style.Font.SetBold(true).NumberFormat.Format = "#,##0";
            ws.Cell(rowIdx, 9).Value = "";

            for (int c = 1; c <= 9; c++)
            {
                ws.Cell(rowIdx, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                ws.Cell(rowIdx, c).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#F8FAFC"));
            }

            // Ký tên
            int sigRow = rowIdx + 2;
            ws.Cell(sigRow, 7).Value = $"Ngày {DateTime.Now.Day} tháng {DateTime.Now.Month} năm {DateTime.Now.Year}";
            ws.Range(sigRow, 7, sigRow, 9).Merge().Style.Font.SetItalic(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell(sigRow + 1, 2).Value = "NGƯỜI LẬP BIỂU";
            ws.Range(sigRow + 1, 2, sigRow + 1, 4).Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell(sigRow + 1, 7).Value = "CHỦ HỘ KINH DOANH";
            ws.Range(sigRow + 1, 7, sigRow + 1, 9).Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // Tự động căn chỉnh độ rộng các cột nội dung (từ cột 2 đến cột 9)
            ws.Columns(2, 9).AdjustToContents(startRow, rowIdx);
            // Cột STT (cột 1) đặt độ rộng nhỏ gọn vừa vặn cho số thứ tự (chuẩn 6 - 7 ký tự)
            ws.Column(1).Width = 6.5;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            string fileName = $"So_{ledgerCode}_HKD_{currentAccount.TaxCode}_{DateTime.Now:yyyyMMdd}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> ExportDeclarationExcel(string formCode = "01/CNKD", string periodType = "Quarter", int periodNumber = 1, int year = 2026)
        {
            var currentAccount = await _taxAccountContext.GetCurrentTaxAccountAsync();
            if (currentAccount == null) return RedirectToAction("Index");

            var profile = await _db.HouseholdBusinessProfiles
                .Include(p => p.Industries)
                .FirstOrDefaultAsync(p => p.TaxAccountId == currentAccount.Id);

            DateTime fromDate;
            DateTime toDate;
            if (string.Equals(periodType, "Year", StringComparison.OrdinalIgnoreCase))
            {
                fromDate = new DateTime(year, 1, 1);
                toDate = new DateTime(year, 12, 31, 23, 59, 59);
            }
            else if (string.Equals(periodType, "Quarter", StringComparison.OrdinalIgnoreCase))
            {
                fromDate = new DateTime(year, (periodNumber - 1) * 3 + 1, 1);
                toDate = fromDate.AddMonths(3).AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);
            }
            else
            {
                fromDate = new DateTime(year, periodNumber, 1);
                toDate = fromDate.AddMonths(1).AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            var revs = await _db.HouseholdRevenueEntries
                .Where(r => r.HouseholdProfileId == (profile != null ? profile.Id : 0) && r.TransactionDate >= fromDate && r.TransactionDate <= toDate)
                .ToListAsync();

            if (!revs.Any())
            {
                var salesInvoices = await _db.Invoices
                    .Where(i => i.TaxAccountId == currentAccount.Id && i.InvoiceType == "BanRa" && i.IssueDate >= fromDate && i.IssueDate <= toDate)
                    .ToListAsync();

                revs = salesInvoices.Select(i => new HouseholdRevenueEntry
                {
                    TransactionDate = i.IssueDate,
                    DocumentNo = i.InvoiceNumber,
                    DocumentType = "Invoice",
                    IndustryCode = "PP_HANGHOA",
                    GrossRevenue = i.TotalAmount,
                    TaxableRevenue = i.AmountBeforeTax > 0 ? i.AmountBeforeTax : i.TotalAmount,
                    VatRate = 1.0m,
                    VatAmount = i.TaxAmount,
                    PitRate = 0.5m,
                    PitAmount = Math.Round((i.AmountBeforeTax > 0 ? i.AmountBeforeTax : i.TotalAmount) * 0.005m, 0),
                    IsFromInvoice = true
                }).ToList();
            }

            var exps = await _db.HouseholdExpenseItems
                .Where(e => e.HouseholdProfileId == (profile != null ? profile.Id : 0) && e.ExpenseDate >= fromDate && e.ExpenseDate <= toDate)
                .ToListAsync();

            var indConfigs = await _db.IndustryRateConfigs.Where(i => i.IsActive).ToListAsync();
            var vatRates = indConfigs.ToDictionary(i => i.IndustryCode, i => i.VatRate);
            var pitRates = indConfigs.ToDictionary(i => i.IndustryCode, i => i.PitRate);

            var model = _declarationEngine.BuildDeclaration(profile ?? new HouseholdBusinessProfile(), revs, exps, formCode, periodType, periodNumber, year, vatRates, pitRates);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("ToKhai_01_CNKD");
            ws.ShowGridLines = true;

            ws.Cell("A1").Value = $"ĐƠN VỊ: {currentAccount.CompanyName.ToUpperInvariant()}";
            ws.Range("A1:F1").Merge().Style.Font.SetBold(true).Font.SetFontSize(11);
            ws.Cell("A2").Value = $"MÃ SỐ THUẾ: {currentAccount.TaxCode} - ĐỊA CHỈ: {currentAccount.Address}";
            ws.Range("A2:F2").Merge().Style.Font.SetItalic(true).Font.SetFontSize(10);

            ws.Cell("A4").Value = "TỜ KHAI THUẾ ĐỐI VỚI HỘ KINH DOANH, CÁ NHÂN KINH DOANH (MẪU 01/CNKD)";
            ws.Range("A4:F4").Merge().Style.Font.SetBold(true).Font.SetFontSize(13).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell("A5").Value = "(Ban hành kèm theo Thông tư số 40/2021/TT-BTC & Thông tư số 152/2025/TT-BTC của Bộ Tài chính)";
            ws.Range("A5:F5").Merge().Style.Font.SetItalic(true).Font.SetFontSize(9.5).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            string kyLabel = string.Equals(periodType, "Year", StringComparison.OrdinalIgnoreCase) ? $"Năm {year}" : $"Quý {periodNumber} năm {year}";
            ws.Cell("A6").Value = $"Kỳ kê khai: {kyLabel}";
            ws.Range("A6:F6").Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            // Bảng tổng hợp nghĩa vụ thuế
            int rIdx = 8;
            string[] headers = { "STT", "Chỉ tiêu", "Doanh thu tính thuế (đ)", "Thuế GTGT (đ)", "Thuế TNCN (đ)", "Tổng tiền thuế (đ)" };
            for (int c = 0; c < headers.Length; c++)
            {
                ws.Cell(rIdx, c + 1).Value = headers[c];
                ws.Cell(rIdx, c + 1).Style.Font.SetBold(true).Fill.SetBackgroundColor(XLColor.FromHtml("#F1F5F9"));
                ws.Cell(rIdx, c + 1).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                ws.Cell(rIdx, c + 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            }

            rIdx++;
            int stt = 1;
            foreach (var b in model.IndustryBreakdowns)
            {
                ws.Cell(rIdx, 1).SetValue(stt++).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                ws.Cell(rIdx, 2).SetValue($"Ngành nghề: {b.IndustryCode}");
                ws.Cell(rIdx, 3).SetValue(b.TaxableRevenue).Style.NumberFormat.Format = "#,##0";
                ws.Cell(rIdx, 4).SetValue(b.VatAmount).Style.NumberFormat.Format = "#,##0";
                ws.Cell(rIdx, 5).SetValue(b.PitAmount).Style.NumberFormat.Format = "#,##0";
                ws.Cell(rIdx, 6).SetValue(b.VatAmount + b.PitAmount).Style.NumberFormat.Format = "#,##0";

                for (int c = 1; c <= 6; c++) ws.Cell(rIdx, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                rIdx++;
            }

            // Dòng tổng
            ws.Cell(rIdx, 1).Value = "TỔNG CỘNG";
            ws.Range(rIdx, 1, rIdx, 2).Merge().Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            ws.Cell(rIdx, 3).SetValue(model.TotalTaxableRevenue).Style.Font.SetBold(true).NumberFormat.Format = "#,##0";
            ws.Cell(rIdx, 4).SetValue(model.TotalVatPayable).Style.Font.SetBold(true).NumberFormat.Format = "#,##0";
            ws.Cell(rIdx, 5).SetValue(model.TotalPitPayable).Style.Font.SetBold(true).NumberFormat.Format = "#,##0";
            ws.Cell(rIdx, 6).SetValue(model.TotalVatPayable + model.TotalPitPayable).Style.Font.SetBold(true).NumberFormat.Format = "#,##0";
            for (int c = 1; c <= 6; c++)
            {
                ws.Cell(rIdx, c).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                ws.Cell(rIdx, c).Style.Fill.SetBackgroundColor(XLColor.FromHtml("#F8FAFC"));
            }

            ws.Columns(2, 6).AdjustToContents(8, rIdx);
            ws.Column(1).Width = 6.5;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            string fileName = $"ToKhai_01_CNKD_{currentAccount.TaxCode}_Q{periodNumber}_{year}.xlsx";
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet]
        public async Task<IActionResult> ExportDeclarationXml(string formCode = "01/CNKD", string periodType = "Quarter", int periodNumber = 1, int year = 2026)
        {
            var currentAccount = await _taxAccountContext.GetCurrentTaxAccountAsync();
            if (currentAccount == null) return RedirectToAction("Index");

            var profile = await _db.HouseholdBusinessProfiles
                .Include(p => p.Industries)
                .FirstOrDefaultAsync(p => p.TaxAccountId == currentAccount.Id);

            DateTime fromDate;
            DateTime toDate;
            if (string.Equals(periodType, "Year", StringComparison.OrdinalIgnoreCase))
            {
                fromDate = new DateTime(year, 1, 1);
                toDate = new DateTime(year, 12, 31, 23, 59, 59);
            }
            else if (string.Equals(periodType, "Quarter", StringComparison.OrdinalIgnoreCase))
            {
                fromDate = new DateTime(year, (periodNumber - 1) * 3 + 1, 1);
                toDate = fromDate.AddMonths(3).AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);
            }
            else
            {
                fromDate = new DateTime(year, periodNumber, 1);
                toDate = fromDate.AddMonths(1).AddDays(-1).AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            var revs = await _db.HouseholdRevenueEntries
                .Where(r => r.HouseholdProfileId == (profile != null ? profile.Id : 0) && r.TransactionDate >= fromDate && r.TransactionDate <= toDate)
                .ToListAsync();

            if (!revs.Any())
            {
                var salesInvoices = await _db.Invoices
                    .Where(i => i.TaxAccountId == currentAccount.Id && i.InvoiceType == "BanRa" && i.IssueDate >= fromDate && i.IssueDate <= toDate)
                    .ToListAsync();

                revs = salesInvoices.Select(i => new HouseholdRevenueEntry
                {
                    TransactionDate = i.IssueDate,
                    DocumentNo = i.InvoiceNumber,
                    DocumentType = "Invoice",
                    IndustryCode = "PP_HANGHOA",
                    GrossRevenue = i.TotalAmount,
                    TaxableRevenue = i.AmountBeforeTax > 0 ? i.AmountBeforeTax : i.TotalAmount,
                    VatRate = 1.0m,
                    VatAmount = i.TaxAmount,
                    PitRate = 0.5m,
                    PitAmount = Math.Round((i.AmountBeforeTax > 0 ? i.AmountBeforeTax : i.TotalAmount) * 0.005m, 0),
                    IsFromInvoice = true
                }).ToList();
            }

            var exps = await _db.HouseholdExpenseItems
                .Where(e => e.HouseholdProfileId == (profile != null ? profile.Id : 0) && e.ExpenseDate >= fromDate && e.ExpenseDate <= toDate)
                .ToListAsync();

            var indConfigs = await _db.IndustryRateConfigs.Where(i => i.IsActive).ToListAsync();
            var vatRates = indConfigs.ToDictionary(i => i.IndustryCode, i => i.VatRate);
            var pitRates = indConfigs.ToDictionary(i => i.IndustryCode, i => i.PitRate);

            var model = _declarationEngine.BuildDeclaration(profile ?? new HouseholdBusinessProfile(), revs, exps, formCode, periodType, periodNumber, year, vatRates, pitRates);
            string xml = _submissionEngine.GenerateDeclarationXml(model);

            byte[] bytes = Encoding.UTF8.GetBytes(xml);
            string fileName = $"ToKhai_01_CNKD_{currentAccount.TaxCode}_Q{periodNumber}_{year}.xml";
            return File(bytes, "application/xml", fileName);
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

                if (string.IsNullOrWhiteSpace(req.EInvoicePassword))
                {
                    return Json(new { success = false, message = "Yêu cầu quan trọng: Vui lòng kết nối và đăng nhập thành công tài khoản Hóa đơn điện tử Cổng Thuế (hoadondientu.gdt.gov.vn) trước khi lưu Hộ kinh doanh để đảm bảo đồng bộ hóa đơn." });
                }

                string userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
                var account = await _householdService.CreateHouseholdBusinessAsync(req, userId);

                // Tự động chuyển ngay sang làm việc với Hộ kinh doanh vừa thêm để người dùng sử dụng ngay
                await _taxAccountContext.SetCurrentTaxAccountAsync(account.Id);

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

    public class UpdateHouseholdProfileRequest
    {
        public string SelectedGroup { get; set; } = "Nhom2";
        public string SelectedMethod { get; set; } = "PP1_TyLe";
        public decimal EstimatedAnnualRevenue { get; set; }
        public decimal PreviousYearRevenue { get; set; }
        public bool HasOtherTaxes { get; set; }
        public List<string> IndustryCodes { get; set; } = new();
    }
}

