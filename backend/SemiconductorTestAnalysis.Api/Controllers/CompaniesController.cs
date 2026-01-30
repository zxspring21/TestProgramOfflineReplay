using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Data;

namespace SemiconductorTestAnalysis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CompaniesController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// 取得所有 Company（含 Product 數量），供前端顯示。
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CompanySummaryDto>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Companies
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CompanySummaryDto
            {
                Id = c.Id,
                Name = c.Name,
                Code = c.Code,
                ProductCount = c.Products.Count
            })
            .ToListAsync(ct).ConfigureAwait(false);
        return Ok(list);
    }
}

public class CompanySummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Code { get; set; }
    public int ProductCount { get; set; }
}
