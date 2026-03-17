using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Materials;

public record UpdateMaterialCommand(
    Guid Id,
    string Code,
    string Name,
    MaterialCategory Category,
    string Unit,
    string? HSNCode,
    decimal ReorderLevel,
    string? Description
) : IRequest<MaterialDto>;

public class UpdateMaterialCommandValidator : AbstractValidator<UpdateMaterialCommand>
{
    public UpdateMaterialCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.Unit).NotEmpty().MaximumLength(20);
        RuleFor(x => x.HSNCode).MaximumLength(20);
        RuleFor(x => x.ReorderLevel).GreaterThanOrEqualTo(0);
    }
}

public class UpdateMaterialCommandHandler : IRequestHandler<UpdateMaterialCommand, MaterialDto>
{
    private readonly AppDbContext _db;

    public UpdateMaterialCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<MaterialDto> Handle(UpdateMaterialCommand request, CancellationToken cancellationToken)
    {
        var material = await _db.Materials.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        if (material == null)
            throw new KeyNotFoundException($"Material with ID {request.Id} not found.");

        var codeConflict = await _db.Materials.AnyAsync(m => m.Id != request.Id && m.Code.ToLower() == request.Code.ToLower(), cancellationToken);
        if (codeConflict)
            throw new InvalidOperationException($"Material with code '{request.Code}' already exists.");

        material.Code = request.Code;
        material.Name = request.Name;
        material.Category = request.Category;
        material.Unit = request.Unit;
        material.HSNCode = request.HSNCode;
        material.ReorderLevel = request.ReorderLevel;
        material.Description = request.Description;

        await _db.SaveChangesAsync(cancellationToken);

        return new MaterialDto
        {
            Id = material.Id,
            Code = material.Code,
            Name = material.Name,
            Category = material.Category,
            Unit = material.Unit,
            HSNCode = material.HSNCode,
            ReorderLevel = material.ReorderLevel,
            Description = material.Description,
            CreatedAt = material.CreatedAt
        };
    }
}
