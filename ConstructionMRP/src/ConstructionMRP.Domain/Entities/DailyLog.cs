using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.Domain.Entities;

public class DailyLogHeader : BaseEntity
{
    public Guid ProjectId { get; set; }
    public DateTime LogDate { get; set; }
    public Weather Weather { get; set; }
    public string? GeneralRemarks { get; set; }
    public string? SafetyObservations { get; set; }
    public SyncStatus SyncStatus { get; set; } = SyncStatus.Synced;
    public string? LocalId { get; set; }

    // Navigation
    public Project Project { get; set; } = null!;
    public ICollection<LaborAttendance> LaborAttendances { get; set; } = new List<LaborAttendance>();
    public ICollection<WorkProgress> WorkProgressEntries { get; set; } = new List<WorkProgress>();
    public ICollection<SitePhoto> Photos { get; set; } = new List<SitePhoto>();
}

public class LaborAttendance
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DailyLogId { get; set; }
    public string LaborCategory { get; set; } = string.Empty;
    public int HeadCount { get; set; }
    public string? ContractorName { get; set; }
    public string? Remarks { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DailyLogHeader DailyLog { get; set; } = null!;
}

public class WorkProgress
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DailyLogId { get; set; }
    public Guid BOQItemId { get; set; }
    public decimal QuantityExecutedToday { get; set; }
    public decimal CumulativeQuantity { get; set; }
    public string? Remarks { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public DailyLogHeader DailyLog { get; set; } = null!;
    public BOQItem BOQItem { get; set; } = null!;
}

public class SitePhoto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DailyLogId { get; set; }
    public string FileUrl { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid CreatedByUserId { get; set; }

    public DailyLogHeader DailyLog { get; set; } = null!;
}
