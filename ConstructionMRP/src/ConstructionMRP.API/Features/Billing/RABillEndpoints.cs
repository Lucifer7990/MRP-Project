using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.Billing;

public static class RABillEndpoints
{
    public static void MapRABillEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/ra-bills")
            .RequireAuthorization("BillingAccess")
            .WithTags("RABills");

        group.MapGet("/", async (Guid? projectId, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetRABillsQuery(projectId));
            return Results.Ok(new { data = result });
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetRABillByIdQuery(id));
            return result == null ? Results.NotFound() : Results.Ok(new { data = result });
        });

        group.MapPost("/", async ([FromBody] CreateRABillCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Created($"/api/v1/ra-bills/{result.Id}", new { data = result });
        });

        group.MapPost("/{id:guid}/status", async (Guid id, [FromBody] UpdateRABillStatusCommand command, IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest("ID mismatch");
            await mediator.Send(command);
            return Results.Ok(new { message = "Status updated" });
        });

        group.MapPost("/{id:guid}/payment", async (Guid id, [FromBody] RecordPaymentCommand command, IMediator mediator) =>
        {
            if (id != command.RABillId) return Results.BadRequest("ID mismatch");
            await mediator.Send(command);
            return Results.Ok(new { message = "Payment recorded" });
        });
    }
}

// ── DTOs ────────────────────────────────────────────────────────────────────
public record RABillLineItemDto(Guid Id, Guid BOQItemId, string BOQItemName, string Unit,
    decimal PreviousCumulativeQty, decimal CurrentBillQty, decimal CumulativeQty, decimal Rate,
    decimal CurrentAmount, decimal CumulativeAmount);

public record RABillPaymentDto(Guid Id, DateTime PaymentDate, decimal AmountPaid, string? UTRReference, PaymentMode PaymentMode);

public record RABillDto(Guid Id, string BillNumber, Guid ProjectId, string ProjectName,
    Guid SubcontractorId, string SubcontractorName, DateTime BillDate,
    DateTime PeriodFrom, DateTime PeriodTo,
    decimal GrossBillValue, decimal PreviousBillGross, decimal NetCurrentBill,
    decimal RetentionPct, decimal RetentionAmount, decimal TDSRate, decimal TDSAmount,
    decimal MaterialRecoveryAmount, decimal OtherDeductionsAmount, decimal NetPayable,
    RABillStatus Status, string? Remarks,
    List<RABillLineItemDto> LineItems, List<RABillPaymentDto> Payments);

// ── Queries ─────────────────────────────────────────────────────────────────
public record GetRABillsQuery(Guid? ProjectId) : IRequest<List<RABillDto>>;
public record GetRABillByIdQuery(Guid Id) : IRequest<RABillDto?>;

public class GetRABillsQueryHandler(AppDbContext db) : IRequestHandler<GetRABillsQuery, List<RABillDto>>
{
    public async Task<List<RABillDto>> Handle(GetRABillsQuery request, CancellationToken ct)
    {
        var query = db.RABills
            .Include(r => r.Project).Include(r => r.Subcontractor)
            .Include(r => r.LineItems).ThenInclude(li => li.BOQItem)
            .Include(r => r.Payments)
            .AsQueryable();

        if (request.ProjectId.HasValue)
            query = query.Where(r => r.ProjectId == request.ProjectId.Value);

        return await query.OrderByDescending(r => r.BillDate).Select(r => MapToDto(r)).ToListAsync(ct);
    }

    internal static RABillDto MapToDto(RABill r) => new(
        r.Id, r.BillNumber, r.ProjectId, r.Project.Name, r.SubcontractorId, r.Subcontractor.Name,
        r.BillDate, r.PeriodFrom, r.PeriodTo,
        r.GrossBillValue, r.PreviousBillGross, r.NetCurrentBill,
        r.RetentionPct, r.RetentionAmount, r.TDSRate, r.TDSAmount,
        r.MaterialRecoveryAmount, r.OtherDeductionsAmount, r.NetPayable,
        r.Status, r.Remarks,
        r.LineItems.Where(li => !li.IsDeleted).Select(li => new RABillLineItemDto(
            li.Id, li.BOQItemId, li.BOQItem.Description, li.BOQItem.Unit,
            li.PreviousCumulativeQty, li.CurrentBillQty, li.CumulativeQty, li.Rate,
            li.CurrentAmount, li.CumulativeAmount)).ToList(),
        r.Payments.Select(p => new RABillPaymentDto(p.Id, p.PaymentDate, p.AmountPaid, p.UTRReference, p.PaymentMode)).ToList()
    );
}

