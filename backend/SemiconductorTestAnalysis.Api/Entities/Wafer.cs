namespace SemiconductorTestAnalysis.Api.Entities;

public class Wafer
{
    public int Id { get; set; }
    public int LotId { get; set; }
    public string WaferId { get; set; } = string.Empty; // STDF WAFER_ID
    public int WaferIndex { get; set; } // 1-based wafer number in lot
    public int? DieWidth { get; set; }  // X dimension
    public int? DieHeight { get; set; } // Y dimension
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Lot Lot { get; set; } = null!;
    public ICollection<Die> Dies { get; set; } = new List<Die>();
    public ICollection<TestSuite> TestSuites { get; set; } = new List<TestSuite>();
}
