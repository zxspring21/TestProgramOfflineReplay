namespace SemiconductorTestAnalysis.Api.Entities;

public class Die
{
    public int Id { get; set; }
    public int WaferId { get; set; }
    public int X { get; set; }        // X coordinate on wafer
    public int Y { get; set; }        // Y coordinate on wafer
    public int DieIndex { get; set; } // 1-based index (e.g. sequential)
    public bool Pass { get; set; }    // overall pass/fail from STDF
    public byte? HardBin { get; set; }
    public byte? SoftBin { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Wafer Wafer { get; set; } = null!;
    public ICollection<TestItemResult> TestItemResults { get; set; } = new List<TestItemResult>();
}
