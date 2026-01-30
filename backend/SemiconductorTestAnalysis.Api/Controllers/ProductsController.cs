using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Data;

namespace SemiconductorTestAnalysis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 取得所有 Product，供 STDF 上傳時選擇關聯的 Product。
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductSummaryDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new ProductSummaryDto
            {
                Id = p.Id,
                Name = p.Name,
                PartNumber = p.PartNumber,
                LotCount = p.Lots.Count
            })
            .ToListAsync(ct).ConfigureAwait(false);
        return Ok(list);
    }
}

public class ProductSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? PartNumber { get; set; }
    public int LotCount { get; set; }
}
