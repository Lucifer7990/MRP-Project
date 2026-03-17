using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.Domain.Entities;

public class Material : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public MaterialCategory Category { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string? HSNCode { get; set; }
    public decimal ReorderLevel { get; set; }
    public string? Description { get; set; }

    // Navigation
    public ICollection<ProjectMaterialStock> ProjectStocks { get; set; } = new List<ProjectMaterialStock>();
    public ICollection<GRNLineItem> GRNLineItems { get; set; } = new List<GRNLineItem>();
    public ICollection<MaterialIssue> MaterialIssues { get; set; } = new List<MaterialIssue>();
}

public class ProjectMaterialStock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Guid MaterialId { get; set; }
    public decimal OpeningStock { get; set; }
    public decimal CurrentStock { get; set; }
    public DateTime? LastMovementDate { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Project Project { get; set; } = null!;
    public Material Material { get; set; } = null!;
}
