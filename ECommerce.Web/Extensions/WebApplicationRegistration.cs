using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Web.Extensions
{
    public static class WebApplicationRegistration
    {
        public async static Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbcontextService = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var pendingMigrations = await dbcontextService.Database.GetPendingMigrationsAsync();
            if ( pendingMigrations.Any())
            {
               await dbcontextService.Database.MigrateAsync();
            }
            return app;
        }
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dataInitializerService = scope.ServiceProvider.GetRequiredService<IDataInitializer>();
            await dataInitializerService.InitializeAsync();
            return app;
        }

    }

}
