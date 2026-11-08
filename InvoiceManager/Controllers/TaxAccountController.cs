using InvoiceManager.Data;
using InvoiceManager.Models.Entities;
using InvoiceManager.Models.ViewModels;
using InvoiceManager.Services;
using InvoiceManager.Services.Security;
using InvoiceManager.Services.Providers;
using InvoiceManager.Services.Providers.Models;
using InvoiceManager.Services.Providers.Gdt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace InvoiceManager.Controllers
{
    [Authorize]
    public class TaxAccountController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ITaxAccountContext _taxAccountContext;
        private readonly IAuditLogService _auditLog;
        private readonly ITaxCodeLookupService _taxCodeLookupService;
        private readonly ICredentialProtector? _credentialProtector;
        private readonly IInvoiceSourceProviderFactory? _providerFactory;
        private readonly IOriginalInvoiceConfigService? _origConfigService;

        public TaxAccountController(
            ApplicationDbContext db,
            ITaxAccountContext taxAccountContext,
            IAuditLogService auditLog,
            ITaxCodeLookupService taxCodeLookupService,
            ICredentialProtector? credentialProtector = null,
            IInvoiceSourceProviderFactory? providerFactory = null,
            IOriginalInvoiceConfigService? origConfigService = null)
        {
            _db = db;
            _taxAccountContext = taxAccountContext;
            _auditLog = auditLog;
            _taxCodeLookupService = taxCodeLookupService;
            _credentialProtector = credentialProtector;
            _providerFactory = providerFactory;
            _origConfigService = origConfigService;
        }

        public async Task<IActionResult> Index()
        {
            var accounts = await _taxAccountContext.GetAccessibleTaxAccountsAsync();
            var currentId = await _taxAccountContext.GetCurrentTaxAccountIdAsync();
            ViewBag.CurrentTaxAccountId = currentId;

            var accountIds = accounts.Select(a => a.Id).ToList();

            var invoiceCounts = await _db.Invoices
                .AsNoTracking()
                .Where(i => accountIds.Contains(i.TaxAccountId))
                .GroupBy(i => new { i.TaxAccountId, i.InvoiceType })
                .Select(g => new
                {
                    g.Key.TaxAccountId,
                    g.Key.InvoiceType,
                    Count = g.Count()
                })
                .ToListAsync();

            var remoteConns = await _db.RemoteConnections
                .AsNoTracking()
                .Where(r => accountIds.Contains(r.TaxAccountId))
                .ToListAsync();

            var viewModels = accounts.Select(a => new TaxAccountListItemViewModel
            {
                Id = a.Id,
                TaxCode = a.TaxCode,
                BusinessType = string.IsNullOrWhiteSpace(a.BusinessType) ? "DoanhNghiep" : a.BusinessType,
                ShortName = a.ShortName,
                AccountantName = a.AccountantName,
                CompanyName = a.CompanyName,
                Address = a.Address,
                Email = a.Email,
                PhoneNumber = a.PhoneNumber,
                Representative = a.Representative,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt,
                AccountingSoftware = "SMART PRO",
                PurchaseInvoiceCount = invoiceCounts.FirstOrDefault(x => x.TaxAccountId == a.Id && x.InvoiceType == "MuaVao")?.Count ?? 0,
                SoldInvoiceCount = invoiceCounts.FirstOrDefault(x => x.TaxAccountId == a.Id && x.InvoiceType == "BanRa")?.Count ?? 0,
                IsCurrent = a.Id == currentId,
                HasEInvoiceConnected = remoteConns.Any(r => r.TaxAccountId == a.Id && r.ProviderName == "Gdt" && !string.IsNullOrEmpty(r.Username)),
                HasETaxConnected = remoteConns.Any(r => r.TaxAccountId == a.Id && r.ProviderName == "Etax" && !string.IsNullOrEmpty(r.Username))
            }).ToList();

            return View(viewModels);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Switch(int id, string? returnUrl = null)
        {
            if (await _taxAccountContext.HasAccessToTaxAccountAsync(id))
            {
                await _taxAccountContext.SetCurrentTaxAccountAsync(id);
                var account = await _db.TaxAccounts.FindAsync(id);
                var displayName = !string.IsNullOrWhiteSpace(account?.ShortName) ? $"{account.CompanyName} ({account.ShortName})" : account?.CompanyName;
                await _auditLog.LogActionAsync("Chuyển đổi Công ty / HKD", $"MST: {account?.TaxCode} ({displayName})", null, id);
                TempData["SuccessMessage"] = $"Đã chuyển sang làm việc với: {account?.CompanyName} (MST: {account?.TaxCode})";
            }
            else
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập công ty / hộ kinh doanh này.";
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Invoice");
        }

        private bool IsRestrictedAdmin() => false;

        [HttpGet]
        public IActionResult Create(string? taxCode = null, string? companyName = null, string? address = null, string? shortName = null)
        {
            if (IsRestrictedAdmin())
            {
                TempData["ErrorMessage"] = "Tài khoản Admin chỉ được xem công ty / hộ kinh doanh của mình, không có quyền thêm mới.";
                return RedirectToAction(nameof(Index));
            }

            return View(new CreateTaxAccountViewModel
            {
                BusinessType = "DoanhNghiep",
                TaxCode = taxCode ?? "",
                ShortName = shortName ?? companyName ?? "",
                CompanyName = companyName ?? "",
                Address = address ?? ""
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTaxAccountViewModel model)
        {
            if (IsRestrictedAdmin())
            {
                TempData["ErrorMessage"] = "Tài khoản Admin chỉ được xem công ty / hộ kinh doanh của mình, không có quyền thêm mới.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(model.ShortName) && !string.IsNullOrWhiteSpace(model.CompanyName))
            {
                model.ShortName = model.CompanyName.Trim();
                ModelState.Remove(nameof(model.ShortName));
            }
            if (string.IsNullOrWhiteSpace(model.CompanyName) && !string.IsNullOrWhiteSpace(model.ShortName))
            {
                model.CompanyName = model.ShortName.Trim();
                ModelState.Remove(nameof(model.CompanyName));
            }

            if (!ModelState.IsValid) return View(model);

            var account = await UpsertCompanyAndConnectionsAsync(model);

            TempData["SuccessMessage"] = $"Đã lưu và ghi nhớ công ty / hộ kinh doanh '{account.CompanyName}' (MST: {account.TaxCode}) thành công! Lần sau bạn chỉ cần chọn từ danh sách.";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAjax([FromBody] CreateTaxAccountViewModel model)
        {
            if (IsRestrictedAdmin())
            {
                return Json(new { success = false, message = "Tài khoản Admin chỉ được xem công ty / hộ kinh doanh của mình, không có quyền thêm mới." });
            }

            if (model == null || string.IsNullOrWhiteSpace(model.TaxCode))
            {
                return Json(new { success = false, message = "Vui lòng nhập Mã số thuế (*)." });
            }

            var cleanTaxCode = model.TaxCode.Trim();
            if (cleanTaxCode.Length < 10)
            {
                return Json(new { success = false, message = "Mã số thuế phải từ 10 đến 14 ký tự." });
            }

            if (string.IsNullOrWhiteSpace(model.ShortName) && string.IsNullOrWhiteSpace(model.CompanyName))
            {
                return Json(new { success = false, message = "Vui lòng nhập Tên gợi nhớ (*) hoặc Tên công ty / hộ kinh doanh." });
            }

            if (string.IsNullOrWhiteSpace(model.ShortName))
            {
                model.ShortName = model.CompanyName!.Trim();
            }
            if (string.IsNullOrWhiteSpace(model.CompanyName))
            {
                model.CompanyName = model.ShortName!.Trim();
            }

            if (string.IsNullOrWhiteSpace(model.EInvoicePassword))
            {
                return Json(new { success = false, message = "Yêu cầu quan trọng: Vui lòng kết nối và đăng nhập thành công tài khoản Hóa đơn điện tử Cổng Thuế (hoadondientu.gdt.gov.vn) trước khi lưu công ty để đảm bảo đồng bộ hóa đơn." });
            }

            try
            {
                var account = await UpsertCompanyAndConnectionsAsync(model);

                return Json(new
                {
                    success = true,
                    id = account.Id,
                    taxCode = account.TaxCode,
                    businessType = account.BusinessType,
                    shortName = account.ShortName,
                    companyName = account.CompanyName,
                    accountantName = account.AccountantName,
                    representative = account.Representative,
                    address = account.Address,
                    message = $"Đã lưu và ghi nhớ '{account.CompanyName}' (MST: {account.TaxCode}) thành công! Lần sau bạn chỉ cần chọn công ty trong danh sách."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi khi lưu công ty: {ex.Message}" });
            }
        }

        private async Task<TaxAccount> UpsertCompanyAndConnectionsAsync(CreateTaxAccountViewModel model)
        {
            var cleanTaxCode = model.TaxCode.Trim();
            var businessType = string.Equals(model.BusinessType, "HoKinhDoanh", StringComparison.OrdinalIgnoreCase)
                ? "HoKinhDoanh"
                : "DoanhNghiep";
            var companyName = !string.IsNullOrWhiteSpace(model.CompanyName)
                ? model.CompanyName.Trim()
                : model.ShortName.Trim();
            var shortName = !string.IsNullOrWhiteSpace(model.ShortName)
                ? model.ShortName.Trim()
                : companyName;
            var address = model.Address?.Trim() ?? "";
            var accountantName = model.AccountantName?.Trim();
            var representative = model.Representative?.Trim();

            var currentUserId = User?.FindFirstValue(ClaimTypes.NameIdentifier);

            TaxAccount? account = null;

            if (!string.IsNullOrEmpty(currentUserId))
            {
                var userAcc = await _db.UserTaxAccounts
                    .Include(u => u.TaxAccount)
                    .FirstOrDefaultAsync(u => u.UserId == currentUserId && u.TaxAccount != null && u.TaxAccount.TaxCode == cleanTaxCode);
                account = userAcc?.TaxAccount;
            }

            if (account == null)
            {
                account = await _db.TaxAccounts.FirstOrDefaultAsync(t => t.TaxCode == cleanTaxCode);
            }

            bool isNew = false;
            if (account != null)
            {
                account.IsActive = true;
                account.BusinessType = businessType;
                account.ShortName = shortName;
                account.CompanyName = companyName;
                if (!string.IsNullOrEmpty(address)) account.Address = address;
                if (!string.IsNullOrEmpty(accountantName)) account.AccountantName = accountantName;
                if (!string.IsNullOrEmpty(representative)) account.Representative = representative;
                if (!string.IsNullOrEmpty(model.Email)) account.Email = model.Email.Trim();
                if (!string.IsNullOrEmpty(model.PhoneNumber)) account.PhoneNumber = model.PhoneNumber.Trim();
                await _db.SaveChangesAsync();
            }
            else
            {
                isNew = true;
                account = new TaxAccount
                {
                    TaxCode = cleanTaxCode,
                    BusinessType = businessType,
                    ShortName = shortName,
                    AccountantName = accountantName,
                    CompanyName = companyName,
                    Representative = representative,
                    Address = address,
                    Email = model.Email?.Trim(),
                    PhoneNumber = model.PhoneNumber?.Trim(),
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                _db.TaxAccounts.Add(account);
                await _db.SaveChangesAsync();
            }

            // Liên kết công ty vào tài khoản Kế toán hiện tại để ghi nhớ vĩnh viễn cho các lần sau
            if (!string.IsNullOrEmpty(currentUserId))
            {
                await EnsureUserCompanyMappingAsync(currentUserId, account.Id, setAsDefault: true);
            }

            // Lưu kết nối Tài khoản Hóa đơn điện tử (Provider = "Gdt") nếu có nhập
            if (!string.IsNullOrWhiteSpace(model.EInvoiceUsername) || !string.IsNullOrWhiteSpace(model.EInvoicePassword))
            {
                var einvUser = !string.IsNullOrWhiteSpace(model.EInvoiceUsername) ? model.EInvoiceUsername.Trim() : cleanTaxCode;
                await UpsertRemoteConnectionAsync(account.Id, "Gdt", einvUser, model.EInvoicePassword);
            }

            // Lưu kết nối Tài khoản Thuế điện tử (Provider = "Etax") nếu có nhập
            if (!string.IsNullOrWhiteSpace(model.ETaxUsername) || !string.IsNullOrWhiteSpace(model.ETaxPassword))
            {
                var etaxUser = !string.IsNullOrWhiteSpace(model.ETaxUsername) ? model.ETaxUsername.Trim() : $"{cleanTaxCode}-QL";
                await UpsertRemoteConnectionAsync(account.Id, "Etax", etaxUser, model.ETaxPassword);
            }

            await _taxAccountContext.SetCurrentTaxAccountAsync(account.Id);

            if (User?.Identity?.IsAuthenticated == true)
            {
                await _auditLog.LogActionAsync(
                    isNew ? "Thêm mới Công ty / Hộ kinh doanh" : "Cập nhật Công ty / Hộ kinh doanh",
                    $"MST: {account.TaxCode} ({account.ShortName})",
                    account.CompanyName,
                    account.Id);
            }

            return account;
        }

        private async Task EnsureUserCompanyMappingAsync(string userId, int taxAccountId, bool setAsDefault)
        {
            var userMappings = await _db.UserTaxAccounts
                .Where(u => u.UserId == userId)
                .ToListAsync();

            var targetMapping = userMappings.FirstOrDefault(u => u.TaxAccountId == taxAccountId);
            if (targetMapping == null)
            {
                targetMapping = new UserTaxAccount
                {
                    UserId = userId,
                    TaxAccountId = taxAccountId,
                    IsDefault = setAsDefault,
                    CanManage = true,
                    AssignedAt = DateTime.Now
                };
                _db.UserTaxAccounts.Add(targetMapping);
                userMappings.Add(targetMapping);
            }

            if (setAsDefault)
            {
                foreach (var m in userMappings)
                {
                    m.IsDefault = (m.TaxAccountId == taxAccountId);
                }
            }

            await _db.SaveChangesAsync();
        }

        private async Task UpsertRemoteConnectionAsync(int taxAccountId, string providerName, string username, string? plainPassword)
        {
            var conn = await _db.RemoteConnections
                .FirstOrDefaultAsync(r => r.TaxAccountId == taxAccountId && r.ProviderName == providerName);

            var encrypted = (!string.IsNullOrWhiteSpace(plainPassword) && _credentialProtector != null)
                ? _credentialProtector.Protect(plainPassword)
                : plainPassword;

            if (conn == null)
            {
                conn = new RemoteConnection
                {
                    TaxAccountId = taxAccountId,
                    ProviderName = providerName,
                    Username = username,
                    RememberPassword = true,
                    EncryptedPassword = encrypted,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.RemoteConnections.Add(conn);
            }
            else
            {
                conn.Username = username;
                conn.RememberPassword = true;
                if (!string.IsNullOrWhiteSpace(plainPassword))
                {
                    conn.EncryptedPassword = encrypted;
                }
                conn.UpdatedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            if (IsRestrictedAdmin() || !await _taxAccountContext.HasAccessToTaxAccountAsync(id))
            {
                TempData["ErrorMessage"] = "Bạn không có quyền xóa doanh nghiệp này.";
                return RedirectToAction(nameof(Index));
            }

            var account = await _db.TaxAccounts.FindAsync(id);
            if (account == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy tài khoản thuế cần xóa.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // 1. Dọn dẹp các tệp hóa đơn và hóa đơn phụ thuộc
                var invoiceFiles = await _db.InvoiceFiles.Where(f => f.TaxAccountId == id).ToListAsync();
                _db.InvoiceFiles.RemoveRange(invoiceFiles);

                var invoices = await _db.Invoices
                    .Include(i => i.Details)
                    .Where(i => i.TaxAccountId == id)
                    .ToListAsync();
                _db.Invoices.RemoveRange(invoices);

                // Dọn dẹp hồ sơ và sổ sách Hộ kinh doanh liên quan (nếu có)
                var hkdProfiles = await _db.HouseholdBusinessProfiles.Where(p => p.TaxAccountId == id).ToListAsync();
                foreach (var hp in hkdProfiles)
                {
                    var revs = await _db.HouseholdRevenueEntries.Where(r => r.HouseholdProfileId == hp.Id).ToListAsync();
                    _db.HouseholdRevenueEntries.RemoveRange(revs);
                    var exps = await _db.HouseholdExpenseItems.Where(e => e.HouseholdProfileId == hp.Id).ToListAsync();
                    _db.HouseholdExpenseItems.RemoveRange(exps);
                    var invs = await _db.HouseholdInventoryItems.Where(i => i.HouseholdProfileId == hp.Id).ToListAsync();
                    _db.HouseholdInventoryItems.RemoveRange(invs);
                    var txs = await _db.HouseholdInventoryTransactions.Where(t => t.HouseholdProfileId == hp.Id).ToListAsync();
                    _db.HouseholdInventoryTransactions.RemoveRange(txs);
                }
                _db.HouseholdBusinessProfiles.RemoveRange(hkdProfiles);

                var userMappings = await _db.UserTaxAccounts
                    .Where(u => u.TaxAccountId == id)
                    .ToListAsync();
                _db.UserTaxAccounts.RemoveRange(userMappings);

                var remoteConns = await _db.RemoteConnections
                    .Where(r => r.TaxAccountId == id)
                    .ToListAsync();
                _db.RemoteConnections.RemoveRange(remoteConns);

                var syncLogs = await _db.SyncLogs
                    .Where(s => s.TaxAccountId == id)
                    .ToListAsync();
                _db.SyncLogs.RemoveRange(syncLogs);

                var featureRequests = await _db.FeatureRequests
                    .Where(f => f.TaxAccountId == id)
                    .ToListAsync();
                _db.FeatureRequests.RemoveRange(featureRequests);

                // Giữ vết kiểm toán: set TaxAccountId = null
                var auditLogs = await _db.AuditLogs
                    .Where(a => a.TaxAccountId == id)
                    .ToListAsync();
                foreach (var log in auditLogs)
                {
                    log.TaxAccountId = null;
                }

                // 2. Xóa tài khoản thuế
                _db.TaxAccounts.Remove(account);
                await _db.SaveChangesAsync();

                // 3. Nếu đang kích hoạt tài khoản này, tự động chuyển sang tài khoản khác hoặc xóa session
                var currentId = await _taxAccountContext.GetCurrentTaxAccountIdAsync();
                if (currentId == id)
                {
                    var accessible = await _taxAccountContext.GetAccessibleTaxAccountsAsync();
                    var nextAccount = accessible.FirstOrDefault(a => a.Id != id);
                    if (nextAccount != null)
                    {
                        await _taxAccountContext.SetCurrentTaxAccountAsync(nextAccount.Id);
                    }
                    else
                    {
                        await _taxAccountContext.SetCurrentTaxAccountAsync(0);
                    }
                }

                await _auditLog.LogActionAsync(
                    "Xóa Tài khoản thuế",
                    $"MST: {account.TaxCode}",
                    $"Đã xóa tài khoản {account.CompanyName} cùng {invoices.Count} hóa đơn liên quan.",
                    null);

                var msg = $"Đã xóa thành công công ty / hộ kinh doanh: {account.CompanyName} (MST: {account.TaxCode})!";
                TempData["SuccessMessage"] = msg;

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.ContentType?.Contains("application/json") == true)
                {
                    return Json(new { success = true, message = msg });
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                var errMsg = "Lỗi khi xóa tài khoản thuế: " + ex.Message;
                TempData["ErrorMessage"] = errMsg;
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest" || Request.ContentType?.Contains("application/json") == true)
                {
                    return Json(new { success = false, message = errMsg });
                }
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitFeedback(string requestType, string title, string description, string? contactName, string? contactPhone)
        {
            var taxAccountId = await _taxAccountContext.GetCurrentTaxAccountIdAsync();
            if (!taxAccountId.HasValue) return Json(new { success = false, message = "Chưa chọn tài khoản thuế." });

            var feedback = new FeatureRequest
            {
                TaxAccountId = taxAccountId.Value,
                RequestType = string.IsNullOrWhiteSpace(requestType) ? "Báo lỗi" : requestType,
                Title = string.IsNullOrWhiteSpace(title) ? "Yêu cầu hỗ trợ" : title,
                Description = description ?? "",
                ContactName = contactName,
                ContactPhone = contactPhone,
                Status = "Chờ tiếp nhận",
                CreatedAt = DateTime.Now
            };

            _db.FeatureRequests.Add(feedback);
            await _db.SaveChangesAsync();

            await _auditLog.LogActionAsync("Gửi yêu cầu/báo lỗi", feedback.Title, feedback.Description, taxAccountId.Value);

            return Json(new { success = true, message = "Yêu cầu của bạn đã được gửi tới đội ngũ kỹ thuật. Chúng tôi sẽ xử lý sớm nhất!" });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LookupApi(string taxCode)
        {
            var result = await _taxCodeLookupService.LookupAsync(taxCode);
            return Json(result);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetGovCaptcha(string provider = "Gdt")
        {
            try
            {
                var prov = _providerFactory?.GetProvider(provider);
                if (prov == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy bộ kết nối Cổng Thuế." });
                }

                var captcha = await prov.GetCaptchaAsync();
                if (captcha == null)
                {
                    return Json(new { success = false, message = "Không thể lấy mã Captcha từ Cổng thuế. Vui lòng thử lại sau." });
                }

                return Json(new
                {
                    success = true,
                    key = captcha.Key,
                    imageBase64 = captcha.ImageBase64,
                    isSvg = captcha.IsSvg,
                    svgContent = captcha.SvgContent,
                    autoCode = captcha.AutoSolvedCode
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi khi tải Captcha: {ex.Message}" });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyGovLogin([FromBody] VerifyGovLoginRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.TaxCode))
            {
                return Json(new { success = false, message = "Vui lòng nhập Mã số thuế trước khi kết nối tài khoản Cổng Thuế." });
            }

            if (string.IsNullOrWhiteSpace(req.Password))
            {
                return Json(new { success = false, message = "Vui lòng nhập Mật khẩu tài khoản Cổng Thuế (hoadondientu.gdt.gov.vn)." });
            }

            try
            {
                var cleanTaxCode = req.TaxCode.Trim();
                var username = !string.IsNullOrWhiteSpace(req.Username) ? req.Username.Trim() : cleanTaxCode;
                var providerName = string.IsNullOrWhiteSpace(req.Provider) ? "Gdt" : req.Provider;

                var prov = _providerFactory?.GetProvider(providerName);
                if (prov == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy bộ kết nối Cổng Thuế tương ứng." });
                }

                var cred = new ProviderCredentials
                {
                    TaxCode = cleanTaxCode,
                    Username = username,
                    Password = req.Password,
                    CaptchaCode = req.CaptchaCode?.Trim(),
                    CaptchaKey = req.CaptchaKey?.Trim()
                };

                var loginResult = await prov.LoginAsync(cred, HttpContext.RequestAborted);

                if (loginResult.Success && !string.IsNullOrEmpty(loginResult.Token))
                {
                    GdtPortalProvider.CacheToken(username, loginResult.Token);

                    return Json(new
                    {
                        success = true,
                        message = "Đăng nhập và kết nối Cổng Tổng cục Thuế thành công!",
                        token = loginResult.Token,
                        username = username
                    });
                }
                else
                {
                    var errMsg = loginResult.ErrorMessage ?? "Đăng nhập Cổng Thuế thất bại. Vui lòng kiểm tra lại mật khẩu hoặc mã Captcha.";
                    return Json(new
                    {
                        success = false,
                        message = errMsg,
                        requireCaptcha = true
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Lỗi khi kết nối Cổng Thuế: " + ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Lookup(string? taxCode)
        {
            TaxCodeLookupResult? result = null;
            if (!string.IsNullOrWhiteSpace(taxCode))
            {
                result = await _taxCodeLookupService.LookupAsync(taxCode);
            }
            ViewBag.InitialTaxCode = taxCode ?? "";
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickAddFromTaxCode(string taxCode, string? returnUrl = null)
        {
            if (IsRestrictedAdmin())
            {
                TempData["ErrorMessage"] = "Tài khoản Admin chỉ được xem công ty / hộ kinh doanh của mình, không có quyền thêm mới.";
                return RedirectToAction(nameof(Index));
            }

            var lookup = await _taxCodeLookupService.LookupAsync(taxCode);
            if (!lookup.Success)
            {
                TempData["ErrorMessage"] = lookup.Message ?? "Không thể lấy thông tin từ mã số thuế này.";
                return RedirectToAction(nameof(Lookup), new { taxCode });
            }

            var account = await UpsertCompanyAndConnectionsAsync(new CreateTaxAccountViewModel
            {
                BusinessType = "DoanhNghiep",
                TaxCode = lookup.TaxCode!.Trim(),
                ShortName = lookup.ShortName?.Trim() ?? lookup.CompanyName?.Trim() ?? "Công ty mới",
                CompanyName = lookup.CompanyName?.Trim() ?? "Công ty mới",
                Address = lookup.Address?.Trim() ?? ""
            });

            TempData["SuccessMessage"] = $"Đã thêm và ghi nhớ thành công doanh nghiệp {account.CompanyName} (MST: {account.TaxCode})! Lần sau bạn chỉ cần chọn công ty trong danh sách.";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFromTaxCode(string taxCode, string? returnUrl = null)
        {
            if (IsRestrictedAdmin())
            {
                TempData["ErrorMessage"] = "Tài khoản Admin không có quyền thêm hoặc cập nhật công ty khác.";
                return RedirectToAction(nameof(Index));
            }

            var lookup = await _taxCodeLookupService.LookupAsync(taxCode);
            if (!lookup.Success)
            {
                TempData["ErrorMessage"] = lookup.Message ?? "Không thể cào thông tin từ mã số thuế này.";
                return RedirectToAction(nameof(Lookup), new { taxCode });
            }

            var account = await UpsertCompanyAndConnectionsAsync(new CreateTaxAccountViewModel
            {
                BusinessType = "DoanhNghiep",
                TaxCode = lookup.TaxCode!.Trim(),
                ShortName = lookup.ShortName?.Trim() ?? lookup.CompanyName?.Trim() ?? "",
                CompanyName = lookup.CompanyName?.Trim() ?? "",
                Address = lookup.Address?.Trim() ?? ""
            });

            TempData["SuccessMessage"] = $"Đã cập nhật lại thông tin doanh nghiệp '{account.CompanyName}' (MST: {account.TaxCode}) thành công từ Cổng Thuế!";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickCrawlAndSelect([FromBody] QuickCrawlRequest model)
        {
            if (IsRestrictedAdmin())
            {
                return Json(new { success = false, message = "Tài khoản Admin chỉ được xem công ty / hộ kinh doanh của mình, không có quyền thêm mới." });
            }

            if (string.IsNullOrWhiteSpace(model?.TaxCode))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã số thuế cần cào thông tin." });
            }

            var lookup = await _taxCodeLookupService.LookupAsync(model.TaxCode);
            if (!lookup.Success)
            {
                return Json(new { success = false, message = lookup.Message ?? "Không thể cào thông tin từ mã số thuế này." });
            }

            var account = await UpsertCompanyAndConnectionsAsync(new CreateTaxAccountViewModel
            {
                BusinessType = "DoanhNghiep",
                TaxCode = lookup.TaxCode!.Trim(),
                ShortName = lookup.ShortName?.Trim() ?? lookup.CompanyName?.Trim() ?? "Doanh nghiệp mới",
                CompanyName = lookup.CompanyName?.Trim() ?? "Doanh nghiệp mới",
                Address = lookup.Address?.Trim() ?? ""
            });

            return Json(new
            {
                success = true,
                isNew = true,
                taxAccountId = account.Id,
                taxCode = account.TaxCode,
                companyName = account.CompanyName,
                address = account.Address,
                status = lookup.Status ?? "Đang hoạt động",
                message = $"Đã cào thông tin và ghi nhớ doanh nghiệp '{account.CompanyName}' (MST: {account.TaxCode}) thành công!"
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanyInfo(int? id = null)
        {
            var targetId = id ?? await _taxAccountContext.GetCurrentTaxAccountIdAsync();
            if (!targetId.HasValue)
            {
                return Json(new { success = false });
            }

            var account = await _db.TaxAccounts.AsNoTracking().FirstOrDefaultAsync(t => t.Id == targetId.Value);
            if (account == null)
            {
                return Json(new { success = false });
            }

            var conn = await _db.RemoteConnections
                .AsNoTracking()
                .Where(r => r.ProviderName == "Gdt" && (r.TaxAccountId == account.Id || r.Username == account.TaxCode))
                .OrderByDescending(r => r.TaxAccountId == account.Id)
                .ThenByDescending(r => !string.IsNullOrEmpty(r.EncryptedPassword))
                .FirstOrDefaultAsync();

            return Json(new
            {
                success = true,
                id = account.Id,
                taxCode = account.TaxCode,
                companyName = account.CompanyName,
                address = account.Address,
                representative = account.Representative,
                accountantName = account.Email,
                phoneNumber = account.PhoneNumber,
                gdtUsername = conn?.Username ?? account.TaxCode,
                hasSavedPassword = conn != null && !string.IsNullOrEmpty(conn.EncryptedPassword)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCompanyModal(
            int? id,
            string taxCode,
            string? aliasName,
            string? companyName,
            string? address,
            string? representative,
            string? accountantName,
            string? gdtUsername,
            string? gdtPassword)
        {
            if (string.IsNullOrWhiteSpace(taxCode))
            {
                return Json(new { success = false, message = "Vui lòng nhập Mã số thuế." });
            }

            var cleanTaxCode = taxCode.Trim();
            var finalCompanyName = !string.IsNullOrWhiteSpace(companyName)
                ? companyName.Trim()
                : (!string.IsNullOrWhiteSpace(aliasName) ? aliasName.Trim() : $"Doanh nghiệp MST {cleanTaxCode}");

            // Nếu người dùng chỉ nhập MST mà chưa có tên công ty, tự động tra cứu nhanh
            if (string.IsNullOrWhiteSpace(companyName))
            {
                try
                {
                    var lookup = await _taxCodeLookupService.LookupAsync(cleanTaxCode);
                    if (lookup.Success && !string.IsNullOrWhiteSpace(lookup.CompanyName))
                    {
                        finalCompanyName = lookup.CompanyName.Trim();
                        if (string.IsNullOrWhiteSpace(address) && !string.IsNullOrWhiteSpace(lookup.Address))
                        {
                            address = lookup.Address.Trim();
                        }
                    }
                }
                catch { }
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Ưu tiên tìm tài khoản thuế có sẵn cùng MST (chọn bản ghi có nhiều hóa đơn nhất nếu trùng)
            TaxAccount? account = null;
            if (id.HasValue && id.Value > 0)
            {
                account = await _db.TaxAccounts.FirstOrDefaultAsync(t => t.Id == id.Value);
            }
            if (account == null)
            {
                account = await _db.TaxAccounts
                    .Where(t => t.TaxCode == cleanTaxCode)
                    .OrderByDescending(t => t.Invoices.Count)
                    .FirstOrDefaultAsync();
            }

            bool isNew = (account == null);
            if (account == null)
            {
                account = new TaxAccount
                {
                    TaxCode = cleanTaxCode,
                    CompanyName = finalCompanyName,
                    Address = address?.Trim() ?? "",
                    Representative = representative?.Trim(),
                    Email = accountantName?.Trim(),
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                _db.TaxAccounts.Add(account);
                await _db.SaveChangesAsync();
            }
            else
            {
                account.TaxCode = cleanTaxCode;
                account.CompanyName = finalCompanyName;
                if (!string.IsNullOrWhiteSpace(address)) account.Address = address.Trim();
                if (!string.IsNullOrWhiteSpace(representative)) account.Representative = representative.Trim();
                if (!string.IsNullOrWhiteSpace(accountantName)) account.Email = accountantName.Trim();
                account.IsActive = true;
                await _db.SaveChangesAsync();
            }

            if (!string.IsNullOrEmpty(currentUserId))
            {
                var userMapping = await _db.UserTaxAccounts
                    .FirstOrDefaultAsync(u => u.UserId == currentUserId && u.TaxAccountId == account.Id);
                if (userMapping == null)
                {
                    _db.UserTaxAccounts.Add(new UserTaxAccount
                    {
                        UserId = currentUserId,
                        TaxAccountId = account.Id,
                        IsDefault = true,
                        CanManage = true,
                        AssignedAt = DateTime.Now
                    });
                    await _db.SaveChangesAsync();
                }
            }

            // Lưu thông tin kết nối Cổng Thuế (Ghi nhớ 1 lần để những lần sau chỉ cần chọn công ty)
            var effectiveGdtUser = !string.IsNullOrWhiteSpace(gdtUsername) ? gdtUsername.Trim() : cleanTaxCode;
            var conn = await _db.RemoteConnections
                .FirstOrDefaultAsync(r => r.TaxAccountId == account.Id && r.ProviderName == "Gdt");

            if (conn == null)
            {
                conn = new RemoteConnection
                {
                    TaxAccountId = account.Id,
                    ProviderName = "Gdt",
                    Username = effectiveGdtUser,
                    RememberPassword = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.RemoteConnections.Add(conn);
            }
            else
            {
                conn.Username = effectiveGdtUser;
                conn.RememberPassword = true;
                conn.UpdatedAt = DateTime.UtcNow;
            }

            if (!string.IsNullOrWhiteSpace(gdtPassword))
            {
                conn.EncryptedPassword = _credentialProtector != null ? _credentialProtector.Protect(gdtPassword.Trim()) : gdtPassword.Trim();
            }
            else if (string.IsNullOrEmpty(conn.EncryptedPassword))
            {
                // Nếu có bản ghi cùng MST đã lưu mật khẩu trước đó thì kế thừa luôn
                var existingSiblingConn = await _db.RemoteConnections
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.ProviderName == "Gdt" && r.Username == effectiveGdtUser && r.EncryptedPassword != null && r.EncryptedPassword != "");
                if (existingSiblingConn != null)
                {
                    conn.EncryptedPassword = existingSiblingConn.EncryptedPassword;
                }
            }

            await _db.SaveChangesAsync();

            // Tự động chuyển sang công ty vừa lưu
            await _taxAccountContext.SetCurrentTaxAccountAsync(account.Id);
            await _auditLog.LogActionAsync(
                isNew ? "Tạo mới Công ty & Lưu kết nối Thuế" : "Cập nhật Công ty & Lưu kết nối Thuế",
                $"MST: {account.TaxCode}",
                account.CompanyName,
                account.Id);

            return Json(new
            {
                success = true,
                id = account.Id,
                taxCode = account.TaxCode,
                companyName = account.CompanyName,
                message = $"Đã lưu thông tin công ty {account.CompanyName} (MST: {account.TaxCode}) và ghi nhớ kết nối thành công!"
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetOriginalInvoiceConfig(int? taxAccountId = null, System.Threading.CancellationToken ct = default)
        {
            var targetId = taxAccountId ?? await _taxAccountContext.GetCurrentTaxAccountIdAsync();
            if (!targetId.HasValue)
            {
                return Json(new { success = false, message = "Chưa chọn tài khoản thuế." });
            }

            if (_origConfigService != null)
            {
                var cfg = await _origConfigService.GetConfigAsync(targetId.Value, ct);
                return Json(new { success = true, data = cfg });
            }

            return Json(new { success = false, message = "Dịch vụ cấu hình chưa sẵn sàng." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveOriginalInvoiceConfig(
            [FromForm] OriginalInvoiceConfigModel model,
            System.Threading.CancellationToken ct = default)
        {
            var currentId = await _taxAccountContext.GetCurrentTaxAccountIdAsync();
            if (model.TaxAccountId <= 0 && currentId.HasValue)
            {
                model.TaxAccountId = currentId.Value;
            }

            if (model.TaxAccountId <= 0)
            {
                return Json(new { success = false, message = "Chưa chọn tài khoản thuế làm việc." });
            }

            if (_origConfigService != null)
            {
                var ok = await _origConfigService.SaveConfigAsync(model, ct);
                if (ok)
                {
                    return Json(new { success = true, message = "Đã lưu toàn bộ cấu hình thông tin lấy hóa đơn gốc thành công!" });
                }
            }

            return Json(new { success = false, message = "Không thể lưu cấu hình hóa đơn gốc." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestOriginalConnection(
            string? username,
            string? password,
            System.Threading.CancellationToken ct = default)
        {
            var currentId = await _taxAccountContext.GetCurrentTaxAccountIdAsync();
            if (!currentId.HasValue)
            {
                return Json(new { success = false, message = "Chưa chọn tài khoản thuế." });
            }

            if (_origConfigService != null)
            {
                var result = await _origConfigService.TestGovConnectionAsync(currentId.Value, username, password, ct);
                return Json(new
                {
                    success = result.Success,
                    message = result.Message,
                    lastConnectedAt = result.LastConnectedAt
                });
            }

            return Json(new { success = false, message = "Dịch vụ kiểm tra kết nối chưa sẵn sàng." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetOriginalInvoiceConfig(
            int? taxAccountId = null,
            System.Threading.CancellationToken ct = default)
        {
            var targetId = taxAccountId ?? await _taxAccountContext.GetCurrentTaxAccountIdAsync();
            if (!targetId.HasValue)
            {
                return Json(new { success = false, message = "Chưa chọn tài khoản thuế." });
            }

            if (_origConfigService != null)
            {
                var cleanConfig = await _origConfigService.ResetToDefaultAsync(targetId.Value, ct);
                return Json(new
                {
                    success = true,
                    message = "Đã khôi phục cấu hình lấy hóa đơn gốc về mặc định ban đầu!",
                    data = cleanConfig
                });
            }

            return Json(new { success = false, message = "Không thể khôi phục mặc định." });
        }
    }
}