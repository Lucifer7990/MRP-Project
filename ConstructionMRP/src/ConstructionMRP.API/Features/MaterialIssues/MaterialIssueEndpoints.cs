using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.MaterialIssues;

public static class MaterialIssueEndpoints
{
    public static void MapMaterialIssueEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/material-issues")
            .RequireAuthorization("Authenticated")
            .WithTags("MaterialIssues");

        group.MapGet("/", async (Guid? projectId, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetMaterialIssuesQuery(projectId));
            return Results.Ok(new { data = result });
        });

        group.MapPost("/", async ([FromBody] CreateMaterialIssueCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Created($"/api/v1/material-issues/{result.Id}", new { data = result });
        })
        .RequireAuthorization("FieldAccess");
    }
}

// ── DTOs ────────────────────────────────────────────────────────────────────
public record MaterialIssueDto(Guid Id, Guid ProjectId, Guid MaterialId, string MaterialName, string Unit,
    DateTime IssueDate, decimal QuantityIssued, string IssuedTo, IssuedToType IssuedToType, string? Remarks);

// ── Queries ─────────────────────────────────────────────────────────────────
public record GetMaterialIssuesQuery(Guid? ProjectId) : IRequest<List<MaterialIssueDto>>;

public class GetMaterialIssuesQueryHandler(AppDbContext db) : IRequestHandler<GetMaterialIssuesQuery, List<MaterialIssueDto>>
{
    public async Task<List<MaterialIssueDto>> Handle(GetMaterialIssuesQuery request, CancellationToken ct)
    {
        var query = db.MaterialIssues.Include(m => m.Material).AsQueryable();
        if (request.ProjectId.HasValue)
            query = query.Where(m => m.ProjectId == request.ProjectId.Value);

        return await query.OrderByDescending(m => m.IssueDate)
            .Select(m => new MaterialIssueDto(m.Id, m.ProjectId, m.MaterialId, m.Material.Name, m.Material.Unit,
                m.IssueDate, m.QuantityIssued, m.IssuedTo, m.IssuedToType, m.Remarks))
            .ToListAsync(ct);
    }
}

// ── Commands ────────────────────────────────────────────────────────────────
public record CreateMaterialIssueCommand(Guid ProjectId, Guid MaterialId, DateTime IssueDate,
    decimal QuantityIssued, string IssuedTo, IssuedToType IssuedToType,
    Guid? SubcontractorId, Guid? BOQItemId, string? Remarks) : IRequest<MaterialIssueDto>;

public class CreateMaterialIssueCommandHandler(AppDbContext db) : IRequestHandler<CreateMaterialIssueCommand, MaterialIssueDto>
{
    public async Task<MaterialIssueDto> Handle(CreateMaterialIssueCommand request, CancellationToken ct)
    {
        // Validate stock sufficiency
        var stock = await db.ProjectMaterialStocks
            .FirstOrDefaultAsync(s => s.ProjectId == request.ProjectId && s.MaterialId == request.MaterialId, ct);

        if (stock == null || stock.CurrentStock < request.QuantityIssued)
            throw new InvalidOperationException(
                $"Insufficient stock. Available: {stock?.CurrentStock ?? 0}, Requested: {request.QuantityIssued}");

        // Deduct stock
        stock.CurrentStock -= request.QuantityIssued;
        stock.LastMovementDate = DateTime.UtcNow;

        var issue = new MaterialIssue
        {
            ProjectId = request.ProjectId,
            MaterialId = request.MaterialId,
            IssueDate = request.IssueDate,
            QuantityIssued = request.QuantityIssued,
            IssuedTo = request.IssuedTo,
            IssuedToType = request.IssuedToType,
            SubcontractorId = request.SubcontractorId,
            BOQItemId = request.BOQItemId,
            Remarks = request.Remarks,
        };

        db.MaterialIssues.Add(issue);
        await db.SaveChangesAsync(ct);

        var material = await db.Materials.FindAsync(new object[] { request.MaterialId }, ct);
        return new MaterialIssueDto(issue.Id, issue.ProjectId, issue.MaterialId, material!.Name, material.Unit,
            issue.IssueDate, issue.QuantityIssued, issue.IssuedTo, issue.IssuedToType, issue.Remarks);
    }
}
