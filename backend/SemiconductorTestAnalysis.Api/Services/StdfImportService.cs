using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Data;
using SemiconductorTestAnalysis.Api.Entities;

namespace SemiconductorTestAnalysis.Api.Services;

/// <summary>
/// STDF 匯入：解析 STDF 並寫入 DbContext。
/// 大量 TestItem / TestItemResult 使用分批寫入（BatchSize）以兼顧效能與記憶體。
/// </summary>
public class StdfImportService : IStdfImportService
{
    private const int BatchSize = 2000;
    private readonly AppDbContext _db;
    private readonly IStdfRecordReader _reader;

    public StdfImportService(AppDbContext db, IStdfRecordReader reader)
    {
        _db = db;
        _reader = reader;
    }

    public async Task<StdfImportResult> ImportAsync(
        Stream stream,
        string? fileName = null,
        int? productId = null,
        int? uploadedByUserId = null,
        CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        var stdfData = await _reader.ReadAsync(stream, errors, cancellationToken).ConfigureAwait(false);
        if (stdfData == null)
            return new StdfImportResult(0, 0, 0, 0, 0, 0, errors);

        // 取得或建立 Product（需有 Company）
        var product = await EnsureProductAsync(productId, stdfData, cancellationToken).ConfigureAwait(false);
        if (product == null)
        {
            errors.Add("Could not resolve or create Product/Company.");
            return new StdfImportResult(0, 0, 0, 0, 0, 0, errors);
        }

        // 取得或建立 Lot
        var lot = await EnsureLotAsync(product.Id, uploadedByUserId, stdfData, cancellationToken).ConfigureAwait(false);
        if (lot == null)
        {
            errors.Add("Could not create Lot.");
            return new StdfImportResult(0, 0, 0, 0, 0, 0, errors);
        }

        int waferCount = 0, dieCount = 0, testSuiteCount = 0, testItemCount = 0;
        long testItemResultCount = 0;

        foreach (var waferData in stdfData.Wafers)
        {
            var wafer = await EnsureWaferAsync(lot.Id, waferData, cancellationToken).ConfigureAwait(false);
            if (wafer == null) continue;
            waferCount++;

            foreach (var suiteData in waferData.TestSuites)
            {
                var suite = await EnsureTestSuiteAsync(wafer.Id, suiteData, cancellationToken).ConfigureAwait(false);
                if (suite == null) continue;
                testSuiteCount++;

                var testItemMap = await EnsureTestItemsAsync(suite.Id, suiteData.TestItems, cancellationToken).ConfigureAwait(false);
                testItemCount += testItemMap.Count;

                var dies = await EnsureDiesAsync(wafer.Id, waferData.Dies, cancellationToken).ConfigureAwait(false);
                dieCount += dies.Count;

                var resultCount = await SaveTestItemResultsAsync(dies, testItemMap, suiteData.Results, cancellationToken).ConfigureAwait(false);
                testItemResultCount += resultCount;
            }
        }

        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new StdfImportResult(lot.Id, waferCount, dieCount, testSuiteCount, testItemCount, testItemResultCount, errors);
    }

    private async Task<Product?> EnsureProductAsync(int? productId, StdfData stdfData, CancellationToken ct)
    {
        if (productId.HasValue)
        {
            var p = await _db.Products.FindAsync(new object[] { productId.Value }, ct).ConfigureAwait(false);
            if (p != null) return p;
        }
        var company = await _db.Companies.FirstOrDefaultAsync(c => c.Code == "DEFAULT", ct).ConfigureAwait(false);
        if (company == null)
        {
            company = new Company { Name = "Default", Code = "DEFAULT" };
            _db.Companies.Add(company);
            await _db.SaveChangesAsync(ct).ConfigureAwait(false);
        }
        var partNumber = stdfData.PartNumber ?? "UNKNOWN";
        var product = await _db.Products.FirstOrDefaultAsync(p => p.CompanyId == company.Id && p.PartNumber == partNumber, ct).ConfigureAwait(false);
        if (product == null)
        {
            product = new Product { CompanyId = company.Id, Name = partNumber, PartNumber = partNumber };
            _db.Products.Add(product);
            await _db.SaveChangesAsync(ct).ConfigureAwait(false);
        }
        return product;
    }

    private async Task<Lot?> EnsureLotAsync(int productId, int? uploadedByUserId, StdfData stdfData, CancellationToken ct)
    {
        var lotId = stdfData.LotId ?? Guid.NewGuid().ToString("N")[..12];
        var existing = await _db.Lots.FirstOrDefaultAsync(l => l.ProductId == productId && l.LotId == lotId, ct).ConfigureAwait(false);
        if (existing != null) return existing;
        var lot = new Lot
        {
            ProductId = productId,
            UploadedByUserId = uploadedByUserId,
            LotId = lotId,
            TestDate = stdfData.TestDate
        };
        _db.Lots.Add(lot);
        await _db.SaveChangesAsync(ct).ConfigureAwait(false);
        return lot;
    }

