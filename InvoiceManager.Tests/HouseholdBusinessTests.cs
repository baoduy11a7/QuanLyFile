using InvoiceManager.Data;
using InvoiceManager.Models.Entities;
using InvoiceManager.Models.ViewModels;
using InvoiceManager.Services;
using InvoiceManager.Services.Household;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace InvoiceManager.Tests
{
    public class HouseholdBusinessTests : IDisposable
    {
        private readonly ApplicationDbContext _db;
        private readonly Mock<IAuditLogService> _auditLogMock;
        private readonly HouseholdBusinessService _service;

        public HouseholdBusinessTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _db = new ApplicationDbContext(options);
            _auditLogMock = new Mock<IAuditLogService>();
            _service = new HouseholdBusinessService(_db, _auditLogMock.Object);

            SeedConfigurations();
        }

        public void Dispose()
        {
            _db.Database.EnsureDeleted();
            _db.Dispose();
        }

        private void SeedConfigurations()
        {
            // Seed Tax Rule Configs
            _db.HouseholdTaxRuleConfigs.AddRange(
                new HouseholdTaxRuleConfig
                {
                    GroupCode = "Nhom1",
                    GroupName = "Nhóm 1 – Doanh thu từ ngưỡng miễn thuế trở xuống",
                    ThresholdFrom = 0,
                    ThresholdTo = 500000000m,
                    MethodCode = "MienThue",
                    MethodName = "Không phải nộp thuế GTGT & TNCN",
                    VatFormulaDescription = "Không phải nộp GTGT",
                    PitFormulaDescription = "Không phải nộp TNCN",
                    PitRate = 0,
                    EffectiveFrom = new DateTime(2022, 1, 1),
                    LegalBasis = "CẦN XÁC MINH theo Luật thuế hiện hành",
                    DisplayOrder = 1
                },
                new HouseholdTaxRuleConfig
                {
                    GroupCode = "Nhom2_PP1",
                    GroupName = "Nhóm 2 – Phương pháp 1: Tỷ lệ % trên doanh thu",
                    ThresholdFrom = 500000000m,
                    ThresholdTo = 3000000000m,
                    MethodCode = "PP1_TyLe",
                    MethodName = "Phương pháp 1: Tỷ lệ % trên doanh thu",
                    VatFormulaDescription = "GTGT = Tỷ lệ % × Doanh thu",
                    PitFormulaDescription = "TNCN = Tỷ lệ % × Doanh thu",
                    PitRate = 0,
                    EffectiveFrom = new DateTime(2022, 1, 1),
                    LegalBasis = "Thông tư 40/2021/TT-BTC",
                    DisplayOrder = 2
                },
                new HouseholdTaxRuleConfig
                {
                    GroupCode = "Nhom2_PP2",
                    GroupName = "Nhóm 2 – Phương pháp 2: Doanh thu trừ chi phí (15%)",
                    ThresholdFrom = 500000000m,
                    ThresholdTo = 3000000000m,
                    MethodCode = "PP2_ChiPhi",
                    MethodName = "Phương pháp 2: Doanh thu trừ chi phí (Thuế suất 15%)",
                    VatFormulaDescription = "GTGT = Tỷ lệ % × Doanh thu",
                    PitFormulaDescription = "TNCN = 15% × (Doanh thu − Chi phí hợp lý)",
                    PitRate = 15,
                    EffectiveFrom = new DateTime(2022, 1, 1),
                    LegalBasis = "Thông tư 88/2021/TT-BTC",
                    DisplayOrder = 3
                },
                new HouseholdTaxRuleConfig
                {
                    GroupCode = "Nhom3",
                    GroupName = "Nhóm 3 – Doanh thu trên 3 tỷ đến 50 tỷ đồng",
                    ThresholdFrom = 3000000000m,
                    ThresholdTo = 50000000000m,
                    MethodCode = "PP3_ChiPhi",
                    MethodName = "Phương pháp Doanh thu trừ chi phí (Thuế suất 17%)",
                    VatFormulaDescription = "GTGT = Tỷ lệ % × Doanh thu",
                    PitFormulaDescription = "TNCN = 17% × (Doanh thu − Chi phí hợp lý)",
                    PitRate = 17,
                    EffectiveFrom = new DateTime(2022, 1, 1),
                    LegalBasis = "Thông tư 88/2021/TT-BTC",
                    DisplayOrder = 4
                },
                new HouseholdTaxRuleConfig
                {
                    GroupCode = "Nhom4",
                    GroupName = "Nhóm 4 – Doanh thu trên 50 tỷ đồng",
                    ThresholdFrom = 50000000000m,
                    ThresholdTo = null,
                    MethodCode = "PP3_ChiPhi_Tren50Ty",
                    MethodName = "Phương pháp Doanh thu trừ chi phí (Thuế suất 20%)",
                    VatFormulaDescription = "GTGT = Tỷ lệ % × Doanh thu",
                    PitFormulaDescription = "TNCN = 20% × (Doanh thu − Chi phí hợp lý)",
                    PitRate = 20,
                    EffectiveFrom = new DateTime(2022, 1, 1),
                    LegalBasis = "Thông tư 88/2021/TT-BTC",
                    DisplayOrder = 5
                }
            );

            // Seed Industry Rate Configs
            _db.IndustryRateConfigs.AddRange(
                new IndustryRateConfig { IndustryCode = "PP_HANGHOA", IndustryName = "Phân phối, cung cấp hàng hóa", VatRate = 1.0m, PitRate = 0.5m, DisplayOrder = 1 },
                new IndustryRateConfig { IndustryCode = "DICHVU_XAYDUNG_KHONGBAOTHAU", IndustryName = "Dịch vụ, xây dựng không bao thầu nguyên vật liệu", VatRate = 5.0m, PitRate = 2.0m, DisplayOrder = 2 },
                new IndustryRateConfig { IndustryCode = "SANXUAT_VANTAI_BAOTHAU", IndustryName = "Sản xuất, vận tải có bao thầu", VatRate = 3.0m, PitRate = 1.5m, DisplayOrder = 3 }
            );

            // Seed Ledger Assignment Configs
            _db.LedgerAssignmentConfigs.AddRange(
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom1", LedgerCode = "S1a-HKD", LedgerName = "Sổ chi tiết doanh thu", DisplayOrder = 1 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP1", LedgerCode = "S2a-HKD", LedgerName = "Sổ chi tiết doanh thu theo tỷ lệ %", DisplayOrder = 2 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP2", LedgerCode = "S2b-HKD", LedgerName = "Sổ chi tiết vật liệu, sản phẩm, hàng hóa", DisplayOrder = 3 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP2", LedgerCode = "S2c-HKD", LedgerName = "Sổ chi phí sản xuất, kinh doanh", DisplayOrder = 4 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP2", LedgerCode = "S2d-HKD", LedgerName = "Sổ theo dõi thuế với NSNN", DisplayOrder = 5 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP2", LedgerCode = "S2e-HKD", LedgerName = "Sổ theo dõi tiền lương", DisplayOrder = 6 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom3", LedgerCode = "S2b-HKD", LedgerName = "Sổ chi tiết vật liệu, sản phẩm, hàng hóa", DisplayOrder = 7 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom3", LedgerCode = "S2c-HKD", LedgerName = "Sổ chi phí sản xuất, kinh doanh", DisplayOrder = 8 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom3", LedgerCode = "S2d-HKD", LedgerName = "Sổ theo dõi thuế với NSNN", DisplayOrder = 9 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom3", LedgerCode = "S2e-HKD", LedgerName = "Sổ theo dõi tiền lương", DisplayOrder = 10 },
                new LedgerAssignmentConfig { TargetGroupOrMethod = "Common_OtherTax", LedgerCode = "S3a-HKD", LedgerName = "Sổ theo dõi thuế khác (Tài nguyên, BVMT, TTĐB...)", DisplayOrder = 15 }
            );

            _db.SaveChanges();
        }

        [Theory]
        [InlineData(100000000, "Nhom1", "MienThue")]     // 100 triệu <= 500 triệu -> Nhóm 1
        [InlineData(500000000, "Nhom1", "MienThue")]     // Đúng ngưỡng 500 triệu -> Nhóm 1
        [InlineData(500000001, "Nhom2", "PP1_TyLe")]     // 500 triệu + 1 đ -> Nhóm 2
        [InlineData(2500000000, "Nhom2", "PP1_TyLe")]    // 2.5 tỷ -> Nhóm 2
        [InlineData(3000000000, "Nhom2", "PP1_TyLe")]    // Đúng 3 tỷ -> Nhóm 2
        [InlineData(3000000001, "Nhom3", "PP3_ChiPhi")]  // 3 tỷ + 1 đ -> Nhóm 3
        [InlineData(50000000000, "Nhom3", "PP3_ChiPhi")] // Đúng 50 tỷ -> Nhóm 3
        [InlineData(60000000000, "Nhom3", "PP3_ChiPhi")] // 60 tỷ (> 50 tỷ) -> Nhóm 3 (cảnh báo mức 20%)
        public void Test1_RevenueBoundaries_AutoRecommendsCorrectGroup(decimal revenue, string expectedGroup, string expectedMethod)
        {
            var recommendation = _service.RecommendGroup(revenue, 0);

            Assert.NotNull(recommendation);
            Assert.Equal(expectedGroup, recommendation.RecommendedGroupCode);
            Assert.Equal(expectedMethod, recommendation.RecommendedMethodCode);

            if (revenue > 50000000000m)
            {
                Assert.Contains("20%", recommendation.WarningMessage);
            }
        }

        [Fact]
        public async Task Test2_Group1_ExemptTax_AssignsOnlyS1aLedger()
        {
            // Nhóm 1: Doanh thu <= ngưỡng miễn thuế -> Sổ S1a-HKD, Thuế GTGT & TNCN = 0
            var ledgers = await _service.GetLedgersForGroupAndMethodAsync("Nhom1", "MienThue", hasOtherTaxes: false);

            Assert.Single(ledgers);
            Assert.Equal("S1a-HKD", ledgers[0].LedgerCode);
        }

        [Fact]
        public async Task Test3_Group2_Method1VsMethod2_AssignsCorrectLedgers()
        {
            // Nhóm 2 - Phương pháp 1: Sổ S2a-HKD
            var ledgersPP1 = await _service.GetLedgersForGroupAndMethodAsync("Nhom2", "PP1_TyLe", hasOtherTaxes: false);
            Assert.Single(ledgersPP1);
            Assert.Equal("S2a-HKD", ledgersPP1[0].LedgerCode);

            // Nhóm 2 - Phương pháp 2: Sổ S2b, S2c, S2d, S2e
            var ledgersPP2 = await _service.GetLedgersForGroupAndMethodAsync("Nhom2", "PP2_ChiPhi", hasOtherTaxes: false);
            Assert.Equal(4, ledgersPP2.Count);
            Assert.Contains(ledgersPP2, l => l.LedgerCode == "S2b-HKD");
            Assert.Contains(ledgersPP2, l => l.LedgerCode == "S2c-HKD");
            Assert.Contains(ledgersPP2, l => l.LedgerCode == "S2d-HKD");
            Assert.Contains(ledgersPP2, l => l.LedgerCode == "S2e-HKD");
        }

        [Fact]
        public async Task Test4_Group3_AssignsS2bToS2e_AndAddsS3aIfHasOtherTaxes()
        {
            // Nhóm 3 có phát sinh thuế tài nguyên/BVMT -> Phải có thêm sổ S3a-HKD
            var ledgers = await _service.GetLedgersForGroupAndMethodAsync("Nhom3", "PP3_ChiPhi", hasOtherTaxes: true);

            Assert.Equal(5, ledgers.Count);
            Assert.Contains(ledgers, l => l.LedgerCode == "S2b-HKD");
            Assert.Contains(ledgers, l => l.LedgerCode == "S2c-HKD");
            Assert.Contains(ledgers, l => l.LedgerCode == "S2d-HKD");
            Assert.Contains(ledgers, l => l.LedgerCode == "S2e-HKD");
            Assert.Contains(ledgers, l => l.LedgerCode == "S3a-HKD");
        }

        [Fact]
        public async Task Test5_CreateHouseholdBusiness_Success_PersistsMultiIndustriesAndProfile()
        {
            var req = new HouseholdCreationRequest
            {
                TaxCode = "8347291054",
                BusinessName = "HỘ KINH DOANH MINH TRÍ",
                ShortName = "HKD MINH TRÍ",
                OwnerName = "Lê Minh Trí",
                IdNumber = "079095012345",
                BusinessAddress = "125 Lê Văn Quới, Phường Bình Trị Đông, Quận Bình Tân, TP. Hồ Chí Minh",
                PhoneNumber = "0908123456",
                Email = "minhtri@gmail.com",
                EstimatedAnnualRevenue = 2000000000m, // 2 tỷ
                SelectedGroup = "Nhom2",
                SelectedMethod = "PP2_ChiPhi",
                HasOtherTaxes = true,
                SelectedIndustryCodes = new List<string> { "PP_HANGHOA", "DICHVU_XAYDUNG_KHONGBAOTHAU" }
            };

            var account = await _service.CreateHouseholdBusinessAsync(req, "test-user-id");

            Assert.NotNull(account);
            Assert.Equal("8347291054", account.TaxCode);
            Assert.Equal("HoKinhDoanh", account.BusinessType);
            Assert.Equal("Lê Minh Trí", account.Representative);

            // Kiểm tra profile
            var profile = await _db.HouseholdBusinessProfiles
                .Include(p => p.Industries)
                .FirstOrDefaultAsync(p => p.TaxAccountId == account.Id);

            Assert.NotNull(profile);
            Assert.Equal("Lê Minh Trí", profile.OwnerName);
            Assert.Equal("Nhom2", profile.SelectedGroup);
            Assert.Equal("PP2_ChiPhi", profile.SelectedMethod);
            Assert.True(profile.HasOtherTaxes);
            Assert.Equal("Chi cục Thuế Quận Bình Tân", profile.TaxAuthority); // Tự động nhận diện từ địa chỉ
            Assert.Equal(2, profile.Industries.Count);

            // Kiểm tra tóm tắt Bước 4
            var summary = await _service.BuildSummaryAsync(req);
            Assert.NotNull(summary);
            Assert.Contains("15%", summary.PitFormula);
            Assert.Contains("S3a-HKD", string.Join(",", summary.GeneratedLedgers));
        }

        [Fact]
        public async Task Test6_CreateHouseholdBusiness_DuplicateTaxCode_ThrowsInvalidOperationException()
        {
            // Seed tài khoản đã có
            _db.TaxAccounts.Add(new TaxAccount
            {
                Id = 99,
                TaxCode = "0317668491",
                CompanyName = "CÔNG TY ĐÃ TỒN TẠI",
                BusinessType = "DoanhNghiep",
                IsActive = true
            });
            await _db.SaveChangesAsync();

            var req = new HouseholdCreationRequest
            {
                TaxCode = "0317668491", // Trùng mã
                BusinessName = "HỘ KINH DOANH TRÙNG MÃ",
                OwnerName = "Trần Văn B",
                ShortName = "HKD B",
                BusinessAddress = "Hà Nội",
                SelectedGroup = "Nhom1",
                SelectedMethod = "MienThue"
            };

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateHouseholdBusinessAsync(req, "user-id"));

            Assert.Contains("đã tồn tại", ex.Message);
        }

        [Fact]
        public async Task Test7_ChangeGroupMidYear_LogsHistoryAndUpdatesProfile()
        {
            var req = new HouseholdCreationRequest
            {
                TaxCode = "8899776655",
                BusinessName = "HKD NGUYỄN VĂN C",
                ShortName = "HKD C",
                OwnerName = "Nguyễn Văn C",
                BusinessAddress = "Quận 1, TP Hồ Chí Minh",
                EstimatedAnnualRevenue = 800000000m,
                SelectedGroup = "Nhom2",
                SelectedMethod = "PP1_TyLe"
            };

            var account = await _service.CreateHouseholdBusinessAsync(req, "admin");

            // Giữa năm doanh thu vượt 3 tỷ -> Chuyển sang Nhóm 3
            var changeReq = new ChangeHouseholdGroupRequest
            {
                TaxAccountId = account.Id,
                TargetGroup = "Nhom3",
                TargetMethod = "PP3_ChiPhi",
                Reason = "Doanh thu thực tế vượt 3 tỷ đồng theo Bảng kê bán lẻ Quý 3",
                EffectiveDate = new DateTime(2026, 10, 1)
            };

            var result = await _service.ChangeHouseholdGroupAsync(changeReq, "admin");
            Assert.True(result);

            var profile = await _db.HouseholdBusinessProfiles
                .Include(p => p.ChangeLogs)
                .FirstOrDefaultAsync(p => p.TaxAccountId == account.Id);

            Assert.NotNull(profile);
            Assert.Equal("Nhom3", profile.SelectedGroup);
            Assert.Equal("PP3_ChiPhi", profile.SelectedMethod);
            Assert.Single(profile.ChangeLogs);

            var log = profile.ChangeLogs.First();
            Assert.Equal("Nhom2", log.FromGroup);
            Assert.Equal("Nhom3", log.ToGroup);
            Assert.Equal("PP1_TyLe", log.FromMethod);
            Assert.Equal("PP3_ChiPhi", log.ToMethod);
            Assert.Contains("vượt 3 tỷ", log.Reason);
        }

        [Fact]
        public async Task GetProfileAsync_ReturnsHouseholdProfile_WithIndustriesAndTaxAccount()
        {
            var req = new HouseholdCreationRequest
            {
                TaxCode = "0319988776",
                BusinessName = "HỘ KINH DOANH TIỆM GỐM",
                OwnerName = "Vũ Thị Sen",
                BusinessAddress = "12 Trần Hưng Đạo, Quận 1, TP. HCM",
                EstimatedAnnualRevenue = 600000000m,
                SelectedGroup = "Nhom2",
                SelectedMethod = "PP1_TyLe",
                SelectedIndustryCodes = new List<string> { "PP_HANGHOA", "DICHVU_XAYDUNG_KHONGBAOTHAU" }
            };

            var account = await _service.CreateHouseholdBusinessAsync(req, "user-123");
            Assert.NotNull(account);

            var profile = await _service.GetProfileAsync(account.Id);
            Assert.NotNull(profile);
            Assert.Equal("0319988776", profile.TaxAccount?.TaxCode);
            Assert.Equal("HoKinhDoanh", profile.TaxAccount?.BusinessType);
            Assert.Equal(2, profile.Industries.Count);
        }

        [Fact]
        public async Task MultipleAccountsCreation_RetainsAllAccounts_NeverDropsPreviousAccounts()
        {
            var req1 = new HouseholdCreationRequest
            {
                TaxCode = "0311111111",
                BusinessName = "HỘ KINH DOANH A",
                OwnerName = "Nguyễn Văn A",
                EstimatedAnnualRevenue = 400000000m,
                SelectedGroup = "Nhom1",
                SelectedMethod = "MienThue"
            };

            var req2 = new HouseholdCreationRequest
            {
                TaxCode = "0322222222",
                BusinessName = "HỘ KINH DOANH B",
                OwnerName = "Trần Thị B",
                EstimatedAnnualRevenue = 1500000000m,
                SelectedGroup = "Nhom2",
                SelectedMethod = "PP2_ChiPhi"
            };

            var acc1 = await _service.CreateHouseholdBusinessAsync(req1, "admin");
            var acc2 = await _service.CreateHouseholdBusinessAsync(req2, "admin");

            // Kiểm tra cả 2 tài khoản đều lưu độc lập trong CSDL
            var allAccounts = await _db.TaxAccounts.Where(t => t.IsActive).ToListAsync();
            Assert.Contains(allAccounts, a => a.TaxCode == "0311111111");
            Assert.Contains(allAccounts, a => a.TaxCode == "0322222222");
            Assert.True(allAccounts.Count >= 2);
        }
    }
}