public class GetRABillByIdQueryHandler(AppDbContext db) : IRequestHandler<GetRABillByIdQuery, RABillDto?>
{
    public async Task<RABillDto?> Handle(GetRABillByIdQuery request, CancellationToken ct)
    {
        var r = await db.RABills
            .Include(r => r.Project).Include(r => r.Subcontractor)
            .Include(r => r.LineItems).ThenInclude(li => li.BOQItem)
            .Include(r => r.Payments)
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);
        return r == null ? null : GetRABillsQueryHandler.MapToDto(r);
    }
}

// ── Commands ────────────────────────────────────────────────────────────────
public record CreateRABillLineItemRequest(Guid BOQItemId, decimal CurrentBillQty);

public record CreateRABillCommand(Guid ProjectId, Guid SubcontractorId, DateTime BillDate,
    DateTime PeriodFrom, DateTime PeriodTo,
    decimal MaterialRecoveryAmount, decimal OtherDeductionsAmount, string? OtherDeductionsDescription,
    string? Remarks, List<CreateRABillLineItemRequest> LineItems) : IRequest<RABillDto>;

public class CreateRABillCommandHandler(AppDbContext db) : IRequestHandler<CreateRABillCommand, RABillDto>
{
    public async Task<RABillDto> Handle(CreateRABillCommand request, CancellationToken ct)
    {
        var sc = await db.Subcontractors.FindAsync(new object[] { request.SubcontractorId }, ct)
            ?? throw new KeyNotFoundException("Subcontractor not found");

        // Get previous bill gross for this project + subcontractor
        var previousBillGross = await db.RABills
            .Where(r => r.ProjectId == request.ProjectId && r.SubcontractorId == request.SubcontractorId)
            .SumAsync(r => (decimal?)r.GrossBillValue, ct) ?? 0m;

        // Auto-generate bill number
        var count = await db.RABills.CountAsync(ct);
        var billNumber = $"RA-{DateTime.UtcNow:yyyy}-{(count + 1):D4}";

        var bill = new RABill
        {
            ProjectId = request.ProjectId,
            SubcontractorId = request.SubcontractorId,
            BillNumber = billNumber,
            BillDate = request.BillDate,
            PeriodFrom = request.PeriodFrom,
            PeriodTo = request.PeriodTo,
            PreviousBillGross = previousBillGross,
            MaterialRecoveryAmount = request.MaterialRecoveryAmount,
            OtherDeductionsAmount = request.OtherDeductionsAmount,
            OtherDeductionsDescription = request.OtherDeductionsDescription,
            Remarks = request.Remarks,
            RetentionPct = sc.DefaultRetentionPct,
            TDSRate = sc.TDSRate,
        };

        decimal grossBillValue = 0m;
        foreach (var li in request.LineItems)
        {
            var boqItem = await db.BOQItems.FindAsync(new object[] { li.BOQItemId }, ct)
                ?? throw new KeyNotFoundException($"BOQ Item {li.BOQItemId} not found");

            // Get previous cumulative qty for this BOQ item across all bills for this SC
            var prevCumQty = await db.Set<RABillLineItem>()
                .Where(x => x.BOQItemId == li.BOQItemId && x.RABill.SubcontractorId == request.SubcontractorId)
                .SumAsync(x => (decimal?)x.CurrentBillQty, ct) ?? 0m;

            var cumulativeQty = prevCumQty + li.CurrentBillQty;
            var currentAmount = li.CurrentBillQty * boqItem.Rate;
            var cumulativeAmount = cumulativeQty * boqItem.Rate;

            bill.LineItems.Add(new RABillLineItem
            {
                BOQItemId = li.BOQItemId,
                PreviousCumulativeQty = prevCumQty,
                CurrentBillQty = li.CurrentBillQty,
                CumulativeQty = cumulativeQty,
                Rate = boqItem.Rate,
                CurrentAmount = currentAmount,
                CumulativeAmount = cumulativeAmount,
            });

            grossBillValue += currentAmount;
        }

        // RA Bill Calculation Engine
        bill.GrossBillValue = previousBillGross + grossBillValue;
        bill.NetCurrentBill = grossBillValue;
        bill.RetentionAmount = grossBillValue * sc.DefaultRetentionPct / 100m;
        bill.TDSAmount = grossBillValue * sc.TDSRate / 100m;
        bill.NetPayable = grossBillValue - bill.RetentionAmount - bill.TDSAmount
            - request.MaterialRecoveryAmount - request.OtherDeductionsAmount;

        // Create retention ledger entry
        db.RetentionLedgers.Add(new RetentionLedger
        {
            ProjectId = request.ProjectId,
            SubcontractorId = request.SubcontractorId,
            RABillId = bill.Id,
            TransactionType = RetentionTransactionType.Deducted,
            Amount = bill.RetentionAmount,
            CreatedByUserId = Guid.Empty, // TODO: get from HttpContext
        });

        db.RABills.Add(bill);
        await db.SaveChangesAsync(ct);

        return await new GetRABillByIdQueryHandler(db).Handle(new GetRABillByIdQuery(bill.Id), ct)
            ?? throw new Exception("RA Bill created but could not reload");
    }
}

