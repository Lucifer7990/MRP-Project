using MediatR;
using Microsoft.EntityFrameworkCore;
using ConstructionMRP.API.Infrastructure.Persistence;

namespace ConstructionMRP.API.Features.Projects;

public record GetProjectsQuery() : IRequest<List<ProjectResponse>>;

public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, List<ProjectResponse>>
{
    private readonly AppDbContext _db;

    public GetProjectsQueryHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProjectResponse>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        var projects = await _db.Projects
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);

        return projects.Select(project => new ProjectResponse(
            project.Id,
            project.Name,
            project.ClientName,
            project.ClientContact,
            project.Location,
            project.StartDate,
            project.EndDate,
            project.ContractValue,
            project.Description,
            project.Status,
            project.IsBOQLocked,
            project.Code,
            project.CreatedAt,
            project.UpdatedAt
        )).ToList();
    }
}
