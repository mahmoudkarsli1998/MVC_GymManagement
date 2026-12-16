using Microsoft.AspNetCore.Identity;
using MVC_GymManagement.Entities.Identity;

namespace MVC_GymManagement.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,
            ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!userManager.Users.Any()) 
            {
                var superAdmin = new ApplicationUser
                {
                    FirstName = "Mahmoud",
                    LastName = "Al Karsli",
                    UserName = "MahmoudAlKarsli",
                    Email = "mahmoudkarsli@gmail.com",
                    PhoneNumber = "01144357587"
                };
                var admin = new ApplicationUser
                {
                    FirstName = "Mahmoud",
                    LastName = "Hassan",
                    UserName = "MahmoudHassan",
                    Email = "mahmoudhassanalkarsli@gmail.com",
                    PhoneNumber = "01037654652"
                };

                await CreateUserAsync(userManager, superAdmin, "Password@123@Mm456", "SuperAdmin", logger);
                await CreateUserAsync(userManager, admin, "Password@123@Mm456", "Admin", logger);

            }
        }

        private static async Task CreateUserAsync(UserManager<ApplicationUser> userManager, ApplicationUser user,
            string password, string role, ILogger logger)
        {
            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded) result = await userManager.AddToRoleAsync(user, role);

            if (result.Succeeded)
                logger.LogInformation("Seeded user {Email} as {Role}", user.Email, role);
            else
                logger.LogError("Seeding user {Email} failed: {Errors}", user.Email,
                    string.Join(" ", result.Errors.Select(e => e.Description)));
        }
    }
}
