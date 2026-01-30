namespace SemiconductorTestAnalysis.Api.Services;

/// <summary>
/// 將 STDF 檔案解析後寫入關聯式資料庫（SQLite 或 MySQL）。
/// 負責：建立/取得 Company, Product, User, Lot, Wafer, Die, TestSuite, TestItem，並批次寫入 TestItemResult。
/// </summary>
public interface IStdfImportService
{
    /// <summary>
    /// 匯入 STDF 檔案。可指定上傳者與產品，若未指定則從 STDF 內 MIR/Lot 等推斷。
    /// </summary>
    /// <param name="stream">STDF 檔案串流</param>
    /// <param name="fileName">檔名（可選，用於日誌）</param>
    /// <param name="productId">若已知產品 ID 可傳入，否則由 STDF 或預設建立</param>
    /// <param name="uploadedByUserId">上傳者 UserId，可為 null</param>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>匯入結果：LotId, Wafer 數、Die 數、TestSuite 數、TestItem 數、TestItemResult 數</returns>
    Task<StdfImportResult> ImportAsync(
        Stream stream,
        string? fileName = null,
        int? productId = null,
        int? uploadedByUserId = null,
        CancellationToken cancellationToken = default);
}

public record StdfImportResult(
    int LotId,
    int WaferCount,
    int DieCount,
    int TestSuiteCount,
    int TestItemCount,
    long TestItemResultCount,
    IReadOnlyList<string> Errors
);
