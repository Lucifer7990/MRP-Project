using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.Domain.Entities;

public class MaterialIssue : BaseEntity
{
    public Guid ProjectId { get; set; }
    public Guid MaterialId { get; set; }
    public Guid? BOQItemId { get; set; }
    public DateTime IssueDate { get; set; }
    public decimal QuantityIssued { get; set; }
    public string IssuedTo { get; set; } = string.Empty;
    public IssuedToType IssuedToType { get; set; }
    public Guid? SubcontractorId { get; set; }
    public string? Remarks { get; set; }
    public SyncStatus SyncStatus { get; set; } = SyncStatus.Synced;
    public string? LocalId { get; set; }

    // Navigation
    public Project Project { get; set; } = null!;
    public Material Material { get; set; } = null!;
    public BOQItem? BOQItem { get; set; }
    public Subcontractor? Subcontractor { get; set; }
}
