namespace SemiconductorTestAnalysis.Api.Services;

/// <summary>
/// 從 STDF 二進位串流解析出 StdfData。
/// 可替換為實際 STDF 解析庫（如讀取 MIR/SDR/PIR/PTR/FTR/PRR/WIR/WRR）。
/// </summary>
public interface IStdfRecordReader
{
    Task<StdfData?> ReadAsync(Stream stream, IList<string> errors, CancellationToken cancellationToken = default);
}
