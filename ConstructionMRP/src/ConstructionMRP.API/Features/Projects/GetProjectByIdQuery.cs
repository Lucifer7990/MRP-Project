using MediatR;
using Microsoft.EntityFrameworkCore;
using ConstructionMRP.API.Infrastructure.Persistence;

namespace ConstructionMRP.API.Features.Projects;

public record GetProjectByIdQuery(Guid Id) : IRequest<ProjectResponse?>;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectResponse?>
{
    private readonly AppDbContext _db;

    public GetProjectByIdQueryHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ProjectResponse?> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var project = await _db.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (project == null) return null;

        return new ProjectResponse(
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
        );
    }
}
