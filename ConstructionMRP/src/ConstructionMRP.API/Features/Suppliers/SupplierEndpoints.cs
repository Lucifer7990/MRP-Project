using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ConstructionMRP.API.Features.Suppliers;

public static class SupplierEndpoints
{
    public static void MapSupplierEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/suppliers")
            .RequireAuthorization("Authenticated")
            .WithTags("Suppliers");

        group.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetSuppliersQuery());
            return Results.Ok(new { data = result });
        });

        group.MapPost("/", async ([FromBody] CreateSupplierCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Created($"/api/v1/suppliers/{result.Id}", new { data = result });
        })
        .RequireAuthorization("AdminOrPM");
    }
}

// ── DTOs ────────────────────────────────────────────────────────────────────
public record SupplierDto(Guid Id, string Name, string? GSTIN, string? Phone, string? Email, bool IsActive);

// ── Queries ─────────────────────────────────────────────────────────────────
public record GetSuppliersQuery() : IRequest<List<SupplierDto>>;

public class GetSuppliersQueryHandler(ConstructionMRP.API.Infrastructure.Persistence.AppDbContext db)
    : IRequestHandler<GetSuppliersQuery, List<SupplierDto>>
{
    public async Task<List<SupplierDto>> Handle(GetSuppliersQuery request, CancellationToken ct)
    {
        return await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
            .ToListAsync(
                System.Linq.Queryable.Select(
                    System.Linq.Queryable.Where(db.Suppliers, s => s.IsActive),
                    s => new SupplierDto(s.Id, s.Name, s.GSTIN, s.Phone, s.Email, s.IsActive)),
                ct);
    }
}

// ── Commands ────────────────────────────────────────────────────────────────
public record CreateSupplierCommand(string Name, string? GSTIN, string? PAN, string? Address, string? State,
    string? ContactName, string? Phone, string? Email) : IRequest<SupplierDto>;

public class CreateSupplierCommandHandler(ConstructionMRP.API.Infrastructure.Persistence.AppDbContext db)
    : IRequestHandler<CreateSupplierCommand, SupplierDto>
{
    public async Task<SupplierDto> Handle(CreateSupplierCommand request, CancellationToken ct)
    {
        var supplier = new ConstructionMRP.Domain.Entities.Supplier
        {
            Name = request.Name,
            GSTIN = request.GSTIN,
            PAN = request.PAN,
            Address = request.Address,
            State = request.State,
            ContactName = request.ContactName,
            Phone = request.Phone,
            Email = request.Email,
        };
        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync(ct);
        return new SupplierDto(supplier.Id, supplier.Name, supplier.GSTIN, supplier.Phone, supplier.Email, supplier.IsActive);
    }
}
