using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.API.Features.Materials;

public record MaterialDto
{
    public Guid Id { get; init; }
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public MaterialCategory Category { get; init; }
    public string Unit { get; init; } = string.Empty;
    public string? HSNCode { get; init; }
    public decimal ReorderLevel { get; init; }
    public string? Description { get; init; }
    public DateTime CreatedAt { get; init; }
}
