using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.GRN;

public static class GRNEndpoints
{
    public static void MapGRNEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/grn")
            .RequireAuthorization("Authenticated")
            .WithTags("GRN");

        group.MapGet("/", async (Guid? projectId, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetGRNsQuery(projectId));
            return Results.Ok(new { data = result });
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetGRNByIdQuery(id));
            return result == null ? Results.NotFound() : Results.Ok(new { data = result });
        });

        group.MapPost("/", async ([FromBody] CreateGRNCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Created($"/api/v1/grn/{result.Id}", new { data = result });
        })
        .RequireAuthorization("AdminOrPM");

        group.MapPost("/{id:guid}/approve", async (Guid id, IMediator mediator) =>
        {
            await mediator.Send(new ApproveGRNCommand(id));
            return Results.Ok(new { message = "GRN approved and stock updated" });
        })
        .RequireAuthorization("AdminOrPM");
    }
}

// ── DTOs ────────────────────────────────────────────────────────────────────
public record GRNLineItemDto(Guid Id, Guid MaterialId, string MaterialName, string Unit,
    decimal QuantityOrdered, decimal QuantityReceived, decimal Rate, decimal GSTRate, decimal GSTAmount, decimal TotalAmount);

public record GRNDto(Guid Id, string GRNNumber, Guid ProjectId, string ProjectName, Guid SupplierId, string SupplierName,
    DateTime ReceivedDate, string? ChallanNumber, string? VehicleNumber, GRNStatus Status, string? Remarks,
    List<GRNLineItemDto> LineItems);

public record CreateGRNLineItemRequest(Guid MaterialId, decimal QuantityOrdered, decimal QuantityReceived,
    string Unit, decimal Rate, decimal GSTRate);

public record CreateGRNCommand(Guid ProjectId, Guid SupplierId, DateTime ReceivedDate,
    string? ChallanNumber, string? VehicleNumber, string? Remarks,
    List<CreateGRNLineItemRequest> LineItems) : IRequest<GRNDto>;

// ── Queries ─────────────────────────────────────────────────────────────────
public record GetGRNsQuery(Guid? ProjectId) : IRequest<List<GRNDto>>;
public record GetGRNByIdQuery(Guid Id) : IRequest<GRNDto?>;

public class GetGRNsQueryHandler(AppDbContext db) : IRequestHandler<GetGRNsQuery, List<GRNDto>>
{
    public async Task<List<GRNDto>> Handle(GetGRNsQuery request, CancellationToken ct)
    {
        var query = db.GRNHeaders
            .Include(g => g.Project)
            .Include(g => g.Supplier)
            .Include(g => g.LineItems).ThenInclude(li => li.Material)
            .AsQueryable();

        if (request.ProjectId.HasValue)
            query = query.Where(g => g.ProjectId == request.ProjectId.Value);

        var grns = await query.OrderByDescending(g => g.CreatedAt).ToListAsync(ct);

        return grns.Select(g => new GRNDto(g.Id, g.GRNNumber, g.ProjectId, g.Project.Name,
            g.SupplierId, g.Supplier.Name, g.ReceivedDate, g.ChallanNumber, g.VehicleNumber,
            g.Status, g.Remarks,
            g.LineItems.Where(li => !li.IsDeleted).Select(li => new GRNLineItemDto(
                li.Id, li.MaterialId, li.Material.Name, li.Unit,
                li.QuantityOrdered, li.QuantityReceived, li.Rate, li.GSTRate, li.GSTAmount, li.TotalAmount
            )).ToList()
        )).ToList();
    }
}

