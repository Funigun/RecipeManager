using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RecipeManager.Api.Shared.Contracts.Authorization;
using RecipeManager.Identity.Api.Domain;
using RecipeManager.Identity.Api.Persistance;

namespace RecipeManager.Unit.Tests.IdentityApi;

public class DatabaseServiceTests
{
    [Fact]
    public async Task InitDatabase_SeedsAdminAndRolesIdempotently()
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentityCore<User>()
                .AddRoles<Role>()
                .AddEntityFrameworkStores<AppDbContext>();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AdminUser:UserName"] = "initial-admin",
                ["AdminUser:Email"] = "admin@example.test",
                ["AdminUser:Password"] = "Test-Only-Password123!",
            })
            .Build());

        await using ServiceProvider provider = services.BuildServiceProvider();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        UserManager<User> userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        ILogger<DatabaseService> logger = scope.ServiceProvider.GetRequiredService<ILogger<DatabaseService>>();
        IConfiguration configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        DatabaseService databaseService = new(dbContext, userManager, configuration, logger);

        await databaseService.InitDatabase();
        await databaseService.InitDatabase();

        User admin = Assert.IsType<User>(await userManager.FindByEmailAsync("admin@example.test"));
        Assert.True(await userManager.IsInRoleAsync(admin, UserRoles.Admin));
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        Assert.Equal(1, await dbContext.Users.CountAsync(cancellationToken));
        Assert.Equal(UserRoles.AllRoles.Count(), await dbContext.Roles.CountAsync(cancellationToken));
    }

    [Fact]
    public async Task InitDatabase_ThrowsWhenAdminConfigurationIsIncomplete()
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentityCore<User>()
                .AddRoles<Role>()
                .AddEntityFrameworkStores<AppDbContext>();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AdminUser:UserName"] = "initial-admin",
            })
            .Build());

        await using ServiceProvider provider = services.BuildServiceProvider();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();
        DatabaseService databaseService = new(
            scope.ServiceProvider.GetRequiredService<AppDbContext>(),
            scope.ServiceProvider.GetRequiredService<UserManager<User>>(),
            scope.ServiceProvider.GetRequiredService<IConfiguration>(),
            scope.ServiceProvider.GetRequiredService<ILogger<DatabaseService>>());

        await Assert.ThrowsAsync<InvalidOperationException>(databaseService.InitDatabase);
    }
}