    private async Task<Wafer?> EnsureWaferAsync(int lotId, StdfWaferData waferData, CancellationToken ct)
    {
        var waferId = waferData.WaferId ?? "1";
        var idx = waferData.WaferIndex;
        var existing = await _db.Wafers.FirstOrDefaultAsync(w => w.LotId == lotId && w.WaferId == waferId, ct).ConfigureAwait(false);
        if (existing != null) return existing;
        var wafer = new Wafer { LotId = lotId, WaferId = waferId, WaferIndex = idx };
        _db.Wafers.Add(wafer);
        await _db.SaveChangesAsync(ct).ConfigureAwait(false);
        return wafer;
    }

    private async Task<TestSuite?> EnsureTestSuiteAsync(int waferId, StdfTestSuiteData suiteData, CancellationToken ct)
    {
        var name = suiteData.Name ?? "STDF";
        var existing = await _db.TestSuites.FirstOrDefaultAsync(s => s.WaferId == waferId && s.Name == name && s.Sequence == suiteData.Sequence, ct).ConfigureAwait(false);
        if (existing != null) return existing;
        var suite = new TestSuite
        {
            WaferId = waferId,
            Name = name,
            Sequence = suiteData.Sequence,
            StartTime = suiteData.StartTime,
            EndTime = suiteData.EndTime
        };
        _db.TestSuites.Add(suite);
        await _db.SaveChangesAsync(ct).ConfigureAwait(false);
        return suite;
    }

    private async Task<Dictionary<(int TestNumber, string Name), TestItem>> EnsureTestItemsAsync(int testSuiteId, IReadOnlyList<StdfTestItemDef> definitions, CancellationToken ct)
    {
        var map = new Dictionary<(int TestNumber, string Name), TestItem>();
        foreach (var d in definitions)
        {
            var key = (d.TestNumber, d.Name ?? $"T{d.TestNumber}");
            var existing = await _db.TestItems.FirstOrDefaultAsync(t => t.TestSuiteId == testSuiteId && t.TestNumber == d.TestNumber, ct).ConfigureAwait(false);
            if (existing != null) { map[key] = existing; continue; }
            var item = new TestItem
            {
                TestSuiteId = testSuiteId,
                TestNumber = d.TestNumber,
                Name = d.Name ?? $"T{d.TestNumber}",
                Units = d.Units,
                LowLimit = d.LowLimit,
                HighLimit = d.HighLimit
            };
            _db.TestItems.Add(item);
            await _db.SaveChangesAsync(ct).ConfigureAwait(false);
            map[key] = item;
        }
        return map;
    }

    private async Task<List<Die>> EnsureDiesAsync(int waferId, IReadOnlyList<StdfDieData> diesData, CancellationToken ct)
    {
        var list = new List<Die>();
        for (var i = 0; i < diesData.Count; i++)
        {
            var d = diesData[i];
            var existing = await _db.Dies.FirstOrDefaultAsync(die => die.WaferId == waferId && die.X == d.X && die.Y == d.Y, ct).ConfigureAwait(false);
            if (existing != null) { list.Add(existing); continue; }
            var die = new Die { WaferId = waferId, X = d.X, Y = d.Y, DieIndex = i + 1, Pass = d.Pass, HardBin = d.HardBin, SoftBin = d.SoftBin };
            _db.Dies.Add(die);
            list.Add(die);
        }
        await _db.SaveChangesAsync(ct).ConfigureAwait(false);
        return list;
    }

    private async Task<long> SaveTestItemResultsAsync(
        List<Die> dies,
        Dictionary<(int TestNumber, string Name), TestItem> testItemMap,
        IReadOnlyList<StdfResultRecord> results,
        CancellationToken ct)
    {
        if (dies.Count == 0 || testItemMap.Count == 0) return 0;
        var byDie = results.GroupBy(r => r.DieIndex).ToDictionary(g => g.Key, g => g.ToList());
        var allResults = new List<TestItemResult>();
        for (var di = 0; di < dies.Count; di++)
        {
            var die = dies[di];
            if (!byDie.TryGetValue(di, out var recs)) continue;
            foreach (var rec in recs)
            {
                var key = (rec.TestNumber, rec.TestName ?? $"T{rec.TestNumber}");
                if (!testItemMap.TryGetValue(key, out var testItem)) continue;
                allResults.Add(new TestItemResult
                {
                    DieId = die.Id,
                    TestItemId = testItem.Id,
                    ResultValue = rec.ResultValue,
                    ResultText = rec.ResultText,
                    PassFail = rec.PassFail
                });
            }
        }
        long count = 0;
        foreach (var chunk in allResults.Chunk(BatchSize))
        {
            _db.TestItemResults.AddRange(chunk);
            count += chunk.Length;
        }
        await _db.SaveChangesAsync(ct).ConfigureAwait(false);
        return count;
    }
}
