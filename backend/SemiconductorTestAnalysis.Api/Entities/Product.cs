namespace SemiconductorTestAnalysis.Api.Entities;

public class Product
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? PartNumber { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Company Company { get; set; } = null!;
    public ICollection<Lot> Lots { get; set; } = new List<Lot>();
}
