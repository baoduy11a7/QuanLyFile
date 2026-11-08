using InvoiceManager.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InvoiceManager.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaxAccount> TaxAccounts => Set<TaxAccount>();
        public DbSet<UserTaxAccount> UserTaxAccounts => Set<UserTaxAccount>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();
        public DbSet<SyncLog> SyncLogs => Set<SyncLog>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<FeatureRequest> FeatureRequests => Set<FeatureRequest>();
        public DbSet<RemoteConnection> RemoteConnections => Set<RemoteConnection>();
        public DbSet<InvoiceFile> InvoiceFiles => Set<InvoiceFile>();

        // Quản lý Hộ kinh doanh & Cấu hình thuế theo luật định
        public DbSet<HouseholdTaxRuleConfig> HouseholdTaxRuleConfigs => Set<HouseholdTaxRuleConfig>();
        public DbSet<IndustryRateConfig> IndustryRateConfigs => Set<IndustryRateConfig>();
        public DbSet<LedgerAssignmentConfig> LedgerAssignmentConfigs => Set<LedgerAssignmentConfig>();
        public DbSet<HouseholdBusinessProfile> HouseholdBusinessProfiles => Set<HouseholdBusinessProfile>();
        public DbSet<HouseholdBusinessIndustry> HouseholdBusinessIndustries => Set<HouseholdBusinessIndustry>();
        public DbSet<HouseholdGroupChangeLog> HouseholdGroupChangeLogs => Set<HouseholdGroupChangeLog>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Index duy nhất chống trùng lặp hóa đơn theo nguyên tắc Idempotent:
            // 1 công ty (TaxAccountId), 1 loại hóa đơn (Mua vào/Bán ra), cùng 1 người bán (SellerTaxCode), cùng Ký hiệu và Số HĐ
            builder.Entity<Invoice>()
                .HasIndex(i => new { i.TaxAccountId, i.InvoiceType, i.SellerTaxCode, i.InvoiceSymbol, i.InvoiceNumber })
                .IsUnique();

            // Index hỗ trợ tìm kiếm và lọc nhanh theo ngày lập và MST
            builder.Entity<Invoice>()
                .HasIndex(i => new { i.TaxAccountId, i.InvoiceType, i.IssueDate });

            builder.Entity<Invoice>()
                .HasIndex(i => new { i.TaxAccountId, i.IssueDate });

            builder.Entity<InvoiceDetail>()
                .HasIndex(d => d.InvoiceId);

            builder.Entity<Invoice>()
                .HasIndex(i => i.SellerTaxCode);

            builder.Entity<Invoice>()
                .HasIndex(i => i.BuyerTaxCode);

            // Cấu hình quan hệ
            builder.Entity<TaxAccount>()
                .HasMany(t => t.Invoices)
                .WithOne(i => i.TaxAccount)
                .HasForeignKey(i => i.TaxAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Invoice>()
                .HasMany(i => i.Details)
                .WithOne(d => d.Invoice)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Invoice>()
                .HasMany(i => i.Files)
                .WithOne(f => f.Invoice)
                .HasForeignKey(f => f.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<InvoiceFile>()
                .HasIndex(f => new { f.InvoiceId, f.TaxAccountId });

            builder.Entity<InvoiceFile>()
                .HasIndex(f => new { f.TaxAccountId, f.Sha256Hash });

            builder.Entity<InvoiceFile>()
                .HasOne(f => f.TaxAccount)
                .WithMany(t => t.InvoiceFiles)
                .HasForeignKey(f => f.TaxAccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<UserTaxAccount>()
                .HasOne(u => u.User)
                .WithMany(u => u.UserTaxAccounts)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UserTaxAccount>()
                .HasOne(u => u.TaxAccount)
                .WithMany(t => t.UserTaxAccounts)
                .HasForeignKey(u => u.TaxAccountId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<AuditLog>()
                .HasOne(a => a.TaxAccount)
                .WithMany()
                .HasForeignKey(a => a.TaxAccountId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<SyncLog>()
                .HasOne(s => s.TaxAccount)
                .WithMany(t => t.SyncLogs)
                .HasForeignKey(s => s.TaxAccountId)
                .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình RemoteConnection: 1 tài khoản thuế có 1 cấu hình duy nhất cho mỗi Provider
            builder.Entity<RemoteConnection>()
                .HasIndex(r => new { r.TaxAccountId, r.ProviderName })
                .IsUnique();

            // Cấu hình Hộ kinh doanh
            builder.Entity<HouseholdBusinessProfile>()
                .HasIndex(h => h.TaxAccountId)
                .IsUnique();

            builder.Entity<HouseholdBusinessProfile>()
                .HasMany(h => h.Industries)
                .WithOne(i => i.HouseholdProfile)
                .HasForeignKey(i => i.HouseholdProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<HouseholdBusinessProfile>()
                .HasMany(h => h.ChangeLogs)
                .WithOne(c => c.HouseholdProfile)
                .HasForeignKey(c => c.HouseholdProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RemoteConnection>()
                .HasOne(r => r.TaxAccount)
                .WithMany(t => t.RemoteConnections)
                .HasForeignKey(r => r.TaxAccountId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
