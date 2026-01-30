namespace SemiconductorTestAnalysis.Api.Entities;

/// <summary>
/// 單一 Die 上某 TestItem 的量測結果（來自 STDF PTR/FTR）。
/// </summary>
public class TestItemResult
{
    public long Id { get; set; }  // 使用 long 以支援大量筆數
    public int DieId { get; set; }
    public int TestItemId { get; set; }
    public double? ResultValue { get; set; }  // PTR RESULT
    public string? ResultText { get; set; }   // FTR 或離散結果
    public byte? PassFail { get; set; }      // 0=untested, 1=pass, 2=fail
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Die Die { get; set; } = null!;
    public TestItem TestItem { get; set; } = null!;
}
