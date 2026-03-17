namespace ConstructionMRP.Domain.Entities;

public class Supplier : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? GSTIN { get; set; }
    public string? PAN { get; set; }
    public string? Address { get; set; }
    public string? State { get; set; }
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<GRNHeader> GRNHeaders { get; set; } = new List<GRNHeader>();
}
