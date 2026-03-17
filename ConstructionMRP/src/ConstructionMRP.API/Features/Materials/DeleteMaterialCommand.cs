using ConstructionMRP.API.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Materials;

public record DeleteMaterialCommand(Guid Id) : IRequest;

public class DeleteMaterialCommandHandler : IRequestHandler<DeleteMaterialCommand>
{
    private readonly AppDbContext _db;

    public DeleteMaterialCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task Handle(DeleteMaterialCommand request, CancellationToken cancellationToken)
    {
        var material = await _db.Materials.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        if (material == null)
            throw new KeyNotFoundException($"Material with ID {request.Id} not found.");

        // Soft delete
        material.IsDeleted = true;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
