using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Dashboard;

public static class DashboardEndpoints
{
    public static void MapDashboardEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/dashboard")
            .RequireAuthorization("Authenticated")
            .WithTags("Dashboard");

        group.MapGet("/executive", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new ExecutiveDashboardQuery());
            return Results.Ok(new { data = result });
        });
    }
}

public record ExecutiveDashboardDto(
    int TotalProjects, int ActiveProjects, int CompletedProjects,
    decimal TotalContractValue,
    int TotalMaterials, int LowStockAlerts,
    int PendingGRNs, int ApprovedGRNs,
    int TotalRABills, decimal OutstandingBillsAmount,
    decimal TotalRetentionBalance,
    int TotalSubcontractors);

public record ExecutiveDashboardQuery() : IRequest<ExecutiveDashboardDto>;

public class ExecutiveDashboardQueryHandler(AppDbContext db) : IRequestHandler<ExecutiveDashboardQuery, ExecutiveDashboardDto>
{
    public async Task<ExecutiveDashboardDto> Handle(ExecutiveDashboardQuery request, CancellationToken ct)
    {
        var totalProjects = await db.Projects.CountAsync(ct);
        var activeProjects = await db.Projects.CountAsync(p => p.Status == ProjectStatus.Active, ct);
        var completedProjects = await db.Projects.CountAsync(p => p.Status == ProjectStatus.Completed, ct);
        var totalContractValue = await db.Projects.SumAsync(p => p.ContractValue, ct);

        var totalMaterials = await db.Materials.CountAsync(ct);
        var lowStockAlerts = await db.ProjectMaterialStocks
            .Include(s => s.Material)
            .CountAsync(s => s.CurrentStock <= s.Material.ReorderLevel, ct);

        var pendingGRNs = await db.GRNHeaders.CountAsync(g => g.Status == GRNStatus.Draft || g.Status == GRNStatus.Submitted, ct);
        var approvedGRNs = await db.GRNHeaders.CountAsync(g => g.Status == GRNStatus.Approved, ct);

        var totalRABills = await db.RABills.CountAsync(ct);
        var outstandingBillsAmount = await db.RABills
            .Where(r => r.Status != RABillStatus.PaymentProcessed)
            .SumAsync(r => (decimal?)r.NetPayable, ct) ?? 0m;

        var totalRetained = await db.RetentionLedgers
            .Where(r => r.TransactionType == RetentionTransactionType.Deducted)
            .SumAsync(r => (decimal?)r.Amount, ct) ?? 0m;
        var totalReleased = await db.RetentionLedgers
            .Where(r => r.TransactionType == RetentionTransactionType.Released)
            .SumAsync(r => (decimal?)r.Amount, ct) ?? 0m;
        var retentionBalance = totalRetained - totalReleased;

        var totalSubcontractors = await db.Subcontractors.CountAsync(s => s.IsActive, ct);

        return new ExecutiveDashboardDto(
            totalProjects, activeProjects, completedProjects, totalContractValue,
            totalMaterials, lowStockAlerts,
            pendingGRNs, approvedGRNs,
            totalRABills, outstandingBillsAmount,
            retentionBalance, totalSubcontractors);
    }
}
