using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Shared.Contracts.Authorization;
using RecipeManager.Identity.Api.Domain;

namespace RecipeManager.Identity.Api.Persistance;

public class DatabaseService(
    AppDbContext dbContext,
    UserManager<User> userManager,
    IConfiguration configuration,
    ILogger<DatabaseService> logger)
{
    public async Task InitDatabase()
    {
        await SeedRoles();
        await SeedAdminUser();
    }

    private async Task SeedRoles()
    {
        HashSet<string?> existingRoleNames = await dbContext.Roles
                                                           .Select(role => role.Name)
                                                           .ToHashSetAsync();
        IEnumerable<string> missingRoles = UserRoles.AllRoles
                                                   .Where(roleName => !existingRoleNames.Contains(roleName));

        if (missingRoles.Any())
        {
            IEnumerable<Role> rolesToAdd = missingRoles.Select(roleName => new Role { Name = roleName, NormalizedName = roleName.ToUpperInvariant() });

            await dbContext.Roles.AddRangeAsync(rolesToAdd);
            await dbContext.SaveChangesAsync();
        }
    }

    private async Task SeedAdminUser()
    {
        string? userName = configuration["AdminUser:UserName"];
        string? email = configuration["AdminUser:Email"];
        string? password = configuration["AdminUser:Password"];

        if (string.IsNullOrWhiteSpace(userName) &&
            string.IsNullOrWhiteSpace(email) &&
            string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Admin user seeding skipped because AdminUser configuration is not set");
            return;
        }

        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Admin user seeding requires AdminUser:UserName, AdminUser:Email, and AdminUser:Password");
        }

        User? adminUser = await userManager.FindByEmailAsync(email);
        User? userWithName = await userManager.FindByNameAsync(userName);

        if (adminUser is not null && adminUser.UserName != userName)
        {
            throw new InvalidOperationException("The configured admin email belongs to a different username");
        }

        if (adminUser is null && userWithName is not null)
        {
            throw new InvalidOperationException("The configured admin username belongs to a different email");
        }

        if (adminUser is null)
        {
            adminUser = new User
            {
                UserName = userName,
                Email = email,
            };

            IdentityResult createResult = await userManager.CreateAsync(adminUser, password);
            EnsureSucceeded(createResult, "create the configured admin user");
        }

        if (!await userManager.IsInRoleAsync(adminUser, UserRoles.Admin))
        {
            IdentityResult roleResult = await userManager.AddToRoleAsync(adminUser, UserRoles.Admin);
            EnsureSucceeded(roleResult, "assign the Admin role to the configured admin user");
        }

        static void EnsureSucceeded(IdentityResult result, string operation)
        {
            if (!result.Succeeded)
            {
                string errors = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Failed to {operation}: {errors}");
            }
        }
    }
}
