using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Data;
using SemiconductorTestAnalysis.Api.Entities;

namespace SemiconductorTestAnalysis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WafersController : ControllerBase
{
    private readonly AppDbContext _db;

    public WafersController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 取得某 Lot 下所有 Wafer（含 TestSuites 數量，不含 TestItems/Results 以節省流量）。
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<WaferSummaryDto>>> GetByLot([FromQuery] int lotId, CancellationToken ct)
    {
        var list = await _db.Wafers
            .AsNoTracking()
            .Where(w => w.LotId == lotId)
            .OrderBy(w => w.WaferIndex)
            .Select(w => new WaferSummaryDto
            {
                Id = w.Id,
                WaferId = w.WaferId,
                WaferIndex = w.WaferIndex,
                LotId = w.LotId,
                TestSuiteCount = w.TestSuites.Count,
                DieCount = w.Dies.Count
            })
            .ToListAsync(ct).ConfigureAwait(false);
        return Ok(list);
    }

    /// <summary>
    /// 取得單一 Wafer 及其下所有 TestSuite（僅 TestSuite 摘要，不含 TestItems）。
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<WaferDetailDto>> GetById(int id, CancellationToken ct)
    {
        var wafer = await _db.Wafers
            .AsNoTracking()
            .Include(w => w.TestSuites.OrderBy(s => s.Sequence))
            .Include(w => w.Lot).ThenInclude(l => l!.Product)
            .FirstOrDefaultAsync(w => w.Id == id, ct).ConfigureAwait(false);
        if (wafer == null) return NotFound();

        var suiteIds = wafer.TestSuites.Select(s => s.Id).ToList();
        var itemCounts = new Dictionary<int, int>();
        if (suiteIds.Count > 0)
        {
            var list = await _db.TestItems.Where(t => suiteIds.Contains(t.TestSuiteId)).GroupBy(t => t.TestSuiteId).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct).ConfigureAwait(false);
            foreach (var x in list) itemCounts[x.Key] = x.Count;
        }

        return Ok(new WaferDetailDto
        {
            Id = wafer.Id,
            WaferId = wafer.WaferId,
            WaferIndex = wafer.WaferIndex,
            LotId = wafer.LotId,
            LotName = wafer.Lot?.LotId,
            ProductName = wafer.Lot?.Product?.Name,
            TestSuites = wafer.TestSuites.Select(s => new TestSuiteSummaryDto
            {
                Id = s.Id,
                Name = s.Name,
                Sequence = s.Sequence,
                TestItemCount = itemCounts.GetValueOrDefault(s.Id)
            }).ToList(),
            DieCount = await _db.Dies.CountAsync(d => d.WaferId == id, ct).ConfigureAwait(false)
        });
    }
}

public class WaferSummaryDto
{
    public int Id { get; set; }
    public string WaferId { get; set; } = "";
    public int WaferIndex { get; set; }
    public int LotId { get; set; }
    public int TestSuiteCount { get; set; }
    public int DieCount { get; set; }
}

public class WaferDetailDto
{
    public int Id { get; set; }
    public string WaferId { get; set; } = "";
    public int WaferIndex { get; set; }
    public int LotId { get; set; }
    public string? LotName { get; set; }
    public string? ProductName { get; set; }
    public List<TestSuiteSummaryDto> TestSuites { get; set; } = new();
    public int DieCount { get; set; }
}

public class TestSuiteSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Sequence { get; set; }
    public int TestItemCount { get; set; }
}
