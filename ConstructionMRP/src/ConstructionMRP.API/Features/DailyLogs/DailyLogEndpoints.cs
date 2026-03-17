using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConstructionMRP.API.Features.DailyLogs;

public static class DailyLogEndpoints
{
    public static void MapDailyLogEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/daily-logs")
            .RequireAuthorization("FieldAccess")
            .WithTags("DailyLogs");

        group.MapGet("/", async (Guid projectId, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetDailyLogsQuery(projectId));
            return Results.Ok(new { data = result });
        });

        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var result = await mediator.Send(new GetDailyLogByIdQuery(id));
            return result == null ? Results.NotFound() : Results.Ok(new { data = result });
        });

        group.MapPost("/", async ([FromBody] CreateDailyLogCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Created($"/api/v1/daily-logs/{result.Id}", new { data = result });
        });
    }
}

// ── DTOs ────────────────────────────────────────────────────────────────────
public record LaborAttendanceDto(Guid Id, string LaborCategory, int HeadCount, string? ContractorName, string? Remarks);
public record WorkProgressDto(Guid Id, Guid BOQItemId, string BOQItemName, decimal QuantityExecutedToday, decimal CumulativeQuantity, string? Remarks);
public record DailyLogDto(Guid Id, Guid ProjectId, DateTime LogDate, Weather Weather,
    string? GeneralRemarks, string? SafetyObservations,
    List<LaborAttendanceDto> LaborAttendances, List<WorkProgressDto> WorkProgressEntries);

public record CreateLaborAttendanceRequest(string LaborCategory, int HeadCount, string? ContractorName, string? Remarks);
public record CreateWorkProgressRequest(Guid BOQItemId, decimal QuantityExecutedToday, string? Remarks);

// ── Queries ─────────────────────────────────────────────────────────────────
public record GetDailyLogsQuery(Guid ProjectId) : IRequest<List<DailyLogDto>>;
public record GetDailyLogByIdQuery(Guid Id) : IRequest<DailyLogDto?>;

public class GetDailyLogsQueryHandler(AppDbContext db) : IRequestHandler<GetDailyLogsQuery, List<DailyLogDto>>
{
    public async Task<List<DailyLogDto>> Handle(GetDailyLogsQuery request, CancellationToken ct)
    {
        return await db.DailyLogHeaders
            .Where(d => d.ProjectId == request.ProjectId)
            .Include(d => d.LaborAttendances)
            .Include(d => d.WorkProgressEntries).ThenInclude(w => w.BOQItem)
            .OrderByDescending(d => d.LogDate)
            .Select(d => new DailyLogDto(d.Id, d.ProjectId, d.LogDate, d.Weather,
                d.GeneralRemarks, d.SafetyObservations,
                d.LaborAttendances.Where(l => !l.IsDeleted).Select(l => new LaborAttendanceDto(l.Id, l.LaborCategory, l.HeadCount, l.ContractorName, l.Remarks)).ToList(),
                d.WorkProgressEntries.Where(w => !w.IsDeleted).Select(w => new WorkProgressDto(w.Id, w.BOQItemId, w.BOQItem.Description, w.QuantityExecutedToday, w.CumulativeQuantity, w.Remarks)).ToList()
            )).ToListAsync(ct);
    }
}

public class GetDailyLogByIdQueryHandler(AppDbContext db) : IRequestHandler<GetDailyLogByIdQuery, DailyLogDto?>
{
    public async Task<DailyLogDto?> Handle(GetDailyLogByIdQuery request, CancellationToken ct)
    {
        var d = await db.DailyLogHeaders
            .Include(d => d.LaborAttendances)
            .Include(d => d.WorkProgressEntries).ThenInclude(w => w.BOQItem)
            .FirstOrDefaultAsync(d => d.Id == request.Id, ct);

        if (d == null) return null;

        return new DailyLogDto(d.Id, d.ProjectId, d.LogDate, d.Weather,
            d.GeneralRemarks, d.SafetyObservations,
            d.LaborAttendances.Where(l => !l.IsDeleted).Select(l => new LaborAttendanceDto(l.Id, l.LaborCategory, l.HeadCount, l.ContractorName, l.Remarks)).ToList(),
            d.WorkProgressEntries.Where(w => !w.IsDeleted).Select(w => new WorkProgressDto(w.Id, w.BOQItemId, w.BOQItem.Description, w.QuantityExecutedToday, w.CumulativeQuantity, w.Remarks)).ToList()
        );
    }
}

// ── Commands ────────────────────────────────────────────────────────────────
public record CreateDailyLogCommand(Guid ProjectId, DateTime LogDate, Weather Weather,
    string? GeneralRemarks, string? SafetyObservations,
    List<CreateLaborAttendanceRequest> LaborAttendances,
    List<CreateWorkProgressRequest> WorkProgressEntries) : IRequest<DailyLogDto>;

public class CreateDailyLogCommandHandler(AppDbContext db) : IRequestHandler<CreateDailyLogCommand, DailyLogDto>
{
    public async Task<DailyLogDto> Handle(CreateDailyLogCommand request, CancellationToken ct)
    {
        // Enforce 1 log per project per date
        var dateOnly = request.LogDate.Date;
        var existing = await db.DailyLogHeaders
            .AnyAsync(d => d.ProjectId == request.ProjectId && d.LogDate.Date == dateOnly, ct);
        if (existing)
            throw new InvalidOperationException($"A daily log already exists for this project on {dateOnly:yyyy-MM-dd}");

        var header = new DailyLogHeader
        {
            ProjectId = request.ProjectId,
            LogDate = dateOnly,
            Weather = request.Weather,
            GeneralRemarks = request.GeneralRemarks,
            SafetyObservations = request.SafetyObservations,
        };

        foreach (var la in request.LaborAttendances)
        {
            header.LaborAttendances.Add(new LaborAttendance
            {
                LaborCategory = la.LaborCategory,
                HeadCount = la.HeadCount,
                ContractorName = la.ContractorName,
                Remarks = la.Remarks,
            });
        }

        foreach (var wp in request.WorkProgressEntries)
        {
            // Get the previous cumulative qty for this BOQ item
            var prevCumulative = await db.Set<WorkProgress>()
                .Where(w => w.BOQItemId == wp.BOQItemId && !w.IsDeleted)
                .OrderByDescending(w => w.CreatedAt)
                .Select(w => (decimal?)w.CumulativeQuantity)
                .FirstOrDefaultAsync(ct) ?? 0m;

            header.WorkProgressEntries.Add(new WorkProgress
            {
                BOQItemId = wp.BOQItemId,
                QuantityExecutedToday = wp.QuantityExecutedToday,
                CumulativeQuantity = prevCumulative + wp.QuantityExecutedToday,
                Remarks = wp.Remarks,
            });
        }

        db.DailyLogHeaders.Add(header);
        await db.SaveChangesAsync(ct);

        return await new GetDailyLogByIdQueryHandler(db).Handle(new GetDailyLogByIdQuery(header.Id), ct)
            ?? throw new Exception("Daily log created but could not reload");
    }
}
