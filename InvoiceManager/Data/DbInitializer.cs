using System.IO;
using InvoiceManager.Services.Parsers;
using InvoiceManager.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InvoiceManager.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            if (context.Database.IsSqlServer())
            {
                await context.Database.MigrateAsync();
            }
            else
            {
                await context.Database.EnsureCreatedAsync();
            }

            // Đảm bảo các cột mới (BusinessType, ShortName, AccountantName) luôn tồn tại trên mọi hệ CSDL (SQL Server, SQLite, PostgreSQL)
            await EnsureTaxAccountColumnsAsync(context);

            // Đảm bảo các cột mới phục vụ quản lý hóa đơn chi tiết & toàn diện luôn tồn tại
            await EnsureInvoiceColumnsAsync(context);

            // Đảm bảo các bảng quản lý Hộ kinh doanh & Cấu hình thuế luôn tồn tại
            await EnsureHouseholdTablesAsync(context);

            // Nạp cấu hình pháp lý chuẩn cho Hộ kinh doanh (Ngưỡng, Ngành nghề, Sổ sách theo TT 88/2021 & TT 40/2021)
            await SeedHouseholdLegalConfigsAsync(context);

            // Tự động chuẩn hóa & khắc phục lỗi ngày lập, tên hàng hóa, đơn vị tính cho các hóa đơn hiện có
            await RepairExistingInvoicesAsync(context);

            // 1. Seed Roles
            string[] roles = { "Admin", "Accountant", "Viewer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Users
            var adminUser = await userManager.FindByEmailAsync("admin@invoicemanager.vn");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin@invoicemanager.vn",
                    Email = "admin@invoicemanager.vn",
                    FullName = "Nguyễn Văn Quản Trị (Admin)",
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123456");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            var accountantUser = await userManager.FindByEmailAsync("ketoan@invoicemanager.vn");
            if (accountantUser == null)
            {
                accountantUser = new ApplicationUser
                {
                    UserName = "ketoan@invoicemanager.vn",
                    Email = "ketoan@invoicemanager.vn",
                    FullName = "Trần Thị Mai (Kế toán trưởng)",
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                var result = await userManager.CreateAsync(accountantUser, "Ketoan@123456");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(accountantUser, "Accountant");
                }
            }

            var viewerUser = await userManager.FindByEmailAsync("viewer@invoicemanager.vn");
            if (viewerUser == null)
            {
                viewerUser = new ApplicationUser
                {
                    UserName = "viewer@invoicemanager.vn",
                    Email = "viewer@invoicemanager.vn",
                    FullName = "Lê Hoàng Nam (Giám sát / Kiểm toán)",
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                var result = await userManager.CreateAsync(viewerUser, "Viewer@123456");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(viewerUser, "Viewer");
                }
            }

            // 3. Seed Tax Accounts (Công ty)
            if (!await context.TaxAccounts.AnyAsync())
            {
                var company1 = new TaxAccount
                {
                    TaxCode = "0101234567",
                    BusinessType = "DoanhNghiep",
                    ShortName = "AN PHÁT TECH",
                    AccountantName = "Trần Thị Mai",
                    CompanyName = "CÔNG TY TNHH CÔNG NGHỆ VÀ DỊCH VỤ AN PHÁT",
                    Address = "Tầng 8, Tòa nhà Keangnam Landmark 72, Đường Phạm Hùng, Phường Mễ Trì, Quận Nam Từ Liêm, TP Hà Nội",
                    Email = "ketoan@anphat-tech.vn",
                    PhoneNumber = "0243.888.9999",
                    Representative = "Nguyễn Văn An",
                    IsActive = true,
                    CreatedAt = DateTime.Now.AddMonths(-12)
                };

                var company2 = new TaxAccount
                {
                    TaxCode = "0312987654",
                    BusinessType = "DoanhNghiep",
                    ShortName = "VIỆT THÀNH CORP",
                    AccountantName = "Trần Thị Mai",
                    CompanyName = "CÔNG TY CỔ PHẦN THƯƠNG MẠI SẢN XUẤT VIỆT THÀNH",
                    Address = "Số 120 Đường Nguyễn Thị Minh Khai, Phường Võ Thị Sáu, Quận 3, TP Hồ Chí Minh",
                    Email = "contact@vietthanhcorp.vn",
                    PhoneNumber = "0283.777.6666",
                    Representative = "Lê Thị Bích Thành",
                    IsActive = true,
                    CreatedAt = DateTime.Now.AddMonths(-6)
                };

                var company3 = new TaxAccount
                {
                    TaxCode = "0314094922",
                    BusinessType = "DoanhNghiep",
                    ShortName = "BẢO DUY TECH",
                    AccountantName = "Trần Thị Mai",
                    CompanyName = "CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ BẢO DUY",
                    Address = "Khu Phố 6, Phường Linh Trung, Thành phố Thủ Đức, TP Hồ Chí Minh",
                    Email = "contact@baoduytech.vn",
                    PhoneNumber = "0287.300.9988",
                    Representative = "Bảo Duy",
                    IsActive = true,
                    CreatedAt = DateTime.Now.AddMonths(-3)
                };

                context.TaxAccounts.AddRange(company1, company2, company3);
                await context.SaveChangesAsync();

                // Gán quyền truy cập TaxAccount:
                // - Admin công ty: chỉ được xem đúng 1 công ty / hộ kinh doanh của mình
                // - Kế toán: quản lý tất cả các công ty / hộ kinh doanh
                if (adminUser != null)
                {
                    context.UserTaxAccounts.Add(
                        new UserTaxAccount { UserId = adminUser.Id, TaxAccountId = company1.Id, IsDefault = true, CanManage = false }
                    );
                }

                if (accountantUser != null)
                {
                    context.UserTaxAccounts.AddRange(
                        new UserTaxAccount { UserId = accountantUser.Id, TaxAccountId = company1.Id, IsDefault = false, CanManage = true },
                        new UserTaxAccount { UserId = accountantUser.Id, TaxAccountId = company2.Id, IsDefault = false, CanManage = true },
                        new UserTaxAccount { UserId = accountantUser.Id, TaxAccountId = company3.Id, IsDefault = true, CanManage = true }
                    );
                }

                if (viewerUser != null)
                {
                    context.UserTaxAccounts.AddRange(
                        new UserTaxAccount { UserId = viewerUser.Id, TaxAccountId = company1.Id, IsDefault = false, CanManage = false },
                        new UserTaxAccount { UserId = viewerUser.Id, TaxAccountId = company3.Id, IsDefault = true, CanManage = false }
                    );
                }

                await context.SaveChangesAsync();

                // Seed hóa đơn mẫu thực tế cho các công ty
                await SeedSampleInvoicesAsync(context, company1.Id, company1.TaxCode, company1.CompanyName);
                await SeedSampleInvoicesAsync(context, company2.Id, company2.TaxCode, company2.CompanyName);
                await SeedSampleInvoicesAsync(context, company3.Id, company3.TaxCode, company3.CompanyName);
            }
            else
            {
                // Chuẩn hóa phân quyền trên CSDL hiện có:
                // 1. Tài khoản Admin chỉ giữ lại đúng 1 công ty / hộ kinh doanh của mình
                if (adminUser != null)
                {
                    var adminMappings = await context.UserTaxAccounts
                        .Include(u => u.TaxAccount)
                        .Where(u => u.UserId == adminUser.Id)
                        .OrderByDescending(u => u.IsDefault)
                        .ThenByDescending(u => u.AssignedAt)
                        .ToListAsync();

                    if (adminMappings.Count > 1)
                    {
                        var primaryMapping = adminMappings.First();
                        primaryMapping.IsDefault = true;
                        primaryMapping.CanManage = false;
                        context.UserTaxAccounts.RemoveRange(adminMappings.Skip(1));
                        await context.SaveChangesAsync();
                    }
                    else if (adminMappings.Count == 0)
                    {
                        var firstActiveCompany = await context.TaxAccounts
                            .Where(t => t.IsActive)
                            .OrderBy(t => t.Id)
                            .FirstOrDefaultAsync();
                        if (firstActiveCompany != null)
                        {
                            context.UserTaxAccounts.Add(new UserTaxAccount
                            {
                                UserId = adminUser.Id,
                                TaxAccountId = firstActiveCompany.Id,
                                IsDefault = true,
                                CanManage = false,
                                AssignedAt = DateTime.Now
                            });
                            await context.SaveChangesAsync();
                        }
                    }
                }

                // 2. Tài khoản Kế toán có quyền quản lý tất cả các công ty / hộ kinh doanh đang hoạt động
                if (accountantUser != null)
                {
                    var allActiveIds = await context.TaxAccounts
                        .Where(t => t.IsActive)
                        .Select(t => t.Id)
                        .ToListAsync();

                    var existingAccIds = await context.UserTaxAccounts
                        .Where(u => u.UserId == accountantUser.Id)
                        .Select(u => u.TaxAccountId)
                        .ToListAsync();

                    bool hasAnyDefault = await context.UserTaxAccounts
                        .AnyAsync(u => u.UserId == accountantUser.Id && u.IsDefault);

                    bool addedAny = false;
                    foreach (var compId in allActiveIds)
                    {
                        if (!existingAccIds.Contains(compId))
                        {
                            context.UserTaxAccounts.Add(new UserTaxAccount
                            {
                                UserId = accountantUser.Id,
                                TaxAccountId = compId,
                                IsDefault = !hasAnyDefault,
                                CanManage = true,
                                AssignedAt = DateTime.Now
                            });
                            hasAnyDefault = true;
                            addedAny = true;
                        }
                    }
                    if (addedAny)
                    {
                        await context.SaveChangesAsync();
                    }
                }
            }
        }

        private static async Task EnsureTaxAccountColumnsAsync(ApplicationDbContext context)
        {
            if (context.Database.IsSqlServer())
            {
                var sql = @"
IF COL_LENGTH('TaxAccounts', 'BusinessType') IS NULL
    ALTER TABLE [TaxAccounts] ADD [BusinessType] nvarchar(30) NOT NULL DEFAULT 'DoanhNghiep';
IF COL_LENGTH('TaxAccounts', 'ShortName') IS NULL
    ALTER TABLE [TaxAccounts] ADD [ShortName] nvarchar(150) NULL;
IF COL_LENGTH('TaxAccounts', 'AccountantName') IS NULL
    ALTER TABLE [TaxAccounts] ADD [AccountantName] nvarchar(100) NULL;
";
                try { await context.Database.ExecuteSqlRawAsync(sql); } catch { }
            }
            else if (context.Database.IsSqlite())
            {
                try { await context.Database.ExecuteSqlRawAsync("ALTER TABLE TaxAccounts ADD COLUMN BusinessType TEXT NOT NULL DEFAULT 'DoanhNghiep';"); } catch { }
                try { await context.Database.ExecuteSqlRawAsync("ALTER TABLE TaxAccounts ADD COLUMN ShortName TEXT NULL;"); } catch { }
                try { await context.Database.ExecuteSqlRawAsync("ALTER TABLE TaxAccounts ADD COLUMN AccountantName TEXT NULL;"); } catch { }
            }
            else
            {
                // PostgreSQL
                try { await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"TaxAccounts\" ADD COLUMN IF NOT EXISTS \"BusinessType\" varchar(30) NOT NULL DEFAULT 'DoanhNghiep';"); } catch { }
                try { await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"TaxAccounts\" ADD COLUMN IF NOT EXISTS \"ShortName\" varchar(150) NULL;"); } catch { }
                try { await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"TaxAccounts\" ADD COLUMN IF NOT EXISTS \"AccountantName\" varchar(100) NULL;"); } catch { }
            }
        }

        private static async Task EnsureInvoiceColumnsAsync(ApplicationDbContext context)
        {
            if (context.Database.IsSqlServer())
            {
                var sql = @"
IF COL_LENGTH('Invoices', 'TemplateCode') IS NULL ALTER TABLE [Invoices] ADD [TemplateCode] nvarchar(20) NOT NULL DEFAULT '1';
IF COL_LENGTH('Invoices', 'SignedDate') IS NULL ALTER TABLE [Invoices] ADD [SignedDate] datetime2 NULL;
IF COL_LENGTH('Invoices', 'BuyerCitizenId') IS NULL ALTER TABLE [Invoices] ADD [BuyerCitizenId] nvarchar(50) NULL;
IF COL_LENGTH('Invoices', 'SellerWebsite') IS NULL ALTER TABLE [Invoices] ADD [SellerWebsite] nvarchar(500) NULL;
IF COL_LENGTH('Invoices', 'Currency') IS NULL ALTER TABLE [Invoices] ADD [Currency] nvarchar(20) NOT NULL DEFAULT 'VND';
IF COL_LENGTH('Invoices', 'ExchangeRate') IS NULL ALTER TABLE [Invoices] ADD [ExchangeRate] decimal(18,4) NOT NULL DEFAULT 1;
IF COL_LENGTH('Invoices', 'AmountBeforeTaxVnd') IS NULL ALTER TABLE [Invoices] ADD [AmountBeforeTaxVnd] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('Invoices', 'TaxAmountVnd') IS NULL ALTER TABLE [Invoices] ADD [TaxAmountVnd] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('Invoices', 'TotalAmountVnd') IS NULL ALTER TABLE [Invoices] ADD [TotalAmountVnd] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('Invoices', 'DiscountAmount') IS NULL ALTER TABLE [Invoices] ADD [DiscountAmount] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('Invoices', 'FeeAmount') IS NULL ALTER TABLE [Invoices] ADD [FeeAmount] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('Invoices', 'PaymentMethod') IS NULL ALTER TABLE [Invoices] ADD [PaymentMethod] nvarchar(100) NULL;
IF COL_LENGTH('Invoices', 'InvoiceProperty') IS NULL ALTER TABLE [Invoices] ADD [InvoiceProperty] nvarchar(100) NULL;
IF COL_LENGTH('Invoices', 'VerificationResult') IS NULL ALTER TABLE [Invoices] ADD [VerificationResult] nvarchar(200) NULL;
IF COL_LENGTH('Invoices', 'VehicleNumber') IS NULL ALTER TABLE [Invoices] ADD [VehicleNumber] nvarchar(50) NULL;
IF COL_LENGTH('Invoices', 'ReplacedOrAdjustedNote') IS NULL ALTER TABLE [Invoices] ADD [ReplacedOrAdjustedNote] nvarchar(500) NULL;
IF COL_LENGTH('Invoices', 'LookupCode') IS NULL ALTER TABLE [Invoices] ADD [LookupCode] nvarchar(100) NULL;
IF COL_LENGTH('Invoices', 'LookupUrl') IS NULL ALTER TABLE [Invoices] ADD [LookupUrl] nvarchar(1000) NULL;

IF COL_LENGTH('InvoiceDetails', 'DiscountRate') IS NULL ALTER TABLE [InvoiceDetails] ADD [DiscountRate] decimal(5,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('InvoiceDetails', 'DiscountAmount') IS NULL ALTER TABLE [InvoiceDetails] ADD [DiscountAmount] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('InvoiceDetails', 'AmountBeforeTaxForeign') IS NULL ALTER TABLE [InvoiceDetails] ADD [AmountBeforeTaxForeign] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('InvoiceDetails', 'TaxAmountForeign') IS NULL ALTER TABLE [InvoiceDetails] ADD [TaxAmountForeign] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('InvoiceDetails', 'TotalAmountForeign') IS NULL ALTER TABLE [InvoiceDetails] ADD [TotalAmountForeign] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('InvoiceDetails', 'AmountBeforeTaxVnd') IS NULL ALTER TABLE [InvoiceDetails] ADD [AmountBeforeTaxVnd] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('InvoiceDetails', 'TaxAmountVnd') IS NULL ALTER TABLE [InvoiceDetails] ADD [TaxAmountVnd] decimal(18,2) NOT NULL DEFAULT 0;
IF COL_LENGTH('InvoiceDetails', 'TotalAmountVnd') IS NULL ALTER TABLE [InvoiceDetails] ADD [TotalAmountVnd] decimal(18,2) NOT NULL DEFAULT 0;

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Invoices_TaxAccountId_IssueDate')
    CREATE NONCLUSTERED INDEX IX_Invoices_TaxAccountId_IssueDate ON [Invoices] ([TaxAccountId], [IssueDate]);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_InvoiceDetails_InvoiceId')
    CREATE NONCLUSTERED INDEX IX_InvoiceDetails_InvoiceId ON [InvoiceDetails] ([InvoiceId]);
";
                try { await context.Database.ExecuteSqlRawAsync(sql); } catch { }
            }
            else if (context.Database.IsSqlite())
            {
                var cols = new[]
                {
                    "ALTER TABLE Invoices ADD COLUMN TemplateCode TEXT NOT NULL DEFAULT '1';",
                    "ALTER TABLE Invoices ADD COLUMN SignedDate TEXT NULL;",
                    "ALTER TABLE Invoices ADD COLUMN BuyerCitizenId TEXT NULL;",
                    "ALTER TABLE Invoices ADD COLUMN SellerWebsite TEXT NULL;",
                    "ALTER TABLE Invoices ADD COLUMN Currency TEXT NOT NULL DEFAULT 'VND';",
                    "ALTER TABLE Invoices ADD COLUMN ExchangeRate REAL NOT NULL DEFAULT 1;",
                    "ALTER TABLE Invoices ADD COLUMN AmountBeforeTaxVnd REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE Invoices ADD COLUMN TaxAmountVnd REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE Invoices ADD COLUMN TotalAmountVnd REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE Invoices ADD COLUMN DiscountAmount REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE Invoices ADD COLUMN FeeAmount REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE Invoices ADD COLUMN PaymentMethod TEXT NULL;",
                    "ALTER TABLE Invoices ADD COLUMN InvoiceProperty TEXT NULL;",
                    "ALTER TABLE Invoices ADD COLUMN VerificationResult TEXT NULL;",
                    "ALTER TABLE Invoices ADD COLUMN VehicleNumber TEXT NULL;",
                    "ALTER TABLE Invoices ADD COLUMN ReplacedOrAdjustedNote TEXT NULL;",
                    "ALTER TABLE Invoices ADD COLUMN LookupCode TEXT NULL;",
                    "ALTER TABLE Invoices ADD COLUMN LookupUrl TEXT NULL;",
                    "ALTER TABLE InvoiceDetails ADD COLUMN DiscountRate REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE InvoiceDetails ADD COLUMN DiscountAmount REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE InvoiceDetails ADD COLUMN AmountBeforeTaxForeign REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE InvoiceDetails ADD COLUMN TaxAmountForeign REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE InvoiceDetails ADD COLUMN TotalAmountForeign REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE InvoiceDetails ADD COLUMN AmountBeforeTaxVnd REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE InvoiceDetails ADD COLUMN TaxAmountVnd REAL NOT NULL DEFAULT 0;",
                    "ALTER TABLE InvoiceDetails ADD COLUMN TotalAmountVnd REAL NOT NULL DEFAULT 0;",
                    "CREATE INDEX IF NOT EXISTS IX_Invoices_TaxAccountId_IssueDate ON Invoices (TaxAccountId, IssueDate);",
                    "CREATE INDEX IF NOT EXISTS IX_InvoiceDetails_InvoiceId ON InvoiceDetails (InvoiceId);"
                };
                foreach (var c in cols)
                {
                    try { await context.Database.ExecuteSqlRawAsync(c); } catch { }
                }
            }
            else
            {
                // PostgreSQL
                var pgCols = new[]
                {
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"TemplateCode\" varchar(20) NOT NULL DEFAULT '1';",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"SignedDate\" timestamp NULL;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"BuyerCitizenId\" varchar(50) NULL;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"SellerWebsite\" varchar(500) NULL;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"Currency\" varchar(20) NOT NULL DEFAULT 'VND';",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"ExchangeRate\" numeric(18,4) NOT NULL DEFAULT 1;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"AmountBeforeTaxVnd\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"TaxAmountVnd\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"TotalAmountVnd\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"DiscountAmount\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"FeeAmount\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"PaymentMethod\" varchar(100) NULL;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"InvoiceProperty\" varchar(100) NULL;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"VerificationResult\" varchar(200) NULL;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"VehicleNumber\" varchar(50) NULL;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"ReplacedOrAdjustedNote\" varchar(500) NULL;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"LookupCode\" varchar(100) NULL;",
                    "ALTER TABLE \"Invoices\" ADD COLUMN IF NOT EXISTS \"LookupUrl\" varchar(1000) NULL;",
                    "ALTER TABLE \"InvoiceDetails\" ADD COLUMN IF NOT EXISTS \"DiscountRate\" numeric(5,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"InvoiceDetails\" ADD COLUMN IF NOT EXISTS \"DiscountAmount\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"InvoiceDetails\" ADD COLUMN IF NOT EXISTS \"AmountBeforeTaxForeign\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"InvoiceDetails\" ADD COLUMN IF NOT EXISTS \"TaxAmountForeign\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"InvoiceDetails\" ADD COLUMN IF NOT EXISTS \"TotalAmountForeign\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"InvoiceDetails\" ADD COLUMN IF NOT EXISTS \"AmountBeforeTaxVnd\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"InvoiceDetails\" ADD COLUMN IF NOT EXISTS \"TaxAmountVnd\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "ALTER TABLE \"InvoiceDetails\" ADD COLUMN IF NOT EXISTS \"TotalAmountVnd\" numeric(18,2) NOT NULL DEFAULT 0;",
                    "CREATE INDEX IF NOT EXISTS \"IX_Invoices_TaxAccountId_IssueDate\" ON \"Invoices\" (\"TaxAccountId\", \"IssueDate\");",
                    "CREATE INDEX IF NOT EXISTS \"IX_InvoiceDetails_InvoiceId\" ON \"InvoiceDetails\" (\"InvoiceId\");"
                };
                foreach (var c in pgCols)
                {
                    try { await context.Database.ExecuteSqlRawAsync(c); } catch { }
                }
            }
        }

        private static async Task SeedSampleInvoicesAsync(ApplicationDbContext context, int taxAccountId, string buyerTaxCode, string buyerName)
        {
            var now = DateTime.Now;
            var random = new Random(taxAccountId);

            var sampleSellers = new[]
            {
                new { TaxCode = "0100109106", Name = "TẬP ĐOÀN CÔNG NGHIỆP - VIỄN THÔNG QUÂN ĐỘI (VIETTEL)", Address = "Lô D26 Khu đô thị mới Cầu Giấy, Yên Hòa, Cầu Giấy, Hà Nội", Provider = "Viettel" },
                new { TaxCode = "0101243150", Name = "CÔNG TY CỔ PHẦN MISA", Address = "Tầng 9, Tòa nhà Technosoft, Phố Duy Tân, Cầu Giấy, Hà Nội", Provider = "MISA" },
                new { TaxCode = "0106869738", Name = "TỔNG CÔNG TY DỊCH VỤ VIỄN THÔNG (VNPT-VINAPHONE)", Address = "Tòa nhà VNPT, 57 Huỳnh Thúc Kháng, Đống Đa, Hà Nội", Provider = "VNPT" },
                new { TaxCode = "0104128565", Name = "CÔNG TY TNHH HỆ THỐNG THÔNG TIN FPT (FPT IS)", Address = "Tòa nhà FPT, Phố Duy Tân, Dịch Vọng Hậu, Cầu Giấy, Hà Nội", Provider = "MISA" },
                new { TaxCode = "0100107624", Name = "TẬP ĐOÀN XĂNG DẦU VIỆT NAM (PETROLIMEX)", Address = "Số 1 Khâm Thiên, Phường Khâm Thiên, Quận Đống Đa, Hà Nội", Provider = "TCT" },
                new { TaxCode = "0100101683", Name = "CÔNG TY CỔ PHẦN VĂN PHÒNG PHẨM HỒNG HÀ", Address = "25 Lý Thường Kiệt, Phan Chu Trinh, Hoàn Kiếm, Hà Nội", Provider = "BKAV" },
                new { TaxCode = "0100108740", Name = "TỔNG CÔNG TY ĐIỆN LỰC TP HÀ NỘI (EVN HANOI)", Address = "Số 69 Đinh Tiên Hoàng, Phường Lý Thái Tổ, Quận Hoàn Kiếm, Hà Nội", Provider = "TCT" },
                new { TaxCode = "0300588569", Name = "TỔNG CÔNG TY CẤP NƯỚC SÀI GÒN - TNHH MTV (SAWACO)", Address = "Số 1 Công Trường Quốc Tế, Phường Võ Thị Sáu, Quận 3, TP Hồ Chí Minh", Provider = "VNPT" }
            };

            var sampleItems = new[]
            {
                new { Name = "Dịch vụ kênh truyền cáp quang Leased Line 100Mbps", Unit = "Tháng", Price = 8500000m, TaxRate = 10m },
                new { Name = "Gói phần mềm kế toán doanh nghiệp MISA SME Enterprise 2026", Unit = "Gói", Price = 15900000m, TaxRate = 10m },
                new { Name = "Dịch vụ chữ ký số Token VNPT-CA 3 năm", Unit = "Gói", Price = 2750000m, TaxRate = 10m },
                new { Name = "Máy chủ Dell PowerEdge R750xs Server 2x Intel Xeon", Unit = "Bộ", Price = 78500000m, TaxRate = 8m },
                new { Name = "Switch mạng Cisco Catalyst 9200L 24 Port PoE+", Unit = "Chiếc", Price = 22400000m, TaxRate = 8m },
                new { Name = "Xăng RON 95-III cung cấp xe công tác", Unit = "Lít", Price = 22850m, TaxRate = 10m },
                new { Name = "Giấy in A4 Double A 70gsm (5 ram/thùng)", Unit = "Thùng", Price = 380000m, TaxRate = 8m },
                new { Name = "Tiền điện sinh hoạt và sản xuất kỳ 08/2026", Unit = "kWh", Price = 2450m, TaxRate = 8m },
                new { Name = "Dịch vụ đào tạo và chuyển giao công nghệ phần mềm nội bộ", Unit = "Khóa", Price = 12000000m, TaxRate = -1m } // Không chịu thuế
            };

            var invoices = new List<Invoice>();

            // Sinh 20 hóa đơn mua vào với ngày lập rải từ tháng trước đến hôm nay
            for (int i = 1; i <= 20; i++)
            {
                var seller = sampleSellers[i % sampleSellers.Length];
                var daysAgo = (20 - i) * 2;
                var issueDate = now.AddDays(-daysAgo);

                bool isCashRegister = (i % 7 == 0);
                bool hasTaxCode = !isCashRegister && (i % 5 != 0); // 80% có mã CQT
                string symbolPrefix = isCashRegister ? "C25M" : (hasTaxCode ? "1C25T" : "2C25T");
                string symbol = $"{symbolPrefix}{((char)('A' + (i % 26)))}{((char)('A' + ((i + 3) % 26)))}";
                string invoiceNum = i.ToString().PadLeft(8, '0');

                string status = "Hóa đơn mới";
                if (i == 3) status = "Đã điều chỉnh";
                else if (i == 7) status = "Đã thay thế";
                else if (i == 15) status = "Đã bị hủy";

                var invoice = new Invoice
                {
                    TaxAccountId = taxAccountId,
                    InvoiceSymbol = symbol,
                    InvoiceNumber = invoiceNum,
                    IssueDate = issueDate,
                    SellerTaxCode = seller.TaxCode,
                    SellerName = seller.Name,
                    SellerAddress = seller.Address,
                    BuyerTaxCode = buyerTaxCode,
                    BuyerName = buyerName,
                    InvoiceType = "MuaVao",
                    HasTaxCode = hasTaxCode,
                    IsCashRegister = isCashRegister,
                    TaxAuthorityCode = hasTaxCode ? $"0036{random.Next(100000, 999999)}A0284DF{i:X2}" : null,
                    Status = status,
                    SourceProvider = seller.Provider,
                    ImportedAt = issueDate.AddHours(4),
                    IsReconciled = (i % 2 == 0),
                    ReconciledRefNo = (i % 2 == 0) ? $"PC-2026/08/{100 + i}" : null,
                    ReconciledAt = (i % 2 == 0) ? issueDate.AddDays(1) : null,
                    RiskLevel = (i == 12) ? "Warning" : "Normal",
                    RiskReason = (i == 12) ? "Chênh lệch tiền thuế 150đ so với tính toán hệ thống" : null
                };

                // Add 1 - 3 details
                int detailCount = 1 + (i % 3);
                decimal subtotal = 0;
                decimal taxTotal = 0;

                for (int d = 0; d < detailCount; d++)
                {
                    var item = sampleItems[(i + d) % sampleItems.Length];
                    decimal qty = (item.Unit == "Lít" || item.Unit == "kWh") ? random.Next(150, 800) : random.Next(1, 10);
                    decimal lineAmount = Math.Round(qty * item.Price, 2);
                    decimal rate = item.TaxRate;
                    decimal lineTax = rate > 0 ? Math.Round(lineAmount * (rate / 100m), 2) : 0;

                    subtotal += lineAmount;
                    taxTotal += lineTax;

                    invoice.Details.Add(new InvoiceDetail
                    {
                        LineNumber = d + 1,
                        ItemCode = $"SP-{i:D3}-{d + 1}",
                        ItemName = item.Name,
                        Unit = item.Unit,
                        Quantity = qty,
                        UnitPrice = item.Price,
                        AmountBeforeTax = lineAmount,
                        TaxRate = rate,
                        TaxAmount = lineTax,
                        TotalAmount = lineAmount + lineTax
                    });
                }

                invoice.AmountBeforeTax = subtotal;
                invoice.TaxAmount = taxTotal;
                invoice.TotalAmount = subtotal + taxTotal;

                invoices.Add(invoice);
            }

            // Sinh thêm 5 hóa đơn bán ra (để test tab Bán ra)
            for (int i = 1; i <= 5; i++)
            {
                var issueDate = now.AddDays(-i * 3);
                string symbol = $"1C25TKT";
                string invoiceNum = (500 + i).ToString().PadLeft(8, '0');

                var invoice = new Invoice
                {
                    TaxAccountId = taxAccountId,
                    InvoiceSymbol = symbol,
                    InvoiceNumber = invoiceNum,
                    IssueDate = issueDate,
                    SellerTaxCode = buyerTaxCode,
                    SellerName = buyerName,
                    BuyerTaxCode = "0109988776",
                    BuyerName = $"CÔNG TY ĐỐI TÁC THƯƠNG MẠI {i} - VIỆT NAM",
                    InvoiceType = "BanRa",
                    HasTaxCode = true,
                    TaxAuthorityCode = $"0036{random.Next(100000, 999999)}A0994DF{i:X2}",
                    Status = "Hóa đơn mới",
                    SourceProvider = "MISA",
                    ImportedAt = issueDate.AddHours(2),
                    AmountBeforeTax = 45000000m * i,
                    TaxAmount = 4500000m * i,
                    TotalAmount = 49500000m * i,
                    IsReconciled = true,
                    ReconciledRefNo = $"PT-2026/{i:D3}"
                };

                invoice.Details.Add(new InvoiceDetail
                {
                    LineNumber = 1,
                    ItemCode = "DV-OUT-01",
                    ItemName = "Cung cấp dịch vụ giải pháp phần mềm và quản trị hạ tầng kỳ " + i,
                    Unit = "Gói",
                    Quantity = 1,
                    UnitPrice = invoice.AmountBeforeTax,
                    AmountBeforeTax = invoice.AmountBeforeTax,
                    TaxRate = 10,
                    TaxAmount = invoice.TaxAmount,
                    TotalAmount = invoice.TotalAmount
                });

                invoices.Add(invoice);
            }

            context.Invoices.AddRange(invoices);

            // Log đồng bộ mẫu
            context.SyncLogs.Add(new SyncLog
            {
                TaxAccountId = taxAccountId,
                SyncedAt = DateTime.Now.AddMinutes(-35),
                NewInvoiceCount = 3,
                Status = "Thành công",
                SyncType = "Thư mục tự động",
                ErrorMessage = null
            });

            await context.SaveChangesAsync();
        }

        public static async Task RepairExistingInvoicesAsync(ApplicationDbContext context)
        {
            try
            {
                var parser = new StandardTctParser();
                var invoices = await context.Invoices
                    .Include(i => i.Details)
                    .Include(i => i.Files)
                    .ToListAsync();

                int repairedCount = 0;
                string storageRoot = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "RawFiles");

                // Quét và lập chỉ mục toàn bộ tệp XML trên đĩa (App_Data/RawFiles) để đối soát chuẩn xác
                var xmlIndex = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                if (Directory.Exists(storageRoot))
                {
                    var allXmlFiles = Directory.GetFiles(storageRoot, "*.xml", SearchOption.AllDirectories);
                    foreach (var xf in allXmlFiles)
                    {
                        try
                        {
                            using var sr = new StreamReader(File.OpenRead(xf), System.Text.Encoding.UTF8, true, 4096);
                            var head = sr.ReadToEnd();
                            int ttIdx = head.IndexOf("<TTChung", StringComparison.OrdinalIgnoreCase);
                            if (ttIdx >= 0)
                            {
                                string ExtractTag(string text, string tag)
                                {
                                    int s = text.IndexOf("<" + tag + ">", StringComparison.OrdinalIgnoreCase);
                                    if (s < 0) return "";
                                    s += tag.Length + 2;
                                    int e = text.IndexOf("</" + tag + ">", s, StringComparison.OrdinalIgnoreCase);
                                    return e > s ? text.Substring(s, e - s).Trim() : "";
                                }

                                string symbol = ExtractTag(head, "KHHDon").TrimStart('1').ToUpper();
                                string num = ExtractTag(head, "SHDon");
                                string normNum = long.TryParse(num, out var ln) ? ln.ToString() : num.TrimStart('0');

                                int nbanIdx = head.IndexOf("<NBan", StringComparison.OrdinalIgnoreCase);
                                string nbanMst = "";
                                if (nbanIdx >= 0)
                                {
                                    int nbanEnd = head.IndexOf("</NBan>", nbanIdx, StringComparison.OrdinalIgnoreCase);
                                    if (nbanEnd > nbanIdx)
                                    {
                                        var nbanBlock = head.Substring(nbanIdx, nbanEnd - nbanIdx);
                                        nbanMst = ExtractTag(nbanBlock, "MST");
                                    }
                                }

                                if (!string.IsNullOrEmpty(symbol) && !string.IsNullOrEmpty(normNum))
                                {
                                    xmlIndex[$"{symbol}_{normNum}"] = xf;
                                    if (!string.IsNullOrEmpty(nbanMst))
                                    {
                                        xmlIndex[$"{nbanMst}_{symbol}_{normNum}"] = xf;
                                        xmlIndex[$"{nbanMst}_{normNum}"] = xf;
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                }

                foreach (var inv in invoices)
                {
                    bool modified = false;
                    bool isPlaceholder = !inv.Details.Any() ||
                        inv.Details.All(d => d.ItemName.StartsWith("Hàng hóa") || d.Unit == "Lô/Gói" || d.Unit == "Lần") ||
                        inv.Details.Any(d => d.TaxAmount == 0 && d.TaxRate > 0);

                    string? xmlPath = null;
                    if (!string.IsNullOrEmpty(inv.RawXmlPath) && File.Exists(inv.RawXmlPath))
                    {
                        xmlPath = inv.RawXmlPath;
                    }

                    if (xmlPath == null)
                    {
                        var xmlFile = inv.Files.FirstOrDefault(f => string.Equals(f.FileExtension, ".xml", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(f.FilePath) && File.Exists(f.FilePath));
                        if (xmlFile != null)
                        {
                            xmlPath = xmlFile.FilePath;
                        }
                    }

                    if (xmlPath == null)
                    {
                        var normNum = long.TryParse(inv.InvoiceNumber, out var n) ? n.ToString() : (inv.InvoiceNumber ?? "").TrimStart('0');
                        var cleanSymbol = (inv.InvoiceSymbol ?? "").TrimStart('1').ToUpper();
                        var sellerMst = (inv.SellerTaxCode ?? "").Trim();

                        if (!string.IsNullOrEmpty(sellerMst) && !string.IsNullOrEmpty(cleanSymbol) && xmlIndex.TryGetValue($"{sellerMst}_{cleanSymbol}_{normNum}", out var p1))
                        {
                            xmlPath = p1;
                        }
                        else if (!string.IsNullOrEmpty(cleanSymbol) && xmlIndex.TryGetValue($"{cleanSymbol}_{normNum}", out var p2))
                        {
                            xmlPath = p2;
                        }
                        else if (!string.IsNullOrEmpty(sellerMst) && xmlIndex.TryGetValue($"{sellerMst}_{normNum}", out var p3))
                        {
                            xmlPath = p3;
                        }
                    }

                    if (xmlPath != null && File.Exists(xmlPath))
                    {
                        try
                        {
                            using var fs = File.OpenRead(xmlPath);
                            var parsed = await parser.ParseAsync(fs, Path.GetFileName(xmlPath));
                            if (parsed.Success)
                            {
                                // 1. Khắc phục triệt để lỗi ngày lập lùi 1 ngày so với thực tế
                                if (parsed.IssueDate > DateTime.MinValue && (inv.IssueDate.Date != parsed.IssueDate.Date || inv.IssueDate != parsed.IssueDate))
                                {
                                    inv.IssueDate = parsed.IssueDate;
                                    modified = true;
                                }

                                // 2. Khắc phục triệt để lỗi tên hàng hóa và đơn vị tính: load chính xác từ XML gốc
                                if (parsed.Details.Any() && (isPlaceholder || inv.Details.Count != parsed.Details.Count))
                                {
                                    inv.Details.Clear();
                                    foreach (var d in parsed.Details)
                                    {
                                        var taxAmt = d.TaxAmount > 0 ? d.TaxAmount : (d.TaxRate > 0 ? Math.Round(d.AmountBeforeTax * d.TaxRate / 100m, 0) : 0);
                                        inv.Details.Add(new InvoiceDetail
                                        {
                                            LineNumber = d.LineNumber,
                                            ItemCode = d.ItemCode,
                                            ItemName = d.ItemName,
                                            Unit = d.Unit,
                                            Quantity = d.Quantity,
                                            UnitPrice = d.UnitPrice,
                                            DiscountRate = d.DiscountRate,
                                            DiscountAmount = d.DiscountAmount,
                                            AmountBeforeTax = d.AmountBeforeTax,
                                            TaxRate = d.TaxRate,
                                            TaxAmount = taxAmt,
                                            TotalAmount = d.AmountBeforeTax + taxAmt,
                                            AmountBeforeTaxForeign = d.AmountBeforeTaxForeign,
                                            TaxAmountForeign = d.TaxAmountForeign,
                                            TotalAmountForeign = d.TotalAmountForeign,
                                            AmountBeforeTaxVnd = d.AmountBeforeTaxVnd,
                                            TaxAmountVnd = d.TaxAmountVnd,
                                            TotalAmountVnd = d.TotalAmountVnd
                                        });
                                    }
                                    inv.SourceProvider = "TCT-Standard";
                                    modified = true;
                                }
                                else if (inv.Details.Any(d => d.TaxAmount == 0 && d.TaxRate > 0))
                                {
                                    foreach (var d in inv.Details.Where(d => d.TaxAmount == 0 && d.TaxRate > 0))
                                    {
                                        d.TaxAmount = Math.Round(d.AmountBeforeTax * d.TaxRate / 100m, 0);
                                        d.TotalAmount = d.AmountBeforeTax + d.TaxAmount;
                                        d.AmountBeforeTaxForeign = d.AmountBeforeTax;
                                        d.TaxAmountForeign = d.TaxAmount;
                                        d.TotalAmountForeign = d.TotalAmount;
                                        d.AmountBeforeTaxVnd = d.AmountBeforeTax;
                                        d.TaxAmountVnd = d.TaxAmount;
                                        d.TotalAmountVnd = d.TotalAmount;
                                    }
                                    modified = true;
                                }

                                // Bổ sung các thông tin mở rộng chuẩn xác từ XML gốc
                                if (!string.IsNullOrEmpty(parsed.TemplateCode)) inv.TemplateCode = parsed.TemplateCode;
                                if (parsed.SignedDate.HasValue) inv.SignedDate = parsed.SignedDate;
                                if (!string.IsNullOrEmpty(parsed.Currency)) inv.Currency = parsed.Currency;
                                if (parsed.ExchangeRate > 0) inv.ExchangeRate = parsed.ExchangeRate;
                                if (!string.IsNullOrEmpty(parsed.PaymentMethod)) inv.PaymentMethod = parsed.PaymentMethod;
                                if (!string.IsNullOrEmpty(parsed.InvoiceProperty)) inv.InvoiceProperty = parsed.InvoiceProperty;
                                if (!string.IsNullOrEmpty(parsed.VerificationResult)) inv.VerificationResult = parsed.VerificationResult;
                                if (!string.IsNullOrEmpty(parsed.BuyerCitizenId)) inv.BuyerCitizenId = parsed.BuyerCitizenId;
                                if (!string.IsNullOrEmpty(parsed.SellerWebsite)) inv.SellerWebsite = parsed.SellerWebsite;
                                if (!string.IsNullOrEmpty(parsed.VehicleNumber)) inv.VehicleNumber = parsed.VehicleNumber;
                                if (!string.IsNullOrEmpty(parsed.ReplacedOrAdjustedNote)) inv.ReplacedOrAdjustedNote = parsed.ReplacedOrAdjustedNote;
                                if (!string.IsNullOrEmpty(parsed.LookupCode)) inv.LookupCode = parsed.LookupCode;
                                if (!string.IsNullOrEmpty(parsed.LookupUrl)) inv.LookupUrl = parsed.LookupUrl;
                                inv.DiscountAmount = parsed.DiscountAmount;
                                inv.FeeAmount = parsed.FeeAmount;
                                inv.AmountBeforeTaxVnd = parsed.AmountBeforeTaxVnd;
                                inv.TaxAmountVnd = parsed.TaxAmountVnd;
                                inv.TotalAmountVnd = parsed.TotalAmountVnd;
                                modified = true;

                                if (!string.IsNullOrWhiteSpace(parsed.SellerAddress) && string.IsNullOrWhiteSpace(inv.SellerAddress))
                                {
                                    inv.SellerAddress = parsed.SellerAddress;
                                    modified = true;
                                }

                                if (!string.IsNullOrWhiteSpace(parsed.BuyerAddress) && string.IsNullOrWhiteSpace(inv.BuyerAddress))
                                {
                                    inv.BuyerAddress = parsed.BuyerAddress;
                                    modified = true;
                                }

                                if (string.IsNullOrEmpty(inv.RawXmlPath) || !File.Exists(inv.RawXmlPath))
                                {
                                    inv.RawXmlPath = xmlPath;
                                    modified = true;
                                }

                                if (!inv.Files.Any(f => f.FilePath == xmlPath))
                                {
                                    inv.Files.Add(new InvoiceFile
                                    {
                                        InvoiceId = inv.Id,
                                        TaxAccountId = inv.TaxAccountId,
                                        OriginalFileName = Path.GetFileName(xmlPath),
                                        StoredFileName = Path.GetFileName(xmlPath),
                                        FilePath = xmlPath,
                                        FileExtension = ".xml",
                                        FileSizeBytes = new FileInfo(xmlPath).Length,
                                        ContentType = "application/xml",
                                        Source = "AutoScan"
                                    });
                                    modified = true;
                                }
                            }
                        }
                        catch { }
                    }
                    else
                    {
                        // Trường hợp không có file XML gốc: chuẩn hóa các sai lệch phổ biến
                        if (inv.IssueDate.Hour >= 17)
                        {
                            inv.IssueDate = inv.IssueDate.Date.AddDays(1);
                            modified = true;
                        }

                        // Grab: mã số thuế 0301452948
                        if (inv.SellerTaxCode == "0301452948")
                        {
                            foreach (var d in inv.Details)
                            {
                                if (d.ItemName.StartsWith("Hàng hóa") || string.IsNullOrEmpty(d.ItemName))
                                {
                                    d.ItemName = "Cước dịch vụ vận chuyển Grab";
                                    d.Unit = "Chuyến";
                                    modified = true;
                                }
                            }
                        }

                        foreach (var d in inv.Details)
                        {
                            if (d.Unit == "Lô/Gói" || d.Unit == "Lần")
                            {
                                d.Unit = "Dịch vụ";
                                modified = true;
                            }
                        }
                    }

                    // Đảm bảo các trường mở rộng luôn có giá trị chuẩn chỉnh
                    if (string.IsNullOrEmpty(inv.TemplateCode)) { inv.TemplateCode = inv.InvoiceSymbol?.Length >= 7 && char.IsDigit(inv.InvoiceSymbol[0]) ? inv.InvoiceSymbol[0].ToString() : "1"; modified = true; }
                    if (!inv.SignedDate.HasValue) { inv.SignedDate = inv.IssueDate; modified = true; }
                    if (string.IsNullOrEmpty(inv.Currency)) { inv.Currency = "VND"; modified = true; }
                    if (inv.ExchangeRate <= 0) { inv.ExchangeRate = 1; modified = true; }
                    if (string.IsNullOrEmpty(inv.PaymentMethod)) { inv.PaymentMethod = "TM/CK"; modified = true; }
                    if (string.IsNullOrEmpty(inv.InvoiceProperty)) { inv.InvoiceProperty = "Hàng hoá/dịch vụ"; modified = true; }
                    if (string.IsNullOrEmpty(inv.VerificationResult)) { inv.VerificationResult = inv.HasTaxCode ? "Đã cấp mã hoá đơn" : "CQT đã tiếp nhận"; modified = true; }
                    if (inv.TotalAmountVnd == 0)
                    {
                        var rate = inv.ExchangeRate > 0 ? inv.ExchangeRate : 1;
                        inv.AmountBeforeTaxVnd = Math.Round(inv.AmountBeforeTax * rate, 0);
                        inv.TaxAmountVnd = Math.Round(inv.TaxAmount * rate, 0);
                        inv.TotalAmountVnd = Math.Round(inv.TotalAmount * rate, 0);
                        modified = true;
                    }
                    if (string.IsNullOrEmpty(inv.LookupUrl))
                    {
                        inv.LookupUrl = StandardTctParser.ResolveLookupUrl(null, inv.SellerTaxCode, inv.SellerWebsite, null);
                        modified = true;
                    }
                    if (string.IsNullOrEmpty(inv.LookupCode))
                    {
                        inv.LookupCode = !string.IsNullOrWhiteSpace(inv.TaxAuthorityCode) ? inv.TaxAuthorityCode : inv.InvoiceNumber;
                        modified = true;
                    }
                    foreach (var d in inv.Details)
                    {
                        if (d.TotalAmountVnd == 0)
                        {
                            var rate = inv.ExchangeRate > 0 ? inv.ExchangeRate : 1;
                            d.AmountBeforeTaxForeign = d.AmountBeforeTax;
                            d.TaxAmountForeign = d.TaxAmount;
                            d.TotalAmountForeign = d.TotalAmount;
                            d.AmountBeforeTaxVnd = Math.Round(d.AmountBeforeTax * rate, 0);
                            d.TaxAmountVnd = Math.Round(d.TaxAmount * rate, 0);
                            d.TotalAmountVnd = Math.Round(d.TotalAmount * rate, 0);
                            modified = true;
                        }
                    }

                    if (modified) repairedCount++;
                }

                if (repairedCount > 0)
                {
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi tự động chuẩn hóa hóa đơn: {ex.Message}");
            }
        }

        private static async Task EnsureHouseholdTablesAsync(ApplicationDbContext context)
        {
            try
            {
                if (context.Database.IsSqlServer())
                {
                    var sql = @"
IF OBJECT_ID('HouseholdTaxRuleConfigs', 'U') IS NULL
CREATE TABLE [HouseholdTaxRuleConfigs] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [GroupCode] nvarchar(30) NOT NULL,
    [GroupName] nvarchar(150) NOT NULL,
    [ThresholdFrom] decimal(18,2) NOT NULL DEFAULT 0,
    [ThresholdTo] decimal(18,2) NULL,
    [MethodCode] nvarchar(50) NOT NULL,
    [MethodName] nvarchar(255) NOT NULL,
    [VatFormulaDescription] nvarchar(255) NULL,
    [PitFormulaDescription] nvarchar(255) NULL,
    [PitRate] decimal(5,2) NOT NULL DEFAULT 0,
    [EffectiveFrom] datetime2 NOT NULL DEFAULT '2022-01-01',
    [EffectiveTo] datetime2 NULL,
    [LegalBasis] nvarchar(255) NULL,
    [IsActive] bit NOT NULL DEFAULT 1,
    [DisplayOrder] int NOT NULL DEFAULT 0
);

IF OBJECT_ID('IndustryRateConfigs', 'U') IS NULL
CREATE TABLE [IndustryRateConfigs] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [IndustryCode] nvarchar(50) NOT NULL,
    [IndustryName] nvarchar(255) NOT NULL,
    [VatRate] decimal(5,2) NOT NULL DEFAULT 0,
    [PitRate] decimal(5,2) NOT NULL DEFAULT 0,
    [Description] nvarchar(500) NULL,
    [EffectiveFrom] datetime2 NOT NULL DEFAULT '2021-08-01',
    [EffectiveTo] datetime2 NULL,
    [LegalBasis] nvarchar(255) NULL,
    [IsActive] bit NOT NULL DEFAULT 1,
    [DisplayOrder] int NOT NULL DEFAULT 0
);

IF OBJECT_ID('LedgerAssignmentConfigs', 'U') IS NULL
CREATE TABLE [LedgerAssignmentConfigs] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [TargetGroupOrMethod] nvarchar(30) NOT NULL,
    [LedgerCode] nvarchar(30) NOT NULL,
    [LedgerName] nvarchar(255) NOT NULL,
    [Purpose] nvarchar(500) NULL,
    [LegalBasis] nvarchar(255) NULL,
    [IsMandatory] bit NOT NULL DEFAULT 1,
    [DisplayOrder] int NOT NULL DEFAULT 0
);

IF OBJECT_ID('HouseholdBusinessProfiles', 'U') IS NULL
CREATE TABLE [HouseholdBusinessProfiles] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [TaxAccountId] int NOT NULL,
    [OwnerName] nvarchar(150) NOT NULL,
    [IdNumber] nvarchar(20) NOT NULL,
    [BusinessStartDate] datetime2 NULL,
    [TaxAuthority] nvarchar(255) NULL,
    [EstimatedAnnualRevenue] decimal(18,2) NOT NULL DEFAULT 0,
    [PreviousYearRevenue] decimal(18,2) NOT NULL DEFAULT 0,
    [SelectedGroup] nvarchar(30) NOT NULL DEFAULT 'Nhom2',
    [SelectedMethod] nvarchar(50) NOT NULL DEFAULT 'PP1_TyLe',
    [HasOtherTaxes] bit NOT NULL DEFAULT 0,
    [TaxDeclarationPeriod] nvarchar(30) NOT NULL DEFAULT 'Quarter',
    [TaxDeclarationForm] nvarchar(50) NOT NULL DEFAULT '01/CNKD',
    [MethodStabilityYears] int NOT NULL DEFAULT 2,
    [MethodEffectiveFrom] datetime2 NOT NULL DEFAULT GETDATE(),
    [Notes] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdBusinessProfiles_TaxAccounts] FOREIGN KEY ([TaxAccountId]) REFERENCES [TaxAccounts]([Id]) ON DELETE CASCADE
);

IF OBJECT_ID('HouseholdBusinessIndustries', 'U') IS NULL
CREATE TABLE [HouseholdBusinessIndustries] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [IndustryCode] nvarchar(50) NOT NULL,
    [IndustryName] nvarchar(255) NOT NULL,
    [VatRate] decimal(5,2) NOT NULL DEFAULT 0,
    [PitRate] decimal(5,2) NOT NULL DEFAULT 0,
    [RevenuePercentageEstimate] decimal(5,2) NULL,
    CONSTRAINT [FK_HouseholdBusinessIndustries_HouseholdBusinessProfiles] FOREIGN KEY ([HouseholdProfileId]) REFERENCES [HouseholdBusinessProfiles]([Id]) ON DELETE CASCADE
);

IF OBJECT_ID('HouseholdGroupChangeLogs', 'U') IS NULL
CREATE TABLE [HouseholdGroupChangeLogs] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [FromGroup] nvarchar(30) NOT NULL,
    [ToGroup] nvarchar(30) NOT NULL,
    [FromMethod] nvarchar(50) NULL,
    [ToMethod] nvarchar(50) NULL,
    [EffectiveDate] datetime2 NOT NULL DEFAULT GETDATE(),
    [Reason] nvarchar(500) NULL,
    [ChangedBy] nvarchar(100) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdGroupChangeLogs_HouseholdBusinessProfiles] FOREIGN KEY ([HouseholdProfileId]) REFERENCES [HouseholdBusinessProfiles]([Id]) ON DELETE CASCADE
);

-- Mở rộng các bảng cho MASTER SPECIFICATION 2026 (TT 152/2025/TT-BTC)
IF COL_LENGTH('HouseholdBusinessProfiles', 'BusinessStatus') IS NULL
    ALTER TABLE [HouseholdBusinessProfiles] ADD [BusinessStatus] nvarchar(30) NOT NULL DEFAULT 'Active';
IF COL_LENGTH('HouseholdBusinessProfiles', 'HasECommerce') IS NULL
    ALTER TABLE [HouseholdBusinessProfiles] ADD [HasECommerce] bit NOT NULL DEFAULT 0;
IF COL_LENGTH('HouseholdBusinessProfiles', 'HasThirdPartyWithholding') IS NULL
    ALTER TABLE [HouseholdBusinessProfiles] ADD [HasThirdPartyWithholding] bit NOT NULL DEFAULT 0;
IF COL_LENGTH('HouseholdBusinessProfiles', 'DeductionThresholdAnnual') IS NULL
    ALTER TABLE [HouseholdBusinessProfiles] ADD [DeductionThresholdAnnual] decimal(18,2) NOT NULL DEFAULT 500000000;

IF OBJECT_ID('HouseholdLocations', 'U') IS NULL
CREATE TABLE [HouseholdLocations] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [LocationCode] nvarchar(50) NOT NULL,
    [LocationName] nvarchar(255) NOT NULL,
    [Address] nvarchar(255) NOT NULL,
    [ProvinceCity] nvarchar(100) NULL,
    [District] nvarchar(100) NULL,
    [Ward] nvarchar(100) NULL,
    [HeadPersonName] nvarchar(150) NULL,
    [PhoneNumber] nvarchar(30) NULL,
    [IsPrimary] bit NOT NULL DEFAULT 0,
    [IsActive] bit NOT NULL DEFAULT 1,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdLocations_HouseholdBusinessProfiles] FOREIGN KEY ([HouseholdProfileId]) REFERENCES [HouseholdBusinessProfiles]([Id]) ON DELETE CASCADE
);

