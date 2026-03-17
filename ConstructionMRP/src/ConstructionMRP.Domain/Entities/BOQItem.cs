namespace ConstructionMRP.Domain.Entities;

public class BOQItem : BaseEntity
{
    public Guid ProjectId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal QuantityBOQ { get; set; }
    public decimal Rate { get; set; }
    public decimal Amount => QuantityBOQ * Rate;
    public string? Remarks { get; set; }
    public int DisplayOrder { get; set; }

    // Navigation
    public Project Project { get; set; } = null!;
    public ICollection<RABillLineItem> RABillLineItems { get; set; } = new List<RABillLineItem>();
    public ICollection<WorkProgress> WorkProgressEntries { get; set; } = new List<WorkProgress>();
    public ICollection<MaterialIssue> MaterialIssues { get; set; } = new List<MaterialIssue>();
}

public class BOQRevisionLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BOQItemId { get; set; }
    public string Action { get; set; } = string.Empty; // Created, Updated, Deleted
    public string? OldValues { get; set; } // JSON
    public string? NewValues { get; set; } // JSON
    public Guid UserId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public BOQItem BOQItem { get; set; } = null!;
}
