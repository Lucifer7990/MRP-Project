using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Reports;

public static class ReportEndpoints
{
    public static void MapReportEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/reports")
            .RequireAuthorization("BillingAccess")
            .WithTags("Reports");

        group.MapGet("/gst-summary", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GSTSummaryQuery());
            return Results.Ok(new { data = result });
        });

        group.MapGet("/tds-register", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new TDSRegisterQuery());
            return Results.Ok(new { data = result });
        });

        group.MapGet("/retention-summary", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new RetentionSummaryQuery());
            return Results.Ok(new { data = result });
        });
    }
}

// ── GST Summary ─────────────────────────────────────────────────────────────
public record GSTSummaryItem(decimal GSTRate, decimal TaxableAmount, decimal GSTAmount, int TransactionCount);
public record GSTSummaryQuery() : IRequest<List<GSTSummaryItem>>;

public class GSTSummaryQueryHandler(AppDbContext db) : IRequestHandler<GSTSummaryQuery, List<GSTSummaryItem>>
{
    public async Task<List<GSTSummaryItem>> Handle(GSTSummaryQuery request, CancellationToken ct)
    {
        var lineItems = await db.Set<ConstructionMRP.Domain.Entities.GRNLineItem>()
            .Include(li => li.GRNHeader)
            .Where(li => !li.IsDeleted && li.GRNHeader.Status == GRNStatus.Approved)
            .ToListAsync(ct);

        return lineItems
            .GroupBy(li => li.GSTRate)
            .Select(g => new GSTSummaryItem(
                g.Key,
                g.Sum(x => x.QuantityReceived * x.Rate),
                g.Sum(x => x.GSTAmount),
                g.Count()))
            .OrderBy(x => x.GSTRate)
            .ToList();
    }
}

// ── TDS Register ────────────────────────────────────────────────────────────
public record TDSRegisterItem(string BillNumber, DateTime BillDate, string SubcontractorName,
    string? PAN, decimal GrossAmount, decimal TDSRate, decimal TDSAmount, RABillStatus Status);
public record TDSRegisterQuery() : IRequest<List<TDSRegisterItem>>;

public class TDSRegisterQueryHandler(AppDbContext db) : IRequestHandler<TDSRegisterQuery, List<TDSRegisterItem>>
{
    public async Task<List<TDSRegisterItem>> Handle(TDSRegisterQuery request, CancellationToken ct)
    {
        return await db.RABills
            .Include(r => r.Subcontractor)
            .Where(r => r.TDSAmount > 0)
            .OrderByDescending(r => r.BillDate)
            .Select(r => new TDSRegisterItem(
                r.BillNumber, r.BillDate, r.Subcontractor.Name, r.Subcontractor.PAN,
                r.NetCurrentBill, r.TDSRate, r.TDSAmount, r.Status))
            .ToListAsync(ct);
    }
}

// ── Retention Summary ───────────────────────────────────────────────────────
public record RetentionSummaryItem(string SubcontractorName, string ProjectName,
    decimal TotalDeducted, decimal TotalReleased, decimal Balance);
public record RetentionSummaryQuery() : IRequest<List<RetentionSummaryItem>>;

public class RetentionSummaryQueryHandler(AppDbContext db) : IRequestHandler<RetentionSummaryQuery, List<RetentionSummaryItem>>
{
    public async Task<List<RetentionSummaryItem>> Handle(RetentionSummaryQuery request, CancellationToken ct)
    {
        return await db.RetentionLedgers
            .Include(r => r.Subcontractor).Include(r => r.Project)
            .GroupBy(r => new { r.SubcontractorId, r.Subcontractor.Name, ProjectName = r.Project.Name })
            .Select(g => new RetentionSummaryItem(
                g.Key.Name,
                g.Key.ProjectName,
                g.Where(x => x.TransactionType == RetentionTransactionType.Deducted).Sum(x => x.Amount),
                g.Where(x => x.TransactionType == RetentionTransactionType.Released).Sum(x => x.Amount),
                g.Where(x => x.TransactionType == RetentionTransactionType.Deducted).Sum(x => x.Amount)
                - g.Where(x => x.TransactionType == RetentionTransactionType.Released).Sum(x => x.Amount)))
            .ToListAsync(ct);
    }
}
