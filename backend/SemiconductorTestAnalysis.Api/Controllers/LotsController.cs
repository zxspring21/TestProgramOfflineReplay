using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Data;

namespace SemiconductorTestAnalysis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LotsController : ControllerBase
{
    private readonly AppDbContext _db;

    public LotsController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 取得所有 Lot（含 Product 名稱、Wafer 數量），供前端顯示現有資料。
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LotSummaryDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Lots
            .AsNoTracking()
            .Include(l => l.Product)
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new LotSummaryDto
            {
                Id = l.Id,
                LotId = l.LotId,
                ProductId = l.ProductId,
                ProductName = l.Product!.Name,
                WaferCount = l.Wafers.Count,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync(ct).ConfigureAwait(false);
        return Ok(list);
    }
}

public class LotSummaryDto
{
    public int Id { get; set; }
    public string LotId { get; set; } = "";
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int WaferCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
