using AeroManage.Constants;
using AeroManage.Models;
using Microsoft.AspNetCore.Identity;

namespace AeroManage.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, bool seedDemoUsers)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var config = sp.GetRequiredService<IConfiguration>();

        try
        {
            foreach (var role in Roles.All)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var email = config["SeedAdmin:Email"];
            var password = config["SeedAdmin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("SeedAdmin:Email / SeedAdmin:Password not found in User Secrets. No admin account was created.");
                return;
            }

            await EnsureUserAsync(userManager, logger, email, password, "System", "Administrator", Roles.Administrator);

            if (seedDemoUsers)
            {
                await EnsureUserAsync(userManager, logger, "staff@aeromanage.test", password, "Kabelo", "Maseko", Roles.AirportStaff);
                await EnsureUserAsync(userManager, logger, "csr@aeromanage.test", password, "Zanele", "Ndlovu", Roles.CustomerService);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Seeding failed. Make sure Update-Database has been run.");
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager, ILogger logger,
        string email, string password, string firstName, string lastName, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
                IsActive = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                logger.LogError("Could not create {Email}: {Errors}", email,
                    string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
            await userManager.AddToRoleAsync(user, role);
    }
}