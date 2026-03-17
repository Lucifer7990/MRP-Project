using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.Domain.Entities;

public class Subcontractor : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public SubcontractorTrade Trade { get; set; }
    public string? GSTIN { get; set; }
    public string? PAN { get; set; }
    public string? Address { get; set; }
    public string? State { get; set; }
    public string? BankName { get; set; }
    public string? AccountNumber { get; set; }
    public string? IFSCCode { get; set; }
    public string? ContactName { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsGSTRegistered { get; set; }
    public TDSSection TDSSection { get; set; } = TDSSection.Section194C;
    public decimal TDSRate { get; set; } = 2m;
    public bool IsPANAvailable { get; set; } = true;
    public decimal DefaultRetentionPct { get; set; } = 5m;
    public int DLPMonths { get; set; } = 12;
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<RABill> RABills { get; set; } = new List<RABill>();
    public ICollection<MaterialIssue> MaterialIssues { get; set; } = new List<MaterialIssue>();
    public ICollection<RetentionLedger> RetentionLedgerEntries { get; set; } = new List<RetentionLedger>();
}
