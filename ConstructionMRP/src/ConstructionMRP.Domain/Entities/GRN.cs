using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.Domain.Entities;

public class GRNHeader : BaseEntity
{
    public Guid ProjectId { get; set; }
    public string GRNNumber { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public DateTime ReceivedDate { get; set; }
    public string? ChallanNumber { get; set; }
    public string? VehicleNumber { get; set; }
    public string? ChallanPhotoUrl { get; set; }
    public GRNStatus Status { get; set; } = GRNStatus.Draft;
    public SyncStatus SyncStatus { get; set; } = SyncStatus.Synced;
    public string? LocalId { get; set; }
    public string? Remarks { get; set; }

    // Navigation
    public Project Project { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
    public ICollection<GRNLineItem> LineItems { get; set; } = new List<GRNLineItem>();
}

public class GRNLineItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid GRNHeaderId { get; set; }
    public Guid MaterialId { get; set; }
    public decimal QuantityOrdered { get; set; }
    public decimal QuantityReceived { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public decimal GSTRate { get; set; }
    public decimal GSTAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Remarks { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public GRNHeader GRNHeader { get; set; } = null!;
    public Material Material { get; set; } = null!;
}
