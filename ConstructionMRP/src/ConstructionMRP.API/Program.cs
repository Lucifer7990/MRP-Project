using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ConstructionMRP.API.Common.Middleware;
using ConstructionMRP.API.Features.Auth;
using ConstructionMRP.API.Features.Projects;
using ConstructionMRP.API.Features.Projects.BOQ;
using ConstructionMRP.API.Features.Materials;
using ConstructionMRP.API.Features.Users;
using ConstructionMRP.API.Features.GRN;
using ConstructionMRP.API.Features.Suppliers;
using ConstructionMRP.API.Features.MaterialIssues;
using ConstructionMRP.API.Features.DailyLogs;
using ConstructionMRP.API.Features.Subcontractors;
using ConstructionMRP.API.Features.Billing;
using ConstructionMRP.API.Features.Reports;
using ConstructionMRP.API.Features.Dashboard;
using ConstructionMRP.API.Hubs;
using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using ConstructionMRP.API.Extensions;
using Hangfire;

// ─── Serilog Bootstrap ───────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .Enrich.FromLogContext()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console()
    .Enrich.FromLogContext());

// ─── Configure Services ───────────────────────────────────────────────────────
builder.Services.AddApplicationServices(builder.Configuration, builder.Environment);

builder.Services.ConfigureHttpJsonOptions(opts =>
{
    opts.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

// ─── Middleware Pipeline ─────────────────────────────────────────────────────
app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

// ─── Hangfire Dashboard ───────────────────────────────────────────────────────
app.UseHangfireDashboard("/hangfire");

// ─── SignalR Hub ─────────────────────────────────────────────────────────────
app.MapHub<SyncHub>("/hubs/sync").RequireAuthorization();

// ─── API Endpoints ───────────────────────────────────────────────────────────
app.MapAuthEndpoints();
app.MapUserEndpoints();
app.MapProjectEndpoints();
app.MapBOQEndpoints();
app.MapMaterialEndpoints();
app.MapGRNEndpoints();
app.MapSupplierEndpoints();
app.MapMaterialIssueEndpoints();
app.MapDailyLogEndpoints();
app.MapSubcontractorEndpoints();
app.MapRABillEndpoints();
app.MapReportEndpoints();
app.MapDashboardEndpoints();

// ─── Health check ────────────────────────────────────────────────────────────
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

// ─── DB Migration + Seed ─────────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db, userManager, logger);
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Error during DB migration/seed");
    }
}

app.Run();
