using MediatR;
using Microsoft.EntityFrameworkCore;
using ConstructionMRP.API.Infrastructure.Persistence;

namespace ConstructionMRP.API.Features.Projects.BOQ;

public record GetProjectBOQQuery(Guid ProjectId) : IRequest<List<BOQItemResponse>>;

public class GetProjectBOQQueryHandler : IRequestHandler<GetProjectBOQQuery, List<BOQItemResponse>>
{
    private readonly AppDbContext _db;

    public GetProjectBOQQueryHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<BOQItemResponse>> Handle(GetProjectBOQQuery request, CancellationToken cancellationToken)
    {
        var boqItems = await _db.BOQItems
            .AsNoTracking()
            .Where(b => b.ProjectId == request.ProjectId)
            .OrderBy(b => b.DisplayOrder)
            .ToListAsync(cancellationToken);

        return boqItems.Select(item => new BOQItemResponse(
            item.Id,
            item.ProjectId,
            item.ItemCode,
            item.Description,
            item.Unit,
            item.QuantityBOQ,
            item.Rate,
            item.Amount,
            item.Remarks,
            item.DisplayOrder,
            item.CreatedAt,
            item.UpdatedAt
        )).ToList();
    }
}
