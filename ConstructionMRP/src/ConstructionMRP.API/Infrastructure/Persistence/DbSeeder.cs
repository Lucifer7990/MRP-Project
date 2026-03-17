using Microsoft.AspNetCore.Identity;
using ConstructionMRP.API.Infrastructure.Persistence;
using ConstructionMRP.Domain.Entities;
using ConstructionMRP.Domain.Enums;

namespace ConstructionMRP.API.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, UserManager<ApplicationUser> userManager, ILogger logger)
    {
        // Ensure DB is created and migrations applied
        await db.Database.EnsureCreatedAsync();

        // Seed Admin user
        const string adminEmail = "admin@mrp.local";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "System Administrator",
                Role = UserRole.Admin,
                IsActive = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
                logger.LogInformation("Seeded Admin user: {Email}", adminEmail);
            else
                logger.LogError("Failed to seed admin: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        // Seed a ProjectManager
        const string pmEmail = "pm@mrp.local";
        if (await userManager.FindByEmailAsync(pmEmail) == null)
        {
            var pm = new ApplicationUser
            {
                UserName = pmEmail,
                Email = pmEmail,
                EmailConfirmed = true,
                FullName = "Project Manager",
                Role = UserRole.ProjectManager,
                IsActive = true
            };
            await userManager.CreateAsync(pm, "Manager@123");
        }

        // Seed a SiteEngineer
        const string seEmail = "engineer@mrp.local";
        if (await userManager.FindByEmailAsync(seEmail) == null)
        {
            var se = new ApplicationUser
            {
                UserName = seEmail,
                Email = seEmail,
                EmailConfirmed = true,
                FullName = "Site Engineer",
                Role = UserRole.SiteEngineer,
                IsActive = true
            };
            await userManager.CreateAsync(se, "Engineer@123");
        }
    }
}
