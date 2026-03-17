namespace ConstructionMRP.API.Features.Projects.BOQ;

public record BOQItemResponse(
    Guid Id,
    Guid ProjectId,
    string ItemCode,
    string Description,
    string Unit,
    decimal QuantityBOQ,
    decimal Rate,
    decimal Amount,
    string? Remarks,
    int DisplayOrder,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

// We won't use a strict request record for Import, because we'll be handling an IFormFile upload in the handler directly.