IF OBJECT_ID('HouseholdRevenueChannels', 'U') IS NULL
CREATE TABLE [HouseholdRevenueChannels] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [LocationId] int NULL,
    [ChannelType] nvarchar(50) NOT NULL,
    [ChannelName] nvarchar(255) NOT NULL,
    [AccountNumberOrShopId] nvarchar(100) NULL,
    [IsActive] bit NOT NULL DEFAULT 1,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdRevenueChannels_HouseholdBusinessProfiles] FOREIGN KEY ([HouseholdProfileId]) REFERENCES [HouseholdBusinessProfiles]([Id]) ON DELETE CASCADE
);

IF OBJECT_ID('HouseholdRevenueEntries', 'U') IS NULL
CREATE TABLE [HouseholdRevenueEntries] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [LocationId] int NULL,
    [ChannelId] int NULL,
    [TransactionDate] datetime2 NOT NULL,
    [DocumentNo] nvarchar(100) NOT NULL,
    [DocumentType] nvarchar(50) NOT NULL,
    [IndustryCode] nvarchar(50) NOT NULL,
    [CustomerName] nvarchar(255) NULL,
    [CustomerTaxCode] nvarchar(20) NULL,
    [GrossRevenue] decimal(18,2) NOT NULL DEFAULT 0,
    [DeductionAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [TaxableRevenue] decimal(18,2) NOT NULL DEFAULT 0,
    [VatRate] decimal(5,2) NOT NULL DEFAULT 0,
    [VatAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [PitRate] decimal(5,2) NOT NULL DEFAULT 0,
    [PitAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [IsFromInvoice] bit NOT NULL DEFAULT 0,
    [InvoiceId] int NULL,
    [DeduplicationHash] nvarchar(64) NULL,
    [IsThirdPartyWithheld] bit NOT NULL DEFAULT 0,
    [WithholdingPartnerName] nvarchar(255) NULL,
    [WithholdingPartnerTaxCode] nvarchar(20) NULL,
    [WithheldVatAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [WithheldPitAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [Note] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdRevenueEntries_HouseholdBusinessProfiles] FOREIGN KEY ([HouseholdProfileId]) REFERENCES [HouseholdBusinessProfiles]([Id]) ON DELETE CASCADE
);

IF OBJECT_ID('HouseholdExpenseItems', 'U') IS NULL
CREATE TABLE [HouseholdExpenseItems] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [LocationId] int NULL,
    [ExpenseDate] datetime2 NOT NULL,
    [ExpenseCategory] nvarchar(50) NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    [Amount] decimal(18,2) NOT NULL DEFAULT 0,
    [VatAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [PaymentMethod] nvarchar(50) NOT NULL DEFAULT 'BankTransfer',
    [HasNonCashPaymentProof] bit NOT NULL DEFAULT 1,
    [InvoiceSymbol] nvarchar(20) NULL,
    [InvoiceNumber] nvarchar(20) NULL,
    [InvoiceIssueDate] datetime2 NULL,
    [SellerTaxCode] nvarchar(20) NULL,
    [SellerName] nvarchar(255) NULL,
    [VerificationStatus] nvarchar(50) NOT NULL DEFAULT 'PendingVerification',
    [UnqualifiedReason] nvarchar(500) NULL,
    [ReviewerNote] nvarchar(500) NULL,
    [ReviewedBy] nvarchar(100) NULL,
    [ReviewedAt] datetime2 NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdExpenseItems_HouseholdBusinessProfiles] FOREIGN KEY ([HouseholdProfileId]) REFERENCES [HouseholdBusinessProfiles]([Id]) ON DELETE CASCADE
);

IF OBJECT_ID('HouseholdInventoryItems', 'U') IS NULL
CREATE TABLE [HouseholdInventoryItems] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [ItemCode] nvarchar(50) NOT NULL,
    [ItemName] nvarchar(255) NOT NULL,
    [Unit] nvarchar(50) NULL,
    [Category] nvarchar(50) NULL,
    [OpeningQuantity] decimal(18,4) NOT NULL DEFAULT 0,
    [OpeningValue] decimal(18,2) NOT NULL DEFAULT 0,
    [CurrentQuantity] decimal(18,4) NOT NULL DEFAULT 0,
    [CurrentValue] decimal(18,2) NOT NULL DEFAULT 0,
    [IsActive] bit NOT NULL DEFAULT 1,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdInventoryItems_HouseholdBusinessProfiles] FOREIGN KEY ([HouseholdProfileId]) REFERENCES [HouseholdBusinessProfiles]([Id]) ON DELETE CASCADE
);

