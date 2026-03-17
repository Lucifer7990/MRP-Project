using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.Domain.Entities;

public class ProjectUserAccess
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Guid UserId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public Guid AssignedByUserId { get; set; }

    public Project Project { get; set; } = null!;
}

public class SyncQueue
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string LocalId { get; set; } = string.Empty;
    public Guid? ServerEntityId { get; set; }
    public string Payload { get; set; } = string.Empty; // JSONB
    public SyncQueueStatus Status { get; set; } = SyncQueueStatus.Pending;
    public string? ErrorMessage { get; set; }
    public int AttemptCount { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? ReplacedByToken { get; set; }
}
