using Microsoft.AspNetCore.Mvc;
using SemiconductorTestAnalysis.Api.Services;

namespace SemiconductorTestAnalysis.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportController : ControllerBase
{
    private readonly IStdfImportService _importService;

    public ImportController(IStdfImportService importService)
    {
        _importService = importService;
    }

    /// <summary>
    /// 上傳 STDF 檔案並匯入至目前設定的資料庫（SQLite 或 MySQL，由 appsettings Database:Provider 決定）。
    /// </summary>
    [HttpPost("stdf")]
    [RequestSizeLimit(500_000_000)] // 500 MB
    [RequestFormLimits(MultipartBodyLengthLimit = 500_000_000)]
    public async Task<ActionResult<StdfImportResult>> UploadStdf(
        IFormFile? file,
        [FromQuery] int? productId = null,
        [FromQuery] int? uploadedByUserId = null,
        CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file or empty file.");

        try
        {
            await using var stream = file.OpenReadStream();
            var result = await _importService.ImportAsync(
                stream,
                file.FileName,
                productId,
                uploadedByUserId,
                cancellationToken).ConfigureAwait(false);

            if (result.LotId == 0)
                return BadRequest(new { errors = result.Errors });

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { errors = new[] { ex.Message }, detail = ex.ToString() });
        }
    }
}
