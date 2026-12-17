using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC_GymManagement.Contexts;
using MVC_GymManagement.DataSeeding;
using MVC_GymManagement.Entities.Identity;

namespace MVC_GymManagement.Extensions
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if (pending.Count > 0)
            {
                logger.LogInformation($"Apply {pending.Count} Migrations");

                await dbContext.Database.MigrateAsync();
            }

            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");

            await GynDataSeeding.SeedDataAsync(dbContext, seedPath, logger);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await IdentityDataSeeding.SeedIdentityAsync(userManager, roleManager, logger);
        }
    }
}
