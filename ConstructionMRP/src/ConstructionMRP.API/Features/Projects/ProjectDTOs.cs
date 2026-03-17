using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.API.Features.Projects;

public record ProjectResponse(
    Guid Id,
    string Name,
    string ClientName,
    string? ClientContact,
    string? Location,
    DateTime StartDate,
    DateTime? EndDate,
    decimal ContractValue,
    string? Description,
    ProjectStatus Status,
    bool IsBOQLocked,
    string? Code,
    DateTime CreatedAt,
    DateTime UpdatedAt
);

public record CreateProjectRequest(
    string Name,
    string ClientName,
    string? ClientContact,
    string? Location,
    DateTime StartDate,
    DateTime? EndDate,
    decimal ContractValue,
    string? Description,
    string? Code
);

public record UpdateProjectRequest(
    string Name,
    string ClientName,
    string? ClientContact,
    string? Location,
    DateTime StartDate,
    DateTime? EndDate,
    decimal ContractValue,
    string? Description,
    ProjectStatus Status,
    string? Code
);