public class GetGRNByIdQueryHandler(AppDbContext db) : IRequestHandler<GetGRNByIdQuery, GRNDto?>
{
    public async Task<GRNDto?> Handle(GetGRNByIdQuery request, CancellationToken ct)
    {
        var g = await db.GRNHeaders
            .Include(g => g.Project)
            .Include(g => g.Supplier)
            .Include(g => g.LineItems).ThenInclude(li => li.Material)
            .FirstOrDefaultAsync(g => g.Id == request.Id, ct);

        if (g == null) return null;

        return new GRNDto(g.Id, g.GRNNumber, g.ProjectId, g.Project.Name,
            g.SupplierId, g.Supplier.Name, g.ReceivedDate, g.ChallanNumber, g.VehicleNumber,
            g.Status, g.Remarks,
            g.LineItems.Where(li => !li.IsDeleted).Select(li => new GRNLineItemDto(
                li.Id, li.MaterialId, li.Material.Name, li.Unit,
                li.QuantityOrdered, li.QuantityReceived, li.Rate, li.GSTRate, li.GSTAmount, li.TotalAmount
            )).ToList()
        );
    }
}

// ── Commands ────────────────────────────────────────────────────────────────
public class CreateGRNCommandHandler(AppDbContext db) : IRequestHandler<CreateGRNCommand, GRNDto>
{
    public async Task<GRNDto> Handle(CreateGRNCommand request, CancellationToken ct)
    {
        // Auto-generate GRN number
        var count = await db.GRNHeaders.CountAsync(ct);
        var grnNumber = $"GRN-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

        var header = new GRNHeader
        {
            ProjectId = request.ProjectId,
            SupplierId = request.SupplierId,
            GRNNumber = grnNumber,
            ReceivedDate = request.ReceivedDate,
            ChallanNumber = request.ChallanNumber,
            VehicleNumber = request.VehicleNumber,
            Remarks = request.Remarks,
            Status = GRNStatus.Draft,
        };

        foreach (var li in request.LineItems)
        {
            var gstAmount = li.QuantityReceived * li.Rate * li.GSTRate / 100m;
            var totalAmount = li.QuantityReceived * li.Rate + gstAmount;
            header.LineItems.Add(new GRNLineItem
            {
                MaterialId = li.MaterialId,
                QuantityOrdered = li.QuantityOrdered,
                QuantityReceived = li.QuantityReceived,
                Unit = li.Unit,
                Rate = li.Rate,
                GSTRate = li.GSTRate,
                GSTAmount = gstAmount,
                TotalAmount = totalAmount,
            });
        }

        db.GRNHeaders.Add(header);
        await db.SaveChangesAsync(ct);

        // Reload for navigation properties
        return await new GetGRNByIdQueryHandler(db).Handle(new GetGRNByIdQuery(header.Id), ct)
            ?? throw new Exception("GRN created but could not reload");
    }
}

public record ApproveGRNCommand(Guid Id) : IRequest;

public class ApproveGRNCommandHandler(AppDbContext db) : IRequestHandler<ApproveGRNCommand>
{
    public async Task Handle(ApproveGRNCommand request, CancellationToken ct)
    {
        var grn = await db.GRNHeaders
            .Include(g => g.LineItems)
            .FirstOrDefaultAsync(g => g.Id == request.Id, ct)
            ?? throw new KeyNotFoundException("GRN not found");

        if (grn.Status == GRNStatus.Approved)
            throw new InvalidOperationException("GRN is already approved");

        grn.Status = GRNStatus.Approved;
        grn.UpdatedAt = DateTime.UtcNow;

        // Increment stock for each line item
        foreach (var li in grn.LineItems.Where(l => !l.IsDeleted))
        {
            var stock = await db.ProjectMaterialStocks
                .FirstOrDefaultAsync(s => s.ProjectId == grn.ProjectId && s.MaterialId == li.MaterialId, ct);

            if (stock != null)
            {
                stock.CurrentStock += li.QuantityReceived;
                stock.LastMovementDate = DateTime.UtcNow;
            }
            else
            {
                db.ProjectMaterialStocks.Add(new ProjectMaterialStock
                {
                    ProjectId = grn.ProjectId,
                    MaterialId = li.MaterialId,
                    OpeningStock = 0,
                    CurrentStock = li.QuantityReceived,
                    LastMovementDate = DateTime.UtcNow,
                });
            }
        }

        await db.SaveChangesAsync(ct);
    }
}
