using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Data;

namespace SemiconductorTestAnalysis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestSuitesController : ControllerBase
{
    private readonly AppDbContext _db;

    public TestSuitesController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 取得某 Wafer 下所有 TestSuite（含 TestItem 筆數），用於後續分析選擇 TestSuite。
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TestSuiteListDto>>> GetByWafer([FromQuery] int waferId, CancellationToken ct)
    {
        var list = await _db.TestSuites
            .AsNoTracking()
            .Where(s => s.WaferId == waferId)
            .OrderBy(s => s.Sequence)
            .Select(s => new TestSuiteListDto
            {
                Id = s.Id,
                WaferId = s.WaferId,
                Name = s.Name,
                Sequence = s.Sequence,
                TestItemCount = s.TestItems.Count
            })
            .ToListAsync(ct).ConfigureAwait(false);
        return Ok(list);
    }

    /// <summary>
    /// 取得單一 TestSuite 的 TestItems（分頁），供後續分析單一 TestItem。
    /// </summary>
    [HttpGet("{id:int}/testitems")]
    public async Task<ActionResult<PagedTestItemsDto>> GetTestItems(
        int id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100,
        CancellationToken ct = default)
    {
        pageSize = Math.Clamp(pageSize, 1, 1000);
        var suite = await _db.TestSuites.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct).ConfigureAwait(false);
        if (suite == null) return NotFound();

        var total = await _db.TestItems.CountAsync(t => t.TestSuiteId == id, ct).ConfigureAwait(false);
        var items = await _db.TestItems
            .AsNoTracking()
            .Where(t => t.TestSuiteId == id)
            .OrderBy(t => t.TestNumber)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TestItemDto
            {
                Id = t.Id,
                TestSuiteId = t.TestSuiteId,
                TestNumber = t.TestNumber,
                Name = t.Name,
                Units = t.Units,
                LowLimit = t.LowLimit,
                HighLimit = t.HighLimit
            })
            .ToListAsync(ct).ConfigureAwait(false);

        return Ok(new PagedTestItemsDto
        {
            TestSuiteId = id,
            TotalCount = total,
            Page = page,
            PageSize = pageSize,
            Items = items
        });
    }
}

public class TestSuiteListDto
{
    public int Id { get; set; }
    public int WaferId { get; set; }
    public string Name { get; set; } = "";
    public int Sequence { get; set; }
    public int TestItemCount { get; set; }
}

public class TestItemDto
{
    public int Id { get; set; }
    public int TestSuiteId { get; set; }
    public int TestNumber { get; set; }
    public string Name { get; set; } = "";
    public string? Units { get; set; }
    public double? LowLimit { get; set; }
    public double? HighLimit { get; set; }
}

public class PagedTestItemsDto
{
    public int TestSuiteId { get; set; }
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public List<TestItemDto> Items { get; set; } = new();
}