IF OBJECT_ID('HouseholdInventoryTransactions', 'U') IS NULL
CREATE TABLE [HouseholdInventoryTransactions] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [InventoryItemId] int NOT NULL,
    [LocationId] int NULL,
    [TransactionDate] datetime2 NOT NULL,
    [TransactionType] nvarchar(50) NOT NULL,
    [DocumentNo] nvarchar(100) NOT NULL,
    [Quantity] decimal(18,4) NOT NULL DEFAULT 0,
    [UnitPrice] decimal(18,2) NOT NULL DEFAULT 0,
    [TotalAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [Note] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdInventoryTransactions_HouseholdInventoryItems] FOREIGN KEY ([InventoryItemId]) REFERENCES [HouseholdInventoryItems]([Id]) ON DELETE CASCADE
);

IF OBJECT_ID('HouseholdLedgerEntries', 'U') IS NULL
CREATE TABLE [HouseholdLedgerEntries] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [LocationId] int NULL,
    [LedgerCode] nvarchar(20) NOT NULL,
    [TransactionDate] datetime2 NOT NULL,
    [DocumentNo] nvarchar(100) NOT NULL,
    [DocumentDate] datetime2 NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    [IndustryCode] nvarchar(50) NULL,
    [RevenueAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [ExpenseAmount] decimal(18,2) NOT NULL DEFAULT 0,
    [CashIn] decimal(18,2) NOT NULL DEFAULT 0,
    [CashOut] decimal(18,2) NOT NULL DEFAULT 0,
    [BankIn] decimal(18,2) NOT NULL DEFAULT 0,
    [BankOut] decimal(18,2) NOT NULL DEFAULT 0,
    [TaxPayable] decimal(18,2) NOT NULL DEFAULT 0,
    [TaxPaid] decimal(18,2) NOT NULL DEFAULT 0,
    [TaxType] nvarchar(30) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdLedgerEntries_HouseholdBusinessProfiles] FOREIGN KEY ([HouseholdProfileId]) REFERENCES [HouseholdBusinessProfiles]([Id]) ON DELETE CASCADE
);