// ── Status Workflow ─────────────────────────────────────────────────────────
public record UpdateRABillStatusCommand(Guid Id, RABillStatus NewStatus) : IRequest;

public class UpdateRABillStatusCommandHandler(AppDbContext db) : IRequestHandler<UpdateRABillStatusCommand>
{
    private static readonly Dictionary<RABillStatus, RABillStatus[]> AllowedTransitions = new()
    {
        {RABillStatus.Draft, new[]{RABillStatus.Submitted}},
        {RABillStatus.Submitted, new[]{RABillStatus.Approved, RABillStatus.Draft}},
        {RABillStatus.Approved, new[]{RABillStatus.PaymentProcessed}},
    };

    public async Task Handle(UpdateRABillStatusCommand request, CancellationToken ct)
    {
        var bill = await db.RABills.FindAsync(new object[] { request.Id }, ct)
            ?? throw new KeyNotFoundException("RA Bill not found");

        if (!AllowedTransitions.TryGetValue(bill.Status, out var allowed) || !allowed.Contains(request.NewStatus))
            throw new InvalidOperationException($"Cannot transition from {bill.Status} to {request.NewStatus}");

        bill.Status = request.NewStatus;
        bill.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }
}

// ── Payment Recording ───────────────────────────────────────────────────────
public record RecordPaymentCommand(Guid RABillId, DateTime PaymentDate, decimal AmountPaid,
    string? UTRReference, PaymentMode PaymentMode, string? Remarks) : IRequest;

public class RecordPaymentCommandHandler(AppDbContext db) : IRequestHandler<RecordPaymentCommand>
{
    public async Task Handle(RecordPaymentCommand request, CancellationToken ct)
    {
        var bill = await db.RABills.FindAsync(new object[] { request.RABillId }, ct)
            ?? throw new KeyNotFoundException("RA Bill not found");

        db.Set<RABillPayment>().Add(new RABillPayment
        {
            RABillId = request.RABillId,
            PaymentDate = request.PaymentDate,
            AmountPaid = request.AmountPaid,
            UTRReference = request.UTRReference,
            PaymentMode = request.PaymentMode,
            Remarks = request.Remarks,
            CreatedByUserId = Guid.Empty, // TODO: get from HttpContext
        });

        // Auto-transition to PaymentProcessed if fully paid
        var totalPaid = await db.Set<RABillPayment>()
            .Where(p => p.RABillId == request.RABillId)
            .SumAsync(p => p.AmountPaid, ct) + request.AmountPaid;

        if (totalPaid >= bill.NetPayable && bill.Status == RABillStatus.Approved)
        {
            bill.Status = RABillStatus.PaymentProcessed;
            bill.UpdatedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(ct);
    }
}
