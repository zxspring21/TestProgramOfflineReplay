namespace SemiconductorTestAnalysis.Api.Entities;

public class Lot
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int? UploadedByUserId { get; set; }
    public string LotId { get; set; } = string.Empty; // STDF LOT_ID
    public string? FabLotId { get; set; }
    public DateTime? TestDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
    public User? UploadedByUser { get; set; }
    public ICollection<Wafer> Wafers { get; set; } = new List<Wafer>();
}
