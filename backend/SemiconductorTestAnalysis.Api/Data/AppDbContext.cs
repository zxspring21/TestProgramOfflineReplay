using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Entities;

namespace SemiconductorTestAnalysis.Api.Data;

/// <summary>
/// 支援 SQLite (offline) 與 MySQL (online localhost:3306) 的 DbContext。
/// 透過 DI 註冊時選擇 UseSqlite 或 UseMySql。
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Lot> Lots => Set<Lot>();
    public DbSet<Wafer> Wafers => Set<Wafer>();
    public DbSet<Die> Dies => Set<Die>();
    public DbSet<TestSuite> TestSuites => Set<TestSuite>();
    public DbSet<TestItem> TestItems => Set<TestItem>();
    public DbSet<TestItemResult> TestItemResults => Set<TestItemResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Company (SQLite 不支援 HasFilter 時可改為一般索引)
        modelBuilder.Entity<Company>(e =>
        {
            e.HasIndex(x => x.Code);
        });

        // Product
        modelBuilder.Entity<Product>(e =>
        {
            e.HasOne(x => x.Company).WithMany(c => c.Products).HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.CompanyId, x.PartNumber });
        });

        // Lot
        modelBuilder.Entity<Lot>(e =>
        {
            e.HasOne(x => x.Product).WithMany(p => p.Lots).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.UploadedByUser).WithMany(u => u.LotsUploaded).HasForeignKey(x => x.UploadedByUserId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(x => new { x.ProductId, x.LotId }).IsUnique();
        });

        // Wafer
        modelBuilder.Entity<Wafer>(e =>
        {
            e.HasOne(x => x.Lot).WithMany(l => l.Wafers).HasForeignKey(x => x.LotId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.LotId, x.WaferIndex });
            e.HasIndex(x => new { x.LotId, x.WaferId });
        });

        // Die
        modelBuilder.Entity<Die>(e =>
        {
            e.HasOne(x => x.Wafer).WithMany(w => w.Dies).HasForeignKey(x => x.WaferId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.WaferId, x.X, x.Y }).IsUnique();
            e.HasIndex(x => x.WaferId);
        });

        // TestSuite：同一 Wafer 下可有多個 TestSuite
        modelBuilder.Entity<TestSuite>(e =>
        {
            e.HasOne(x => x.Wafer).WithMany(w => w.TestSuites).HasForeignKey(x => x.WaferId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.WaferId);
            e.HasIndex(x => new { x.WaferId, x.Sequence });
        });

        // TestItem：大量筆數，依 TestSuite 查詢
        modelBuilder.Entity<TestItem>(e =>
        {
            e.HasOne(x => x.TestSuite).WithMany(t => t.TestItems).HasForeignKey(x => x.TestSuiteId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.TestSuiteId);
            e.HasIndex(x => new { x.TestSuiteId, x.TestNumber }).IsUnique();
            e.HasIndex(x => new { x.TestSuiteId, x.Name });
        });

        // TestItemResult：大量筆數，依 Die 或 TestItem 分析
        modelBuilder.Entity<TestItemResult>(e =>
        {
            e.HasOne(x => x.Die).WithMany(d => d.TestItemResults).HasForeignKey(x => x.DieId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.TestItem).WithMany(t => t.TestItemResults).HasForeignKey(x => x.TestItemId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => new { x.DieId, x.TestItemId }).IsUnique();
            e.HasIndex(x => x.TestItemId);
            e.HasIndex(x => x.DieId);
        });
    }
}
