using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Data;

namespace SemiconductorTestAnalysis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
    private readonly AppDbContext _db;

    public AnalysisController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Yield 分析：某 Wafer 或某 TestSuite 的 pass/fail 統計。
    /// </summary>
    [HttpGet("yield")]
    public async Task<ActionResult<YieldAnalysisDto>> GetYield(
        [FromQuery] int? waferId = null,
        [FromQuery] int? testSuiteId = null,
        CancellationToken ct = default)
    {
        if (waferId.HasValue)
        {
            var total = await _db.Dies.CountAsync(d => d.WaferId == waferId.Value, ct).ConfigureAwait(false);
            var pass = await _db.Dies.CountAsync(d => d.WaferId == waferId.Value && d.Pass, ct).ConfigureAwait(false);
            return Ok(new YieldAnalysisDto
            {
                Scope = "Wafer",
                Id = waferId.Value,
                Total = total,
                Pass = pass,
                Fail = total - pass,
                YieldPct = total > 0 ? (double)pass / total * 100 : 0
            });
        }
        if (testSuiteId.HasValue)
        {
            var suite = await _db.TestSuites
                .AsNoTracking()
                .Include(s => s.Wafer)
                .FirstOrDefaultAsync(s => s.Id == testSuiteId.Value, ct).ConfigureAwait(false);
            if (suite == null) return NotFound();
            var waferIdVal = suite.WaferId;
            var total = await _db.Dies.CountAsync(d => d.WaferId == waferIdVal, ct).ConfigureAwait(false);
            var pass = await _db.Dies.CountAsync(d => d.WaferId == waferIdVal && d.Pass, ct).ConfigureAwait(false);
            return Ok(new YieldAnalysisDto
            {
                Scope = "TestSuite",
                Id = testSuiteId.Value,
                Total = total,
                Pass = pass,
                Fail = total - pass,
                YieldPct = total > 0 ? (double)pass / total * 100 : 0
            });
        }
        return BadRequest("Specify waferId or testSuiteId.");
    }

    /// <summary>
    /// 單一 TestItem 的統計（mean, std, min, max, pass/fail 數），供 P-chart / 分布分析。
    /// </summary>
    [HttpGet("testitem-stats")]
    public async Task<ActionResult<TestItemStatsDto>> GetTestItemStats(
        [FromQuery] int testItemId,
        [FromQuery] int? waferId = null,
        CancellationToken ct = default)
    {
        var item = await _db.TestItems.AsNoTracking().FirstOrDefaultAsync(t => t.Id == testItemId, ct).ConfigureAwait(false);
        if (item == null) return NotFound();

        var query = _db.TestItemResults
            .AsNoTracking()
            .Where(r => r.TestItemId == testItemId && r.ResultValue != null);
        if (waferId.HasValue)
            query = query.Where(r => r.Die!.WaferId == waferId.Value);

        var values = await query.Select(r => r.ResultValue!.Value).ToListAsync(ct).ConfigureAwait(false);
        if (values.Count == 0)
            return Ok(new TestItemStatsDto { TestItemId = testItemId, SampleCount = 0 });

        var pass = await query.CountAsync(r => r.PassFail == 1, ct).ConfigureAwait(false);
        var fail = await query.CountAsync(r => r.PassFail == 2, ct).ConfigureAwait(false);
        var mean = values.Average();
        var variance = values.Select(v => (v - mean) * (v - mean)).Average();
        var std = Math.Sqrt(variance);

        return Ok(new TestItemStatsDto
        {
            TestItemId = testItemId,
            TestItemName = item.Name,
            WaferId = waferId,
            SampleCount = values.Count,
            PassCount = pass,
            FailCount = fail,
            Mean = mean,
            StdDev = std,
            Min = values.Min(),
            Max = values.Max(),
            LowLimit = item.LowLimit,
            HighLimit = item.HighLimit
        });
    }

    /// <summary>
    /// Wafer-to-wafer：同一 Lot 下多片 Wafer 的某 TestItem 統計比較。
    /// </summary>
    [HttpGet("wafer-to-wafer")]
    public async Task<ActionResult<IEnumerable<WaferToWaferPointDto>>> GetWaferToWafer(
        [FromQuery] int lotId,
        [FromQuery] int testItemId,
        CancellationToken ct = default)
    {
        var wafers = await _db.Wafers
            .AsNoTracking()
            .Where(w => w.LotId == lotId)
            .OrderBy(w => w.WaferIndex)
            .Select(w => new { w.Id, w.WaferIndex, w.WaferId })
            .ToListAsync(ct).ConfigureAwait(false);
        if (wafers.Count == 0) return Ok(Array.Empty<WaferToWaferPointDto>());

        var list = new List<WaferToWaferPointDto>();
        foreach (var w in wafers)
        {
            var values = await _db.TestItemResults
                .AsNoTracking()
                .Where(r => r.TestItemId == testItemId && r.Die!.WaferId == w.Id && r.ResultValue != null)
                .Select(r => r.ResultValue!.Value)
                .ToListAsync(ct).ConfigureAwait(false);
            if (values.Count == 0) continue;
            list.Add(new WaferToWaferPointDto
            {
                WaferId = w.Id,
                WaferIndex = w.WaferIndex,
                WaferIdName = w.WaferId,
                SampleCount = values.Count,
                Mean = values.Average(),
                StdDev = Math.Sqrt(values.Select(v => v - values.Average()).Select(d => d * d).Average()),
                Min = values.Min(),
                Max = values.Max()
            });
        }
        return Ok(list);
    }
}

public class YieldAnalysisDto
{
    public string Scope { get; set; } = "";
    public int Id { get; set; }
    public int Total { get; set; }
    public int Pass { get; set; }
    public int Fail { get; set; }
    public double YieldPct { get; set; }
}

public class TestItemStatsDto
{
    public int TestItemId { get; set; }
    public string? TestItemName { get; set; }
    public int? WaferId { get; set; }
    public int SampleCount { get; set; }
    public int PassCount { get; set; }
    public int FailCount { get; set; }
    public double Mean { get; set; }
    public double StdDev { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
    public double? LowLimit { get; set; }
    public double? HighLimit { get; set; }
}

public class WaferToWaferPointDto
{
    public int WaferId { get; set; }
    public int WaferIndex { get; set; }
    public string WaferIdName { get; set; } = "";
    public int SampleCount { get; set; }
    public double Mean { get; set; }
    public double StdDev { get; set; }
    public double Min { get; set; }
    public double Max { get; set; }
}