IF OBJECT_ID('HouseholdTaxDeclarations', 'U') IS NULL
CREATE TABLE [HouseholdTaxDeclarations] (
    [Id] int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HouseholdProfileId] int NOT NULL,
    [DeclarationForm] nvarchar(50) NOT NULL,
    [TaxPeriodType] nvarchar(30) NOT NULL,
    [TaxPeriod] nvarchar(30) NOT NULL,
    [Year] int NOT NULL DEFAULT 2026,
    [IsFirstSubmission] bit NOT NULL DEFAULT 1,
    [AdditionalTimes] int NOT NULL DEFAULT 0,
    [FormVersion] nvarchar(50) NULL,
    [RuleSetVersion] nvarchar(50) NULL,
    [TotalGrossRevenue] decimal(18,2) NOT NULL DEFAULT 0,
    [TotalTaxableRevenue] decimal(18,2) NOT NULL DEFAULT 0,
    [TotalVatPayable] decimal(18,2) NOT NULL DEFAULT 0,
    [TotalPitPayable] decimal(18,2) NOT NULL DEFAULT 0,
    [TotalWithheldTax] decimal(18,2) NOT NULL DEFAULT 0,
    [RemainingVatToPay] decimal(18,2) NOT NULL DEFAULT 0,
    [RemainingPitToPay] decimal(18,2) NOT NULL DEFAULT 0,
    [Status] nvarchar(50) NOT NULL DEFAULT 'Draft',
    [XmlPayload] nvarchar(max) NULL,
    [SubmissionReferenceCode] nvarchar(100) NULL,
    [SubmissionDate] datetime2 NULL,
    [SubmissionResponse] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [FK_HouseholdTaxDeclarations_HouseholdBusinessProfiles] FOREIGN KEY ([HouseholdProfileId]) REFERENCES [HouseholdBusinessProfiles]([Id]) ON DELETE CASCADE
);
";
                    await context.Database.ExecuteSqlRawAsync(sql);
                }
                else if (context.Database.IsSqlite())
                {
                    // SQLite: EnsureCreated đã tự tạo nếu dùng model, hoặc execute DDL nếu chưa có
                    var sqliteSql = @"
CREATE TABLE IF NOT EXISTS HouseholdTaxRuleConfigs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    GroupCode TEXT NOT NULL,
    GroupName TEXT NOT NULL,
    ThresholdFrom NUMERIC NOT NULL DEFAULT 0,
    ThresholdTo NUMERIC NULL,
    MethodCode TEXT NOT NULL,
    MethodName TEXT NOT NULL,
    VatFormulaDescription TEXT NULL,
    PitFormulaDescription TEXT NULL,
    PitRate NUMERIC NOT NULL DEFAULT 0,
    EffectiveFrom TEXT NOT NULL,
    EffectiveTo TEXT NULL,
    LegalBasis TEXT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    DisplayOrder INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS IndustryRateConfigs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IndustryCode TEXT NOT NULL,
    IndustryName TEXT NOT NULL,
    VatRate NUMERIC NOT NULL DEFAULT 0,
    PitRate NUMERIC NOT NULL DEFAULT 0,
    Description TEXT NULL,
    EffectiveFrom TEXT NOT NULL,
    EffectiveTo TEXT NULL,
    LegalBasis TEXT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    DisplayOrder INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS LedgerAssignmentConfigs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TargetGroupOrMethod TEXT NOT NULL,
    LedgerCode TEXT NOT NULL,
    LedgerName TEXT NOT NULL,
    Purpose TEXT NULL,
    LegalBasis TEXT NULL,
    IsMandatory INTEGER NOT NULL DEFAULT 1,
    DisplayOrder INTEGER NOT NULL DEFAULT 0
);

