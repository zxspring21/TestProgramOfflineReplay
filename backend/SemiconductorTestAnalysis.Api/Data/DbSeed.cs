using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Entities;

namespace SemiconductorTestAnalysis.Api.Data;

/// <summary>
/// 若資料庫無 Lot，則建立一筆範例資料，供前端「現有資料」區塊顯示。
/// </summary>
public static class DbSeed
{
    public static async Task SeedIfEmptyAsync(AppDbContext db, CancellationToken ct = default)
    {
        if (await db.Lots.AnyAsync(ct).ConfigureAwait(false))
            return;

        var company = new Company { Name = "範例公司", Code = "DEMO" };
        db.Companies.Add(company);
        await db.SaveChangesAsync(ct).ConfigureAwait(false);

        var product = new Product { CompanyId = company.Id, Name = "範例產品", PartNumber = "PART-DEMO" };
        db.Products.Add(product);
        await db.SaveChangesAsync(ct).ConfigureAwait(false);

        var lot = new Lot { ProductId = product.Id, LotId = "LOT-DEMO-001", TestDate = DateTime.UtcNow.Date };
        db.Lots.Add(lot);
        await db.SaveChangesAsync(ct).ConfigureAwait(false);

        var wafer = new Wafer { LotId = lot.Id, WaferId = "W1", WaferIndex = 1 };
        db.Wafers.Add(wafer);
        await db.SaveChangesAsync(ct).ConfigureAwait(false);

        var suite = new TestSuite { WaferId = wafer.Id, Name = "CP1", Sequence = 1 };
        db.TestSuites.Add(suite);
        await db.SaveChangesAsync(ct).ConfigureAwait(false);

        db.TestItems.AddRange(
            new TestItem { TestSuiteId = suite.Id, TestNumber = 1, Name = "VDD_min", Units = "V", LowLimit = 0.9, HighLimit = 1.1 },
            new TestItem { TestSuiteId = suite.Id, TestNumber = 2, Name = "IDDQ", Units = "uA", LowLimit = 0, HighLimit = 100 }
        );
        await db.SaveChangesAsync(ct).ConfigureAwait(false);

        for (var i = 0; i < 3; i++)
        {
            db.Dies.Add(new Die { WaferId = wafer.Id, X = i % 2, Y = i / 2, DieIndex = i + 1, Pass = i % 2 == 0, HardBin = (byte)(i % 2 + 1) });
        }
        await db.SaveChangesAsync(ct).ConfigureAwait(false);
    }
}
