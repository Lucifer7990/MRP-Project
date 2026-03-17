namespace ConstructionMRP.API.Features.Projects.Stock;

public record ProjectStockDto
{
    public Guid MaterialId { get; init; }
    public string MaterialCode { get; init; } = string.Empty;
    public string MaterialName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Unit { get; init; } = string.Empty;
    public decimal OpeningStock { get; init; }
    public decimal CurrentStock { get; init; }
    public decimal ReorderLevel { get; init; }
    public DateTime? LastMovementDate { get; init; }
}
