using InvoiceManager.Data;
using InvoiceManager.Models.Entities;
using InvoiceManager.Models.ViewModels;
using InvoiceManager.Services.Security;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace InvoiceManager.Services.Household
{
    public class HouseholdBusinessService : IHouseholdBusinessService
    {
        private readonly ApplicationDbContext _db;
        private readonly IAuditLogService _auditLog;
        private readonly ICredentialProtector? _credentialProtector;

        public HouseholdBusinessService(
            ApplicationDbContext db, 
            IAuditLogService auditLog,
            ICredentialProtector? credentialProtector = null)
        {
            _db = db;
            _auditLog = auditLog;
            _credentialProtector = credentialProtector;
        }

        public async Task<HouseholdConfigCatalogViewModel> GetCatalogAsync()
        {
            var rules = await _db.HouseholdTaxRuleConfigs
                .Where(r => r.IsActive)
                .OrderBy(r => r.DisplayOrder)
                .ToListAsync();

            var industries = await _db.IndustryRateConfigs
                .Where(i => i.IsActive)
                .OrderBy(i => i.DisplayOrder)
                .ToListAsync();

            var ledgers = await _db.LedgerAssignmentConfigs
                .OrderBy(l => l.DisplayOrder)
                .ToListAsync();

            var nhom1 = rules.FirstOrDefault(r => r.GroupCode == "Nhom1");
            decimal exemptionThreshold = nhom1?.ThresholdTo ?? 500000000m;
            string legalBasis = nhom1?.LegalBasis ?? "CẦN XÁC MINH theo Luật thuế hiện hành";

            return new HouseholdConfigCatalogViewModel
            {
                RuleConfigs = rules,
                IndustryList = industries,
                LedgerAssignments = ledgers,
                CurrentExemptionThreshold = exemptionThreshold,
                ExemptionThresholdLegalBasis = legalBasis
            };
        }

        /// <summary>
        /// Phân tích doanh thu năm dự kiến / năm trước để TỰ GỢI Ý nhóm phù hợp
        /// </summary>
        public HouseholdGroupRecommendation RecommendGroup(decimal estimatedRevenue, decimal previousRevenue)
        {
            decimal revenue = estimatedRevenue > 0 ? estimatedRevenue : previousRevenue;

            // Ngưỡng doanh thu từ cấu hình
            decimal thresholdExemption = 500000000m; // 500 triệu (CẦN XÁC MINH)
            decimal thresholdGroup3 = 3000000000m;   // 3 tỷ
            decimal thresholdGroup4 = 50000000000m;  // 50 tỷ

            try
            {
                var rule1 = _db.HouseholdTaxRuleConfigs.FirstOrDefault(r => r.GroupCode == "Nhom1");
                if (rule1?.ThresholdTo.HasValue == true) thresholdExemption = rule1.ThresholdTo.Value;

                var rule3 = _db.HouseholdTaxRuleConfigs.FirstOrDefault(r => r.GroupCode == "Nhom3");
                if (rule3 != null) thresholdGroup3 = rule3.ThresholdFrom;
            }
            catch { }

            var rec = new HouseholdGroupRecommendation
            {
                AppliedThreshold = thresholdExemption
            };

            if (revenue <= thresholdExemption)
            {
                rec.RecommendedGroupCode = "Nhom1";
                rec.RecommendedGroupName = "Nhóm 1 – Doanh thu từ ngưỡng miễn thuế trở xuống";
                rec.RecommendedMethodCode = "MienThue";
                rec.Reason = $"Doanh thu ({revenue:N0} đ) từ ngưỡng miễn thuế ({thresholdExemption:N0} đ) trở xuống. Hộ kinh doanh không phải nộp thuế GTGT & TNCN.";
                rec.IsOverThreshold = false;
            }
            else if (revenue <= thresholdGroup3)
            {
                rec.RecommendedGroupCode = "Nhom2";
                rec.RecommendedGroupName = "Nhóm 2 – Doanh thu trên ngưỡng đến 3 tỷ đồng";
                rec.RecommendedMethodCode = "PP1_TyLe"; // Mặc định gợi ý PP1 (hoặc người dùng chọn PP2)
                rec.Reason = $"Doanh thu ({revenue:N0} đ) nằm trong khoảng từ {thresholdExemption:N0} đ đến {thresholdGroup3:N0} đ. Được lựa chọn giữa Phương pháp 1 (Tỷ lệ %) và Phương pháp 2 (Doanh thu - Chi phí 15%).";
                rec.IsOverThreshold = true;
            }
            else
            {
                rec.RecommendedGroupCode = "Nhom3";
                rec.RecommendedGroupName = "Nhóm 3 – Doanh thu trên 3 tỷ đồng";
                rec.RecommendedMethodCode = "PP3_ChiPhi";
                rec.Reason = $"Doanh thu ({revenue:N0} đ) trên {thresholdGroup3:N0} đ. Áp dụng phương pháp Doanh thu trừ chi phí (Thuế suất 17% đối với 3-50 tỷ; 20% đối với trên 50 tỷ).";
                rec.IsOverThreshold = true;

                if (revenue > thresholdGroup4)
                {
                    rec.WarningMessage = $"Doanh thu trên 50 tỷ ({revenue:N0} đ) sẽ chịu thuế suất TNCN 20% theo quy định cho quy mô lớn.";
                }
            }

            return rec;
        }

        public async Task<HouseholdBusinessProfile?> GetProfileAsync(int taxAccountId)
        {
            return await _db.HouseholdBusinessProfiles
                .Include(p => p.Industries)
                .Include(p => p.TaxAccount)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.TaxAccountId == taxAccountId);
        }

        public string SuggestTaxAuthorityByAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address)) return "Chi cục Thuế khu vực";

            string lower = address.ToLower();

            // Gợi ý tự động cho TP. Hồ Chí Minh
            if (lower.Contains("bình tân")) return "Chi cục Thuế Quận Bình Tân";
            if (lower.Contains("thủ đức") || lower.Contains("tp thủ đức") || lower.Contains("tp. thủ đức")) return "Chi cục Thuế Thành phố Thủ Đức";
            if (lower.Contains("quận 1") || lower.Contains("q1") || lower.Contains("q.1")) return "Chi cục Thuế Quận 1";
            if (lower.Contains("quận 3") || lower.Contains("q3") || lower.Contains("q.3")) return "Chi cục Thuế Quận 3";
            if (lower.Contains("quận 5") || lower.Contains("q5") || lower.Contains("q.5")) return "Chi cục Thuế Quận 5";
            if (lower.Contains("quận 7") || lower.Contains("q7") || lower.Contains("q.7")) return "Chi cục Thuế Quận 7";
            if (lower.Contains("quận 8") || lower.Contains("q8") || lower.Contains("q.8")) return "Chi cục Thuế Quận 8";
            if (lower.Contains("quận 10") || lower.Contains("q10") || lower.Contains("q.10")) return "Chi cục Thuế Quận 10";
            if (lower.Contains("quận 12") || lower.Contains("q12") || lower.Contains("q.12")) return "Chi cục Thuế Quận 12";
            if (lower.Contains("gò vấp")) return "Chi cục Thuế Quận Gò Vấp";
            if (lower.Contains("tân bình")) return "Chi cục Thuế Quận Tân Bình";
            if (lower.Contains("tân phú")) return "Chi cục Thuế Quận Tân Phú";
            if (lower.Contains("bình thạnh")) return "Chi cục Thuế Quận Bình Thạnh";
            if (lower.Contains("phú nhuận")) return "Chi cục Thuế Quận Phú Nhuận";
            if (lower.Contains("bình chánh")) return "Chi cục Thuế Huyện Bình Chánh";
            if (lower.Contains("hóc môn")) return "Chi cục Thuế Huyện Hóc Môn";
            if (lower.Contains("củ chi")) return "Chi cục Thuế Huyện Củ Chi";
            if (lower.Contains("nhà bè")) return "Chi cục Thuế Huyện Nhà Bè";
            if (lower.Contains("cần giờ")) return "Chi cục Thuế Huyện Cần Giờ";

            // Gợi ý tự động cho Hà Nội
            if (lower.Contains("cầu giấy")) return "Chi cục Thuế Quận Cầu Giấy";
            if (lower.Contains("đống đa")) return "Chi cục Thuế Quận Đống Đa";
            if (lower.Contains("ba đình")) return "Chi cục Thuế Quận Ba Đình";
            if (lower.Contains("hoàn kiếm")) return "Chi cục Thuế Quận Hoàn Kiếm";
            if (lower.Contains("hai bà trưng")) return "Chi cục Thuế Quận Hai Bà Trưng";
            if (lower.Contains("thanh xuân")) return "Chi cục Thuế Quận Thanh Xuân";
            if (lower.Contains("nam từ liêm")) return "Chi cục Thuế Quận Nam Từ Liêm";
            if (lower.Contains("bắc từ liêm")) return "Chi cục Thuế Quận Bắc Từ Liêm";
            if (lower.Contains("hà đông")) return "Chi cục Thuế Quận Hà Đông";
            if (lower.Contains("long biên")) return "Chi cục Thuế Quận Long Biên";
            if (lower.Contains("hoàng mai")) return "Chi cục Thuế Quận Hoàng Mai";

            // Gợi ý cho các tỉnh thành khác nếu có từ khóa quận/huyện
            var matchDistrict = Regex.Match(address, @"(Quận|Huyện|Thị xã|TP|Thành phố)\s+([A-ZÀ-Ỹa-zà-ỹ0-9\s]+?)(?:,|$)", RegexOptions.IgnoreCase);
            if (matchDistrict.Success)
            {
                return $"Chi cục Thuế {matchDistrict.Value.Trim().TrimEnd(',')}";
            }

            return "Chi cục Thuế quản lý địa bàn";
        }

        public async Task<IReadOnlyList<LedgerAssignmentConfig>> GetLedgersForGroupAndMethodAsync(string groupCode, string methodCode, bool hasOtherTaxes)
        {
            string targetKey = groupCode;
            if (groupCode == "Nhom2")
            {
                targetKey = methodCode == "PP2_ChiPhi" ? "Nhom2_PP2" : "Nhom2_PP1";
            }

            var ledgers = await _db.LedgerAssignmentConfigs
                .Where(l => l.TargetGroupOrMethod == targetKey)
                .OrderBy(l => l.DisplayOrder)
                .ToListAsync();

            if (hasOtherTaxes)
            {
                var s3a = await _db.LedgerAssignmentConfigs
                    .FirstOrDefaultAsync(l => l.TargetGroupOrMethod == "Common_OtherTax");
                if (s3a != null && !ledgers.Any(l => l.LedgerCode == s3a.LedgerCode))
                {
                    ledgers.Add(s3a);
                }
            }

            return ledgers;
        }

        public async Task<HouseholdSummaryViewModel> BuildSummaryAsync(HouseholdCreationRequest req)
        {
            var summary = new HouseholdSummaryViewModel
            {
                BusinessName = req.BusinessName,
                TaxCode = req.TaxCode,
                OwnerName = req.OwnerName,
                Address = req.BusinessAddress ?? "",
                TaxAuthority = string.IsNullOrWhiteSpace(req.TaxAuthority) ? SuggestTaxAuthorityByAddress(req.BusinessAddress ?? "") : req.TaxAuthority,
                EstimatedAnnualRevenue = req.EstimatedAnnualRevenue,
                TaxPeriod = "Kê khai theo Quý (hoặc Tháng tùy quy mô doanh thu)",
                TaxDeclarationForm = "Tờ khai thuế 01/CNKD (Thông tư 40/2021/TT-BTC)"
            };

            // Ngành nghề & Thuế suất
            var allIndustries = await _db.IndustryRateConfigs.ToListAsync();
            var selectedInds = allIndustries
                .Where(i => req.SelectedIndustryCodes != null && req.SelectedIndustryCodes.Contains(i.IndustryCode))
                .ToList();

            foreach (var ind in selectedInds)
            {
                summary.SelectedIndustriesWithRates.Add($"{ind.IndustryName} (GTGT: {ind.VatRate}%, TNCN: {ind.PitRate}%)");
            }

            // Nhóm & Phương pháp & Công thức
            if (req.SelectedGroup == "Nhom1")
            {
                summary.GroupName = "Nhóm 1 – Doanh thu từ ngưỡng miễn thuế trở xuống";
                summary.MethodName = "Không phải nộp thuế GTGT & TNCN";
                summary.VatFormula = "0 đ (Miễn nộp GTGT)";
                summary.PitFormula = "0 đ (Miễn nộp TNCN)";
            }
            else if (req.SelectedGroup == "Nhom2")
            {
                if (req.SelectedMethod == "PP2_ChiPhi")
                {
                    summary.GroupName = "Nhóm 2 – Doanh thu trên ngưỡng đến 3 tỷ đồng";
                    summary.MethodName = "Phương pháp 2: Doanh thu trừ chi phí (Thuế suất 15%)";
                    summary.VatFormula = "GTGT = Tỷ lệ % × Doanh thu (theo từng ngành nghề)";
                    summary.PitFormula = "TNCN = 15% × (Doanh thu − Chi phí hợp lý)";
                }
                else
                {
                    summary.GroupName = "Nhóm 2 – Doanh thu trên ngưỡng đến 3 tỷ đồng";
                    summary.MethodName = "Phương pháp 1: Tỷ lệ % trên doanh thu";
                    summary.VatFormula = "GTGT = Tỷ lệ % × Doanh thu (theo từng ngành nghề)";
                    summary.PitFormula = "TNCN = Tỷ lệ % × Doanh thu (áp dụng cho phần DT vượt ngưỡng nếu có)";
                }
            }
            else
            {
                summary.GroupName = "Nhóm 3 – Doanh thu trên 3 tỷ đồng";
                summary.MethodName = "Phương pháp Doanh thu trừ chi phí (Thuế suất 17% hoặc 20%)";
                summary.VatFormula = "GTGT = Tỷ lệ % × Doanh thu";
                summary.PitFormula = req.EstimatedAnnualRevenue > 50000000000m
                    ? "TNCN = 20% × (Doanh thu − Chi phí hợp lý) [Quy mô trên 50 tỷ]"
                    : "TNCN = 17% × (Doanh thu − Chi phí hợp lý) [Quy mô 3 tỷ – 50 tỷ]";
            }

            // Bộ sổ kế toán sẽ tạo
            var ledgers = await GetLedgersForGroupAndMethodAsync(req.SelectedGroup, req.SelectedMethod, req.HasOtherTaxes);
            foreach (var l in ledgers)
            {
                summary.GeneratedLedgers.Add($"{l.LedgerCode} – {l.LedgerName}");
            }

            return summary;
        }

        public async Task<TaxAccount> CreateHouseholdBusinessAsync(HouseholdCreationRequest req, string userId)
        {
            if (string.IsNullOrWhiteSpace(req.TaxCode))
                throw new ArgumentException("Mã số thuế / Số CCCD là bắt buộc.");

            string cleanTaxCode = req.TaxCode.Trim().Replace(" ", "");

            // 1. Kiểm tra chống trùng MST
            var existingAccount = await _db.TaxAccounts.FirstOrDefaultAsync(t => t.TaxCode == cleanTaxCode);
            if (existingAccount != null)
                throw new InvalidOperationException($"Mã số thuế / CCCD '{cleanTaxCode}' đã tồn tại trên hệ thống ({existingAccount.CompanyName}).");

            // 2. Tạo bản ghi TaxAccount với BusinessType = "HoKinhDoanh"
            var account = new TaxAccount
            {
                TaxCode = cleanTaxCode,
                BusinessType = "HoKinhDoanh",
                CompanyName = req.BusinessName.Trim(),
                ShortName = !string.IsNullOrWhiteSpace(req.ShortName) ? req.ShortName.Trim() : req.BusinessName.Trim(),
                Representative = req.OwnerName.Trim(), // Tên chủ hộ
                Address = req.BusinessAddress?.Trim() ?? "",
                PhoneNumber = req.PhoneNumber?.Trim(),
                Email = req.Email?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _db.TaxAccounts.Add(account);
            await _db.SaveChangesAsync();

            // 3. Tạo bản ghi HouseholdBusinessProfile
            string autoTaxAuthority = string.IsNullOrWhiteSpace(req.TaxAuthority)
                ? SuggestTaxAuthorityByAddress(req.BusinessAddress ?? "")
                : req.TaxAuthority.Trim();

            var profile = new HouseholdBusinessProfile
            {
                TaxAccountId = account.Id,
                OwnerName = req.OwnerName.Trim(),
                IdNumber = !string.IsNullOrWhiteSpace(req.IdNumber) ? req.IdNumber.Trim() : cleanTaxCode,
                BusinessStartDate = req.BusinessStartDate,
                TaxAuthority = autoTaxAuthority,
                EstimatedAnnualRevenue = req.EstimatedAnnualRevenue,
                PreviousYearRevenue = req.PreviousYearRevenue,
                SelectedGroup = req.SelectedGroup,
                SelectedMethod = req.SelectedMethod,
                HasOtherTaxes = req.HasOtherTaxes,
                TaxDeclarationPeriod = "Quarter",
                TaxDeclarationForm = "01/CNKD",
                MethodStabilityYears = 2,
                MethodEffectiveFrom = DateTime.Today,
                Notes = $"Đăng ký nhóm: {req.SelectedGroup}, Phương pháp: {req.SelectedMethod}",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _db.HouseholdBusinessProfiles.Add(profile);
            await _db.SaveChangesAsync();

            // 4. Lưu danh sách ngành nghề kinh doanh
            if (req.SelectedIndustryCodes != null && req.SelectedIndustryCodes.Any())
            {
                var indConfigs = await _db.IndustryRateConfigs
                    .Where(i => req.SelectedIndustryCodes.Contains(i.IndustryCode))
                    .ToListAsync();

                foreach (var ind in indConfigs)
                {
                    _db.HouseholdBusinessIndustries.Add(new HouseholdBusinessIndustry
                    {
                        HouseholdProfileId = profile.Id,
                        IndustryCode = ind.IndustryCode,
                        IndustryName = ind.IndustryName,
                        VatRate = ind.VatRate,
                        PitRate = ind.PitRate
                    });
                }
                await _db.SaveChangesAsync();
            }

            // 5. Gán quyền truy cập UserTaxAccount
            if (!string.IsNullOrEmpty(userId))
            {
                _db.UserTaxAccounts.Add(new UserTaxAccount
                {
                    UserId = userId,
                    TaxAccountId = account.Id,
                    IsDefault = false,
                    CanManage = true,
                    AssignedAt = DateTime.Now
                });
                await _db.SaveChangesAsync();
            }

            // 6. Ghi nhớ kết nối HĐĐT nếu có nhập
            if (!string.IsNullOrWhiteSpace(req.EInvoicePassword))
            {
                string einvUser = !string.IsNullOrWhiteSpace(req.EInvoiceUsername) ? req.EInvoiceUsername.Trim() : cleanTaxCode;
                var encrypted = _credentialProtector != null
                    ? _credentialProtector.Protect(req.EInvoicePassword)
                    : req.EInvoicePassword;

                _db.RemoteConnections.Add(new RemoteConnection
                {
                    TaxAccountId = account.Id,
                    ProviderName = "Gdt",
                    Username = einvUser,
                    RememberPassword = true,
                    EncryptedPassword = encrypted,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
                await _db.SaveChangesAsync();
            }

            // 7. Ghi Audit Log
            await _auditLog.LogActionAsync(
                "Thêm mới Hộ kinh doanh",
                $"Tên: {account.CompanyName} | MST/CCCD: {account.TaxCode}",
                $"Chủ hộ: {profile.OwnerName} | Nhóm: {profile.SelectedGroup} | Phương pháp: {profile.SelectedMethod} | Doanh thu dự kiến: {profile.EstimatedAnnualRevenue:N0} đ",
                account.Id);

            return account;
        }

        public async Task<bool> ChangeHouseholdGroupAsync(ChangeHouseholdGroupRequest req, string userId)
        {
            var profile = await _db.HouseholdBusinessProfiles
                .Include(p => p.TaxAccount)
                .FirstOrDefaultAsync(p => p.TaxAccountId == req.TaxAccountId);

            if (profile == null) return false;

            string oldGroup = profile.SelectedGroup;
            string oldMethod = profile.SelectedMethod;

            // Ghi log thay đổi nhóm
            _db.HouseholdGroupChangeLogs.Add(new HouseholdGroupChangeLog
            {
                HouseholdProfileId = profile.Id,
                FromGroup = oldGroup,
                ToGroup = req.TargetGroup,
                FromMethod = oldMethod,
                ToMethod = req.TargetMethod,
                EffectiveDate = req.EffectiveDate,
                Reason = req.Reason,
                ChangedBy = userId,
                CreatedAt = DateTime.Now
            });

            // Cập nhật profile
            profile.SelectedGroup = req.TargetGroup;
            profile.SelectedMethod = req.TargetMethod;
            profile.MethodEffectiveFrom = req.EffectiveDate;
            profile.UpdatedAt = DateTime.Now;

            await _db.SaveChangesAsync();

            await _auditLog.LogActionAsync(
                "Chuyển nhóm tính thuế Hộ kinh doanh",
                $"Hộ kinh doanh: {profile.TaxAccount?.CompanyName}",
                $"Chuyển từ [{oldGroup} - {oldMethod}] sang [{req.TargetGroup} - {req.TargetMethod}]. Lý do: {req.Reason}",
                req.TaxAccountId);

            return true;
        }
    }
}
