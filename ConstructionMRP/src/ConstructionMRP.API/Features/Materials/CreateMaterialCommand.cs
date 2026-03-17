using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Materials;

public record CreateMaterialCommand(
    string Code,
    string Name,
    MaterialCategory Category,
    string Unit,
    string? HSNCode,
    decimal ReorderLevel,
    string? Description
) : IRequest<MaterialDto>;

public class CreateMaterialCommandValidator : AbstractValidator<CreateMaterialCommand>
{
    public CreateMaterialCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.Unit).NotEmpty().MaximumLength(20);
        RuleFor(x => x.HSNCode).MaximumLength(20);
        RuleFor(x => x.ReorderLevel).GreaterThanOrEqualTo(0);
    }
}

public class CreateMaterialCommandHandler : IRequestHandler<CreateMaterialCommand, MaterialDto>
{
    private readonly AppDbContext _db;

    public CreateMaterialCommandHandler(AppDbContext db)
    {
        _db = db;
    }

    public async Task<MaterialDto> Handle(CreateMaterialCommand request, CancellationToken cancellationToken)
    {
        var exists = await _db.Materials.AnyAsync(m => m.Code.ToLower() == request.Code.ToLower(), cancellationToken);
        if (exists)
            throw new InvalidOperationException($"Material with code '{request.Code}' already exists.");

        var material = new Material
        {
            Code = request.Code,
            Name = request.Name,
            Category = request.Category,
            Unit = request.Unit,
            HSNCode = request.HSNCode,
            ReorderLevel = request.ReorderLevel,
            Description = request.Description
        };

        _db.Materials.Add(material);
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
