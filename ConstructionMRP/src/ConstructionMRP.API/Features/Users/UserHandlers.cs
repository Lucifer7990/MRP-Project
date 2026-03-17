using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ConstructionMRP.API.Common.Middleware;
using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.API.Features.Users;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, ApiResponse<List<UserListDto>>>
{
    private readonly AppDbContext _db;
    public GetUsersQueryHandler(AppDbContext db) => _db = db;

    public async Task<ApiResponse<List<UserListDto>>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        var query = _db.Users.AsQueryable();
        if (!string.IsNullOrEmpty(request.RoleFilter) && Enum.TryParse<UserRole>(request.RoleFilter, out var role))
            query = query.Where(u => u.Role == role);
        if (!string.IsNullOrEmpty(request.Search))
            query = query.Where(u => u.FullName.Contains(request.Search) || (u.Email != null && u.Email.Contains(request.Search)));

        var total = await query.CountAsync(ct);
        var users = await query.OrderBy(u => u.FullName)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserListDto(u.Id, u.FullName, u.Email!, u.Role.ToString(), u.IsActive, u.CreatedAt))
            .ToListAsync(ct);

        return new ApiResponse<List<UserListDto>>(users, Meta: new ApiMeta(request.Page, request.PageSize, total));
    }
}

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ApiResponse<UserListDto>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    public CreateUserCommandHandler(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public async Task<ApiResponse<UserListDto>> Handle(CreateUserCommand request, CancellationToken ct)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName,
            Role = request.Role
        };
        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

        return new ApiResponse<UserListDto>(new UserListDto(user.Id, user.FullName, user.Email!, user.Role.ToString(), user.IsActive, user.CreatedAt));
    }
}

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, ApiResponse<UserListDto>>
{
    private readonly UserManager<ApplicationUser> _userManager;
    public UpdateUserCommandHandler(UserManager<ApplicationUser> userManager) => _userManager = userManager;

    public async Task<ApiResponse<UserListDto>> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var user = await _userManager.FindByIdAsync(request.Id.ToString())
            ?? throw new KeyNotFoundException("User not found.");
        user.FullName = request.FullName;
        user.Role = request.Role;
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        return new ApiResponse<UserListDto>(new UserListDto(user.Id, user.FullName, user.Email!, user.Role.ToString(), user.IsActive, user.CreatedAt));
    }
}

public class GetUserProjectsQueryHandler : IRequestHandler<GetUserProjectsQuery, ApiResponse<List<UserProjectDto>>>
{
    private readonly AppDbContext _db;
    public GetUserProjectsQueryHandler(AppDbContext db) => _db = db;

    public async Task<ApiResponse<List<UserProjectDto>>> Handle(GetUserProjectsQuery request, CancellationToken ct)
    {
        var projects = await _db.ProjectUserAccesses
            .Where(a => a.UserId == request.UserId)
            .Join(_db.Projects, a => a.ProjectId, p => p.Id, (a, p) => new UserProjectDto(p.Id, p.Name, p.Status.ToString()))
            .ToListAsync(ct);
        return new ApiResponse<List<UserProjectDto>>(projects);
    }
}

public class AssignProjectsCommandHandler : IRequestHandler<AssignProjectsCommand, ApiResponse<bool>>
{
    private readonly AppDbContext _db;
    public AssignProjectsCommandHandler(AppDbContext db) => _db = db;

    public async Task<ApiResponse<bool>> Handle(AssignProjectsCommand request, CancellationToken ct)
    {
        var existing = _db.ProjectUserAccesses.Where(a => a.UserId == request.UserId);
        _db.ProjectUserAccesses.RemoveRange(existing);
        var newAccess = request.ProjectIds.Select(pid => new ProjectUserAccess
        {
            ProjectId = pid,
            UserId = request.UserId,
            AssignedByUserId = request.AssignedByUserId
        });
        _db.ProjectUserAccesses.AddRange(newAccess);
        await _db.SaveChangesAsync(ct);
        return new ApiResponse<bool>(true);
    }
}
