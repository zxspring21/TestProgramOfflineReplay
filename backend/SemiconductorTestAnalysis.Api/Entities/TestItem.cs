namespace SemiconductorTestAnalysis.Api.Entities;

/// <summary>
/// 測試項目定義，屬於某一個 TestSuite。單一 TestSuite 內可有多筆 TestItem（數百～數萬）。
/// </summary>
public class TestItem
{
    public int Id { get; set; }
    public int TestSuiteId { get; set; }
    public int TestNumber { get; set; }    // STDF TEST_NUM
    public string Name { get; set; } = string.Empty;
    public string? Units { get; set; }
    public string? ResultScale { get; set; }  // e.g. "LOG", "LIN"
    public double? LowLimit { get; set; }
    public double? HighLimit { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public TestSuite TestSuite { get; set; } = null!;
    public ICollection<TestItemResult> TestItemResults { get; set; } = new List<TestItemResult>();
}
