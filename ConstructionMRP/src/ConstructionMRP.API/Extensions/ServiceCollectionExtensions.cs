using System.Security.Cryptography;
using ConstructionMRP.API.Common.Behaviors;
using ConstructionMRP.API.Infrastructure;
using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Interfaces;
using FluentValidation;
using Hangfire;
using Hangfire.SQLite;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ConstructionMRP.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        // ─── EF Core SQLite ─────────────────────────────────────────────────────────────
        services.AddDbContext<AppDbContext>(opts =>
            opts.UseSqlite(configuration.GetConnectionString("DefaultConnection") ?? "Data Source=app.db"));

        // ─── ASP.NET Core Identity ───────────────────────────────────────────────────
        services.AddIdentityCore<ApplicationUser>(opts =>
        {
            opts.Password.RequireDigit = true;
            opts.Password.RequiredLength = 8;
            opts.Password.RequireUppercase = true;
            opts.Password.RequireNonAlphanumeric = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // ─── JWT Authentication ──────────────────────────────────────────────────────
        var rsa = RSA.Create(2048);
        var privateKeyPath = configuration["Jwt:PrivateKeyPath"];
        if (privateKeyPath != null && File.Exists(privateKeyPath))
        {
            rsa.ImportFromPem(File.ReadAllText(privateKeyPath));
        }
        else if (privateKeyPath != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(privateKeyPath)!);
            File.WriteAllText(privateKeyPath, rsa.ExportRSAPrivateKeyPem());
        }

        var rsaKey = new RsaSecurityKey(rsa);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
                opts.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["Jwt:Audience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    IssuerSigningKey = rsaKey
                };
                opts.Events = new JwtBearerEvents
                {
                    OnMessageReceived = ctx =>
                    {
                        var path = ctx.HttpContext.Request.Path;
                        if (path.StartsWithSegments("/hubs"))
                        {
                            var token = ctx.Request.Query["access_token"];
                            if (!string.IsNullOrEmpty(token)) ctx.Token = token;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

        // ─── Authorization Policies ──────────────────────────────────────────────────
        services.AddAuthorizationBuilder()
            .AddPolicy("AdminOnly", p => p.RequireRole("Admin"))
            .AddPolicy("AdminOrPM", p => p.RequireRole("Admin", "ProjectManager"))
            .AddPolicy("FieldAccess", p => p.RequireRole("Admin", "ProjectManager", "SiteEngineer"))
            .AddPolicy("BillingAccess", p => p.RequireRole("Admin", "BillingClerk"))
            .AddPolicy("Authenticated", p => p.RequireAuthenticatedUser());

        // ─── MediatR ──────────────────────────────────────────────────────────────
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        // ─── FluentValidation ────────────────────────────────────────────────────────
        services.AddValidatorsFromAssembly(typeof(Program).Assembly);

        // ─── AutoMapper ──────────────────────────────────────────────────────────────
        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(Program).Assembly));

        // ─── Hangfire ────────────────────────────────────────────────────────────────
        services.AddHangfire(cfg => cfg
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSQLiteStorage("Data Source=hangfire.db;"));
        services.AddHangfireServer();

        // ─── SignalR ─────────────────────────────────────────────────────────────────
        services.AddSignalR();

        // ─── Application Services ────────────────────────────────────────────────────
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        // ─── CORS ─────────────────────────────────────────────────────────────────────
        services.AddCors(opts => opts.AddPolicy("Frontend", p =>
            p.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://localhost:3000")
             .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

        // ─── OpenAPI & Problem Details ───────────────────────────────────────────────
        services.AddOpenApi();
        services.AddProblemDetails();

        return services;
    }
}
