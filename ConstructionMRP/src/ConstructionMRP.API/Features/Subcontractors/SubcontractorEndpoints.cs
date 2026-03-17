using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace ConstructionMRP.API.Features.Subcontractors;

public static class SubcontractorEndpoints
{
    public static void MapSubcontractorEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/v1/subcontractors")
            .RequireAuthorization("Authenticated")
            .WithTags("Subcontractors");

        group.MapGet("/", async (IMediator mediator) =>
        {
            var result = await mediator.Send(new GetSubcontractorsQuery());
            return Results.Ok(new { data = result });
        });

        group.MapPost("/", async ([FromBody] CreateSubcontractorCommand command, IMediator mediator) =>
        {
            var result = await mediator.Send(command);
            return Results.Created($"/api/v1/subcontractors/{result.Id}", new { data = result });
        })
        .RequireAuthorization("AdminOrPM");

        group.MapPut("/{id:guid}", async (Guid id, [FromBody] UpdateSubcontractorCommand command, IMediator mediator) =>
        {
            if (id != command.Id) return Results.BadRequest("ID mismatch");
            var result = await mediator.Send(command);
            return Results.Ok(new { data = result });
        })
        .RequireAuthorization("AdminOrPM");
    }
}

// ── DTOs ────────────────────────────────────────────────────────────────────
public record SubcontractorDto(Guid Id, string Name, string Code, SubcontractorTrade Trade,
    string? GSTIN, string? PAN, string? Phone, string? Email,
    bool IsGSTRegistered, TDSSection TDSSection, decimal TDSRate,
    bool IsPANAvailable, decimal DefaultRetentionPct, int DLPMonths, bool IsActive);

// ── Queries ─────────────────────────────────────────────────────────────────
public record GetSubcontractorsQuery() : IRequest<List<SubcontractorDto>>;

public class GetSubcontractorsQueryHandler(AppDbContext db) : IRequestHandler<GetSubcontractorsQuery, List<SubcontractorDto>>
{
    public async Task<List<SubcontractorDto>> Handle(GetSubcontractorsQuery request, CancellationToken ct)
    {
        var entities = await db.Subcontractors
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync(ct);

        return entities.Select(s => new SubcontractorDto(s.Id, s.Name, s.Code, s.Trade, s.GSTIN, s.PAN, s.Phone, s.Email,
            s.IsGSTRegistered, s.TDSSection, s.TDSRate, s.IsPANAvailable, s.DefaultRetentionPct, s.DLPMonths, s.IsActive))
            .ToList();
    }
}

// ── Commands ────────────────────────────────────────────────────────────────
public record CreateSubcontractorCommand(string Name, string Code, SubcontractorTrade Trade,
    string? GSTIN, string? PAN, string? Address, string? State,
    string? BankName, string? AccountNumber, string? IFSCCode,
    string? ContactName, string? Phone, string? Email,
    bool IsGSTRegistered, decimal DefaultRetentionPct, int DLPMonths) : IRequest<SubcontractorDto>;

public class CreateSubcontractorCommandHandler(AppDbContext db) : IRequestHandler<CreateSubcontractorCommand, SubcontractorDto>
{
    private static readonly Regex GstinRegex = new(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$", RegexOptions.Compiled);

    public async Task<SubcontractorDto> Handle(CreateSubcontractorCommand request, CancellationToken ct)
    {
        // Validate GSTIN format
        if (!string.IsNullOrEmpty(request.GSTIN) && !GstinRegex.IsMatch(request.GSTIN))
            throw new InvalidOperationException("Invalid GSTIN format");

        var isPANAvailable = !string.IsNullOrWhiteSpace(request.PAN);
        var tdsRate = isPANAvailable ? 2m : 20m; // 20% if no PAN

        var sc = new Subcontractor
        {
            Name = request.Name,
            Code = request.Code,
            Trade = request.Trade,
            GSTIN = request.GSTIN,
            PAN = request.PAN,
            Address = request.Address,
            State = request.State,
            BankName = request.BankName,
            AccountNumber = request.AccountNumber,
            IFSCCode = request.IFSCCode,
            ContactName = request.ContactName,
            Phone = request.Phone,
            Email = request.Email,
            IsGSTRegistered = request.IsGSTRegistered,
            IsPANAvailable = isPANAvailable,
            TDSRate = tdsRate,
            DefaultRetentionPct = request.DefaultRetentionPct,
            DLPMonths = request.DLPMonths,
        };

        db.Subcontractors.Add(sc);
        await db.SaveChangesAsync(ct);
        return new SubcontractorDto(sc.Id, sc.Name, sc.Code, sc.Trade, sc.GSTIN, sc.PAN, sc.Phone, sc.Email,
            sc.IsGSTRegistered, sc.TDSSection, sc.TDSRate, sc.IsPANAvailable, sc.DefaultRetentionPct, sc.DLPMonths, sc.IsActive);
    }
}

public record UpdateSubcontractorCommand(Guid Id, string Name, string Code, SubcontractorTrade Trade,
    string? GSTIN, string? PAN, string? Address, string? State,
    string? BankName, string? AccountNumber, string? IFSCCode,
    string? ContactName, string? Phone, string? Email,
    bool IsGSTRegistered, decimal DefaultRetentionPct, int DLPMonths) : IRequest<SubcontractorDto>;

public class UpdateSubcontractorCommandHandler(AppDbContext db) : IRequestHandler<UpdateSubcontractorCommand, SubcontractorDto>
{
    private static readonly Regex GstinRegex = new(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$", RegexOptions.Compiled);

    public async Task<SubcontractorDto> Handle(UpdateSubcontractorCommand request, CancellationToken ct)
    {
        var sc = await db.Subcontractors.FindAsync(new object[] { request.Id }, ct)
            ?? throw new KeyNotFoundException("Subcontractor not found");

        if (!string.IsNullOrEmpty(request.GSTIN) && !GstinRegex.IsMatch(request.GSTIN))
            throw new InvalidOperationException("Invalid GSTIN format");

        var isPANAvailable = !string.IsNullOrWhiteSpace(request.PAN);

        sc.Name = request.Name;
        sc.Code = request.Code;
        sc.Trade = request.Trade;
        sc.GSTIN = request.GSTIN;
        sc.PAN = request.PAN;
        sc.Address = request.Address;
        sc.State = request.State;
        sc.BankName = request.BankName;
        sc.AccountNumber = request.AccountNumber;
        sc.IFSCCode = request.IFSCCode;
        sc.ContactName = request.ContactName;
        sc.Phone = request.Phone;
        sc.Email = request.Email;
        sc.IsGSTRegistered = request.IsGSTRegistered;
        sc.IsPANAvailable = isPANAvailable;
        sc.TDSRate = isPANAvailable ? 2m : 20m;
        sc.DefaultRetentionPct = request.DefaultRetentionPct;
        sc.DLPMonths = request.DLPMonths;
        sc.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync(ct);
        return new SubcontractorDto(sc.Id, sc.Name, sc.Code, sc.Trade, sc.GSTIN, sc.PAN, sc.Phone, sc.Email,
            sc.IsGSTRegistered, sc.TDSSection, sc.TDSRate, sc.IsPANAvailable, sc.DefaultRetentionPct, sc.DLPMonths, sc.IsActive);
    }
}