CREATE TABLE IF NOT EXISTS HouseholdBusinessProfiles (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    TaxAccountId INTEGER NOT NULL,
    OwnerName TEXT NOT NULL,
    IdNumber TEXT NOT NULL,
    BusinessStartDate TEXT NULL,
    TaxAuthority TEXT NULL,
    EstimatedAnnualRevenue NUMERIC NOT NULL DEFAULT 0,
    PreviousYearRevenue NUMERIC NOT NULL DEFAULT 0,
    SelectedGroup TEXT NOT NULL DEFAULT 'Nhom2',
    SelectedMethod TEXT NOT NULL DEFAULT 'PP1_TyLe',
    HasOtherTaxes INTEGER NOT NULL DEFAULT 0,
    TaxDeclarationPeriod TEXT NOT NULL DEFAULT 'Quarter',
    TaxDeclarationForm TEXT NOT NULL DEFAULT '01/CNKD',
    MethodStabilityYears INTEGER NOT NULL DEFAULT 2,
    MethodEffectiveFrom TEXT NOT NULL,
    Notes TEXT NULL,
    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NOT NULL,
    FOREIGN KEY (TaxAccountId) REFERENCES TaxAccounts(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdBusinessIndustries (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    IndustryCode TEXT NOT NULL,
    IndustryName TEXT NOT NULL,
    VatRate NUMERIC NOT NULL DEFAULT 0,
    PitRate NUMERIC NOT NULL DEFAULT 0,
    RevenuePercentageEstimate NUMERIC NULL,
    FOREIGN KEY (HouseholdProfileId) REFERENCES HouseholdBusinessProfiles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdGroupChangeLogs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    FromGroup TEXT NOT NULL,
    ToGroup TEXT NOT NULL,
    FromMethod TEXT NULL,
    ToMethod TEXT NULL,
    EffectiveDate TEXT NOT NULL,
    Reason TEXT NULL,
    ChangedBy TEXT NULL,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (HouseholdProfileId) REFERENCES HouseholdBusinessProfiles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdLocations (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    LocationCode TEXT NOT NULL,
    LocationName TEXT NOT NULL,
    Address TEXT NOT NULL,
    ProvinceCity TEXT NULL,
    District TEXT NULL,
    Ward TEXT NULL,
    HeadPersonName TEXT NULL,
    PhoneNumber TEXT NULL,
    IsPrimary INTEGER NOT NULL DEFAULT 0,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (HouseholdProfileId) REFERENCES HouseholdBusinessProfiles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdRevenueChannels (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    LocationId INTEGER NULL,
    ChannelType TEXT NOT NULL,
    ChannelName TEXT NOT NULL,
    AccountNumberOrShopId TEXT NULL,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (HouseholdProfileId) REFERENCES HouseholdBusinessProfiles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdRevenueEntries (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    LocationId INTEGER NULL,
    ChannelId INTEGER NULL,
    TransactionDate TEXT NOT NULL,
    DocumentNo TEXT NOT NULL,
    DocumentType TEXT NOT NULL,
    IndustryCode TEXT NOT NULL,
    CustomerName TEXT NULL,
    CustomerTaxCode TEXT NULL,
    GrossRevenue NUMERIC NOT NULL DEFAULT 0,
    DeductionAmount NUMERIC NOT NULL DEFAULT 0,
    TaxableRevenue NUMERIC NOT NULL DEFAULT 0,
    VatRate NUMERIC NOT NULL DEFAULT 0,
    VatAmount NUMERIC NOT NULL DEFAULT 0,
    PitRate NUMERIC NOT NULL DEFAULT 0,
    PitAmount NUMERIC NOT NULL DEFAULT 0,
    IsFromInvoice INTEGER NOT NULL DEFAULT 0,
    InvoiceId INTEGER NULL,
    DeduplicationHash TEXT NULL,
    IsThirdPartyWithheld INTEGER NOT NULL DEFAULT 0,
    WithholdingPartnerName TEXT NULL,
    WithholdingPartnerTaxCode TEXT NULL,
    WithheldVatAmount NUMERIC NOT NULL DEFAULT 0,
    WithheldPitAmount NUMERIC NOT NULL DEFAULT 0,
    Note TEXT NULL,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (HouseholdProfileId) REFERENCES HouseholdBusinessProfiles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdExpenseItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    LocationId INTEGER NULL,
    ExpenseDate TEXT NOT NULL,
    ExpenseCategory TEXT NOT NULL,
    Description TEXT NOT NULL,
    Amount NUMERIC NOT NULL DEFAULT 0,
    VatAmount NUMERIC NOT NULL DEFAULT 0,
    PaymentMethod TEXT NOT NULL DEFAULT 'BankTransfer',
    HasNonCashPaymentProof INTEGER NOT NULL DEFAULT 1,
    InvoiceSymbol TEXT NULL,
    InvoiceNumber TEXT NULL,
    InvoiceIssueDate TEXT NULL,
    SellerTaxCode TEXT NULL,
    SellerName TEXT NULL,
    VerificationStatus TEXT NOT NULL DEFAULT 'PendingVerification',
    UnqualifiedReason TEXT NULL,
    ReviewerNote TEXT NULL,
    ReviewedBy TEXT NULL,
    ReviewedAt TEXT NULL,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (HouseholdProfileId) REFERENCES HouseholdBusinessProfiles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdInventoryItems (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    ItemCode TEXT NOT NULL,
    ItemName TEXT NOT NULL,
    Unit TEXT NULL,
    Category TEXT NULL,
    OpeningQuantity NUMERIC NOT NULL DEFAULT 0,
    OpeningValue NUMERIC NOT NULL DEFAULT 0,
    CurrentQuantity NUMERIC NOT NULL DEFAULT 0,
    CurrentValue NUMERIC NOT NULL DEFAULT 0,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (HouseholdProfileId) REFERENCES HouseholdBusinessProfiles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdInventoryTransactions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    InventoryItemId INTEGER NOT NULL,
    LocationId INTEGER NULL,
    TransactionDate TEXT NOT NULL,
    TransactionType TEXT NOT NULL,
    DocumentNo TEXT NOT NULL,
    Quantity NUMERIC NOT NULL DEFAULT 0,
    UnitPrice NUMERIC NOT NULL DEFAULT 0,
    TotalAmount NUMERIC NOT NULL DEFAULT 0,
    Note TEXT NULL,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (InventoryItemId) REFERENCES HouseholdInventoryItems(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdLedgerEntries (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    LocationId INTEGER NULL,
    LedgerCode TEXT NOT NULL,
    TransactionDate TEXT NOT NULL,
    DocumentNo TEXT NOT NULL,
    DocumentDate TEXT NOT NULL,
    Description TEXT NOT NULL,
    IndustryCode TEXT NULL,
    RevenueAmount NUMERIC NOT NULL DEFAULT 0,
    ExpenseAmount NUMERIC NOT NULL DEFAULT 0,
    CashIn NUMERIC NOT NULL DEFAULT 0,
    CashOut NUMERIC NOT NULL DEFAULT 0,
    BankIn NUMERIC NOT NULL DEFAULT 0,
    BankOut NUMERIC NOT NULL DEFAULT 0,
    TaxPayable NUMERIC NOT NULL DEFAULT 0,
    TaxPaid NUMERIC NOT NULL DEFAULT 0,
    TaxType TEXT NULL,
    CreatedAt TEXT NOT NULL,
    FOREIGN KEY (HouseholdProfileId) REFERENCES HouseholdBusinessProfiles(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS HouseholdTaxDeclarations (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    HouseholdProfileId INTEGER NOT NULL,
    DeclarationForm TEXT NOT NULL,
    TaxPeriodType TEXT NOT NULL,
    TaxPeriod TEXT NOT NULL,
    Year INTEGER NOT NULL DEFAULT 2026,
    IsFirstSubmission INTEGER NOT NULL DEFAULT 1,
    AdditionalTimes INTEGER NOT NULL DEFAULT 0,
    FormVersion TEXT NULL,
    RuleSetVersion TEXT NULL,
    TotalGrossRevenue NUMERIC NOT NULL DEFAULT 0,
    TotalTaxableRevenue NUMERIC NOT NULL DEFAULT 0,
    TotalVatPayable NUMERIC NOT NULL DEFAULT 0,
    TotalPitPayable NUMERIC NOT NULL DEFAULT 0,
    TotalWithheldTax NUMERIC NOT NULL DEFAULT 0,
    RemainingVatToPay NUMERIC NOT NULL DEFAULT 0,
    RemainingPitToPay NUMERIC NOT NULL DEFAULT 0,
    Status TEXT NOT NULL DEFAULT 'Draft',
    XmlPayload TEXT NULL,
    SubmissionReferenceCode TEXT NULL,
    SubmissionDate TEXT NULL,
    SubmissionResponse TEXT NULL,
    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NOT NULL,
    FOREIGN KEY (HouseholdProfileId) REFERENCES HouseholdBusinessProfiles(Id) ON DELETE CASCADE
);

";
                    await context.Database.ExecuteSqlRawAsync(sqliteSql);

                    var sqliteCols = new[]
                    {
                        "ALTER TABLE HouseholdBusinessProfiles ADD COLUMN BusinessStatus TEXT NOT NULL DEFAULT 'Active';",
                        "ALTER TABLE HouseholdBusinessProfiles ADD COLUMN HasECommerce INTEGER NOT NULL DEFAULT 0;",
                        "ALTER TABLE HouseholdBusinessProfiles ADD COLUMN HasThirdPartyWithholding INTEGER NOT NULL DEFAULT 0;",
                        "ALTER TABLE HouseholdBusinessProfiles ADD COLUMN DeductionThresholdAnnual NUMERIC NOT NULL DEFAULT 500000000;"
                    };
                    foreach (var colSql in sqliteCols)
                    {
                        try { await context.Database.ExecuteSqlRawAsync(colSql); } catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"EnsureHouseholdTablesAsync: {ex.Message}");
            }
        }

        private static async Task SeedHouseholdLegalConfigsAsync(ApplicationDbContext context)
        {
            try
            {
                // 1. Seed HouseholdTaxRuleConfigs (Cấu hình nhóm & phương pháp & thuế suất theo quy định)
                if (!await context.HouseholdTaxRuleConfigs.AnyAsync())
                {
                    context.HouseholdTaxRuleConfigs.AddRange(
                        new HouseholdTaxRuleConfig
                        {
                            GroupCode = "Nhom1",
                            GroupName = "Nhóm 1 – Doanh thu từ ngưỡng miễn thuế trở xuống",
                            ThresholdFrom = 0,
                            ThresholdTo = 500000000m, // 500 triệu đồng (CẦN XÁC MINH theo Luật thuế hiện hành)
                            MethodCode = "MienThue",
                            MethodName = "Không phải nộp thuế GTGT & TNCN",
                            VatFormulaDescription = "Không phải nộp GTGT",
                            PitFormulaDescription = "Không phải nộp TNCN",
                            PitRate = 0,
                            EffectiveFrom = new DateTime(2022, 1, 1),
                            LegalBasis = "CẦN XÁC MINH (Đang có nguồn quy định 500 triệu, nguồn khác 1 tỷ; quy định cũ 100 triệu)",
                            DisplayOrder = 1
                        },
                        new HouseholdTaxRuleConfig
                        {
                            GroupCode = "Nhom2_PP1",
                            GroupName = "Nhóm 2 – Phương pháp 1: Tỷ lệ % trên doanh thu",
                            ThresholdFrom = 500000000m,
                            ThresholdTo = 3000000000m, // Trên 500 triệu đến 3 tỷ đồng
                            MethodCode = "PP1_TyLe",
                            MethodName = "Phương pháp 1: Tỷ lệ % trên doanh thu",
                            VatFormulaDescription = "GTGT = Tỷ lệ % × Doanh thu (theo từng ngành nghề)",
                            PitFormulaDescription = "TNCN = Tỷ lệ % × Doanh thu (phần vượt ngưỡng nếu có theo quy định)",
                            PitRate = 0,
                            EffectiveFrom = new DateTime(2022, 1, 1),
                            LegalBasis = "Thông tư 40/2021/TT-BTC & Thông tư 88/2021/TT-BTC",
                            DisplayOrder = 2
                        },
                        new HouseholdTaxRuleConfig
                        {
                            GroupCode = "Nhom2_PP2",
                            GroupName = "Nhóm 2 – Phương pháp 2: Doanh thu trừ chi phí (15%)",
                            ThresholdFrom = 500000000m,
                            ThresholdTo = 3000000000m, // Trên 500 triệu đến 3 tỷ đồng
                            MethodCode = "PP2_ChiPhi",
                            MethodName = "Phương pháp 2: Doanh thu trừ chi phí (Thuế suất 15%)",
                            VatFormulaDescription = "GTGT = Tỷ lệ % × Doanh thu (theo ngành nghề)",
                            PitFormulaDescription = "TNCN = 15% × (Doanh thu − Chi phí hợp lý)",
                            PitRate = 15,
                            EffectiveFrom = new DateTime(2022, 1, 1),
                            LegalBasis = "Thông tư 88/2021/TT-BTC & Văn bản pháp luật hiện hành",
                            DisplayOrder = 3
                        },
                        new HouseholdTaxRuleConfig
                        {
                            GroupCode = "Nhom3",
                            GroupName = "Nhóm 3 – Doanh thu trên 3 tỷ đến 50 tỷ đồng",
                            ThresholdFrom = 3000000000m,
                            ThresholdTo = 50000000000m, // Trên 3 tỷ đến 50 tỷ
                            MethodCode = "PP3_ChiPhi",
                            MethodName = "Phương pháp Doanh thu trừ chi phí (Thuế suất 17%)",
                            VatFormulaDescription = "GTGT = Tỷ lệ % × Doanh thu",
                            PitFormulaDescription = "TNCN = 17% × (Doanh thu − Chi phí hợp lý)",
                            PitRate = 17,
                            EffectiveFrom = new DateTime(2022, 1, 1),
                            LegalBasis = "Thông tư 88/2021/TT-BTC & Quy định thuế hiện hành",
                            DisplayOrder = 4
                        },
                        new HouseholdTaxRuleConfig
                        {
                            GroupCode = "Nhom4",
                            GroupName = "Nhóm 4 – Doanh thu trên 50 tỷ đồng",
                            ThresholdFrom = 50000000000m,
                            ThresholdTo = null, // Trên 50 tỷ
                            MethodCode = "PP3_ChiPhi_Tren50Ty",
                            MethodName = "Phương pháp Doanh thu trừ chi phí (Thuế suất 20%)",
                            VatFormulaDescription = "GTGT = Tỷ lệ % × Doanh thu",
                            PitFormulaDescription = "TNCN = 20% × (Doanh thu − Chi phí hợp lý)",
                            PitRate = 20,
                            EffectiveFrom = new DateTime(2022, 1, 1),
                            LegalBasis = "Thông tư 88/2021/TT-BTC & Quy định thuế hiện hành",
                            DisplayOrder = 5
                        }
                    );
                    await context.SaveChangesAsync();
                }

                // 2. Seed IndustryRateConfigs (Bảng tỷ lệ theo ngành - Phụ lục I TT 40/2021)
                if (!await context.IndustryRateConfigs.AnyAsync())
                {
                    context.IndustryRateConfigs.AddRange(
                        new IndustryRateConfig
                        {
                            IndustryCode = "PP_HANGHOA",
                            IndustryName = "Phân phối, cung cấp hàng hóa",
                            VatRate = 1.0m,
                            PitRate = 0.5m,
                            Description = "Bán buôn, bán lẻ các loại hàng hóa; cung ứng vật tư, hàng tiêu dùng",
                            DisplayOrder = 1
                        },
                        new IndustryRateConfig
                        {
                            IndustryCode = "DICHVU_XAYDUNG_KHONGBAOTHAU",
                            IndustryName = "Dịch vụ, xây dựng không bao thầu nguyên vật liệu",
                            VatRate = 5.0m,
                            PitRate = 2.0m,
                            Description = "Dịch vụ sửa chữa, tư vấn, môi giới, ăn uống, lưu trú, thi công nhân công xây dựng",
                            DisplayOrder = 2
                        },
                        new IndustryRateConfig
                        {
                            IndustryCode = "SANXUAT_VANTAI_BAOTHAU",
                            IndustryName = "Sản xuất, vận tải, dịch vụ có gắn với hàng hóa, xây dựng có bao thầu nguyên vật liệu",
                            VatRate = 3.0m,
                            PitRate = 1.5m,
                            Description = "Gia công chế biến, vận tải hàng hóa/hành khách, xây lắp trọn gói bao vật liệu",
                            DisplayOrder = 3
                        },
                        new IndustryRateConfig
                        {
                            IndustryCode = "CHOTHUETAISAN_DAILY",
                            IndustryName = "Cho thuê tài sản, đại lý bảo hiểm, đại lý xổ số, đại lý bán hàng đa cấp",
                            VatRate = 5.0m,
                            PitRate = 5.0m,
                            Description = "Cho thuê nhà, mặt bằng, xe; hoa hồng đại lý bảo hiểm, xổ số, bán hàng đa cấp",
                            DisplayOrder = 4
                        },
                        new IndustryRateConfig
                        {
                            IndustryCode = "THONGTINSO",
                            IndustryName = "Nội dung thông tin số (giải trí, trò chơi điện tử, phim, ảnh, nhạc, quảng cáo số)",
                            VatRate = 5.0m,
                            PitRate = 5.0m,
                            Description = "Sản xuất và cung cấp dịch vụ nội dung số, giải trí trực tuyến, quảng cáo mạng",
                            DisplayOrder = 5
                        },
                        new IndustryRateConfig
                        {
                            IndustryCode = "HOATDONGKHAC",
                            IndustryName = "Hoạt động kinh doanh khác",
                            VatRate = 2.0m,
                            PitRate = 1.0m,
                            Description = "Các hoạt động sản xuất kinh doanh khác chưa được quy định cụ thể",
                            DisplayOrder = 6
                        }
                    );
                    await context.SaveChangesAsync();
                }

                // 3. Seed LedgerAssignmentConfigs (Phân bổ bộ sổ kế toán theo Thông tư 88/2021)
                if (!await context.LedgerAssignmentConfigs.AnyAsync())
                {
                    context.LedgerAssignmentConfigs.AddRange(
                        // Nhóm 1: Sổ S1a-HKD
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom1", LedgerCode = "S1a-HKD", LedgerName = "Sổ chi tiết doanh thu bán hàng hóa, dịch vụ", Purpose = "Theo dõi doanh thu bán hàng hóa, dịch vụ phát sinh", DisplayOrder = 1 },

                        // Nhóm 2 - Phương pháp 1: Sổ S2a-HKD
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP1", LedgerCode = "S2a-HKD", LedgerName = "Sổ chi tiết doanh thu bán hàng hóa, dịch vụ theo tỷ lệ %", Purpose = "Theo dõi doanh thu bán hàng hóa, dịch vụ để tính thuế theo tỷ lệ %", DisplayOrder = 2 },

                        // Nhóm 2 - Phương pháp 2: Sổ S2b, S2c, S2d, S2e
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP2", LedgerCode = "S2b-HKD", LedgerName = "Sổ chi tiết vật liệu, dụng cụ, sản phẩm, hàng hóa", Purpose = "Theo dõi nhập - xuất - tồn kho nguyên vật liệu, hàng hóa", DisplayOrder = 3 },
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP2", LedgerCode = "S2c-HKD", LedgerName = "Sổ chi phí sản xuất, kinh doanh", Purpose = "Ghi nhận toàn bộ chi phí hợp lý để tính trừ thu nhập chịu thuế", DisplayOrder = 4 },
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP2", LedgerCode = "S2d-HKD", LedgerName = "Sổ theo dõi tình hình thực hiện nghĩa vụ thuế với NSNN", Purpose = "Theo dõi số thuế phải nộp, đã nộp và còn nợ NSNN", DisplayOrder = 5 },
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom2_PP2", LedgerCode = "S2e-HKD", LedgerName = "Sổ theo dõi thanh toán tiền lương và các khoản nộp theo lương", Purpose = "Theo dõi chi trả lương và bảo hiểm của người lao động", DisplayOrder = 6 },

                        // Nhóm 3: Sổ S2b, S2c, S2d, S2e
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom3", LedgerCode = "S2b-HKD", LedgerName = "Sổ chi tiết vật liệu, dụng cụ, sản phẩm, hàng hóa", Purpose = "Theo dõi nhập - xuất - tồn kho nguyên vật liệu, hàng hóa", DisplayOrder = 7 },
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom3", LedgerCode = "S2c-HKD", LedgerName = "Sổ chi phí sản xuất, kinh doanh", Purpose = "Ghi nhận chi phí phục vụ tính thuế TNCN theo biểu suất 17% hoặc 20%", DisplayOrder = 8 },
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom3", LedgerCode = "S2d-HKD", LedgerName = "Sổ theo dõi tình hình thực hiện nghĩa vụ thuế với NSNN", Purpose = "Theo dõi nghĩa vụ thuế GTGT và TNCN với cơ quan thuế", DisplayOrder = 9 },
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom3", LedgerCode = "S2e-HKD", LedgerName = "Sổ theo dõi thanh toán tiền lương và các khoản nộp theo lương", Purpose = "Theo dõi chi trả lương cho nhân viên", DisplayOrder = 10 },

                        // Nhóm 4 (> 50 tỷ): Bộ sổ tương tự Nhóm 3
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom4", LedgerCode = "S2b-HKD", LedgerName = "Sổ chi tiết vật liệu, dụng cụ, sản phẩm, hàng hóa", Purpose = "Theo dõi nhập - xuất - tồn kho hàng hóa", DisplayOrder = 11 },
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom4", LedgerCode = "S2c-HKD", LedgerName = "Sổ chi phí sản xuất, kinh doanh", Purpose = "Ghi nhận chi phí phục vụ tính thuế TNCN mức 20%", DisplayOrder = 12 },
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom4", LedgerCode = "S2d-HKD", LedgerName = "Sổ theo dõi tình hình thực hiện nghĩa vụ thuế với NSNN", Purpose = "Theo dõi nghĩa vụ thuế", DisplayOrder = 13 },
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Nhom4", LedgerCode = "S2e-HKD", LedgerName = "Sổ theo dõi thanh toán tiền lương và các khoản nộp theo lương", Purpose = "Theo dõi tiền lương người lao động", DisplayOrder = 14 },

                        // Dùng chung cho hộ có thuế khác (Tài nguyên, BVMT, TTĐB...): Sổ S3a-HKD
                        new LedgerAssignmentConfig { TargetGroupOrMethod = "Common_OtherTax", LedgerCode = "S3a-HKD", LedgerName = "Sổ theo dõi tình hình thực hiện nghĩa vụ thuế khác", Purpose = "Theo dõi các loại thuế khác như thuế tài nguyên, bảo vệ môi trường, tiêu thụ đặc biệt", IsMandatory = false, DisplayOrder = 15 }
                    );
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SeedHouseholdLegalConfigsAsync: {ex.Message}");
            }
        }
    }
}
