using ConstructionMRP.API.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Projects.Stock;

public record GetProjectStockQuery(Guid ProjectId) : IRequest<List<ProjectStockDto>>;

public class GetProjectStockQueryHandler : IRequestHandler<GetProjectStockQuery, List<ProjectStockDto>>
{
    private readonly AppDbContext _db;

    public GetProjectStockQueryHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProjectStockDto>> Handle(GetProjectStockQuery request, CancellationToken cancellationToken)
    {
        var stocks = await _db.ProjectMaterialStocks
            .Include(s => s.Material)
            .AsNoTracking()
            .Where(s => s.ProjectId == request.ProjectId && !s.IsDeleted)
            .OrderBy(s => s.Material.Name)
            .Select(s => new ProjectStockDto
            {
                MaterialId = s.MaterialId,
                MaterialCode = s.Material.Code,
                MaterialName = s.Material.Name,
                Category = s.Material.Category.ToString(),
                Unit = s.Material.Unit,
                OpeningStock = s.OpeningStock,
                CurrentStock = s.CurrentStock,
                ReorderLevel = s.Material.ReorderLevel,
                LastMovementDate = s.LastMovementDate
            })
            .ToListAsync(cancellationToken);

        return stocks;
    }
}
