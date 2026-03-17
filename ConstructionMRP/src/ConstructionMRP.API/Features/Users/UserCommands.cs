using MediatR;
using ConstructionMRP.API.Common.Middleware;
using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.API.Features.Users;

public record GetUsersQuery(int Page = 1, int PageSize = 20, string? RoleFilter = null, string? Search = null)
    : IRequest<ApiResponse<List<UserListDto>>>;

public record CreateUserCommand(string FullName, string Email, string Password, UserRole Role)
    : IRequest<ApiResponse<UserListDto>>;

public record UpdateUserCommand(Guid Id, string FullName, UserRole Role, bool IsActive)
    : IRequest<ApiResponse<UserListDto>>;

public record GetUserProjectsQuery(Guid UserId) : IRequest<ApiResponse<List<UserProjectDto>>>;

public record AssignProjectsCommand(Guid UserId, List<Guid> ProjectIds, Guid AssignedByUserId)
    : IRequest<ApiResponse<bool>>;

public record UserListDto(Guid Id, string FullName, string Email, string Role, bool IsActive, DateTime CreatedAt);
public record UserProjectDto(Guid ProjectId, string ProjectName, string Status);
