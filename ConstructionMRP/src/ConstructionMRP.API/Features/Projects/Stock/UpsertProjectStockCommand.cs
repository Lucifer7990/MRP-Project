using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Projects.Stock;

public record UpsertProjectStockCommand(Guid ProjectId, Guid MaterialId, decimal OpeningStock) : IRequest<ProjectStockDto>;

public class UpsertProjectStockCommandValidator : AbstractValidator<UpsertProjectStockCommand>
{
    public UpsertProjectStockCommandValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty();
        RuleFor(x => x.MaterialId).NotEmpty();
        RuleFor(x => x.OpeningStock).GreaterThanOrEqualTo(0);
    }
}

public class UpsertProjectStockCommandHandler : IRequestHandler<UpsertProjectStockCommand, ProjectStockDto>
{
    private readonly AppDbContext _db;

    public UpsertProjectStockCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ProjectStockDto> Handle(UpsertProjectStockCommand request, CancellationToken cancellationToken)
    {
        var project = await _db.Projects.FindAsync(new object[] { request.ProjectId }, cancellationToken);
        if (project == null) throw new KeyNotFoundException("Project not found");

        var material = await _db.Materials.FindAsync(new object[] { request.MaterialId }, cancellationToken);
        if (material == null) throw new KeyNotFoundException("Material not found");

        var stock = await _db.ProjectMaterialStocks
            .FirstOrDefaultAsync(s => s.ProjectId == request.ProjectId && s.MaterialId == request.MaterialId, cancellationToken);

        if (stock == null)
        {
            stock = new ProjectMaterialStock
            {
                ProjectId = request.ProjectId,
                MaterialId = request.MaterialId,
                OpeningStock = request.OpeningStock,
                CurrentStock = request.OpeningStock,
                LastMovementDate = DateTime.UtcNow
            };
            _db.ProjectMaterialStocks.Add(stock);
        }
        else
        {
            // If updating opening stock, adjust current stock by the difference
            var difference = request.OpeningStock - stock.OpeningStock;
            stock.OpeningStock = request.OpeningStock;
            stock.CurrentStock += difference;
            stock.LastMovementDate = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);

        return new ProjectStockDto
        {
            MaterialId = material.Id,
            MaterialCode = material.Code,
            MaterialName = material.Name,
            Category = material.Category.ToString(),
            Unit = material.Unit,
            OpeningStock = stock.OpeningStock,
            CurrentStock = stock.CurrentStock,
            ReorderLevel = material.ReorderLevel,
            LastMovementDate = stock.LastMovementDate
        };
    }
}
