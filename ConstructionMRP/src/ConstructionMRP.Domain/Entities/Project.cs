using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.Domain.Entities;

public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string? ClientContact { get; set; }
    public string? Location { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal ContractValue { get; set; }
    public string? Description { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public bool IsBOQLocked { get; set; } = false;
    public string? Code { get; set; } // Short code e.g. PRJ001

    // Navigation
    public ICollection<BOQItem> BOQItems { get; set; } = new List<BOQItem>();
    public ICollection<ProjectMaterialStock> MaterialStocks { get; set; } = new List<ProjectMaterialStock>();
    public ICollection<GRNHeader> GRNHeaders { get; set; } = new List<GRNHeader>();
    public ICollection<MaterialIssue> MaterialIssues { get; set; } = new List<MaterialIssue>();
    public ICollection<DailyLogHeader> DailyLogs { get; set; } = new List<DailyLogHeader>();
    public ICollection<RABill> RABills { get; set; } = new List<RABill>();
    public ICollection<ProjectUserAccess> UserAccess { get; set; } = new List<ProjectUserAccess>();
}
