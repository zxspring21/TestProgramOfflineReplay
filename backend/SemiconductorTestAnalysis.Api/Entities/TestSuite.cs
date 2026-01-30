namespace SemiconductorTestAnalysis.Api.Entities;

/// <summary>
/// 測試程式/站別，屬於某一片 Wafer。同一 Wafer 可有多個 TestSuite（如 CP1、FT）。
/// </summary>
public class TestSuite
{
    public int Id { get; set; }
    public int WaferId { get; set; }
    public string Name { get; set; } = string.Empty;   // e.g. "CP1", "FT"
    public int Sequence { get; set; }                  // 站別順序
    public string? ExecVersion { get; set; }           // STDF EXEC_TYP / version
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Wafer Wafer { get; set; } = null!;
    public ICollection<TestItem> TestItems { get; set; } = new List<TestItem>();
}
