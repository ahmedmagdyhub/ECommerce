using ECommerce.Presistance.Data.DBContexts;
using ECommerce.Presistance.IdentityData.DataSeed;
using ECommerce.Presistance.IdentityData.Dbcontext;
using ECommercee.Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Threading.Tasks;

namespace ECommerceWep.Extentions
{
    public static  class WepApplicationRegestration
    {
        public static async Task<WebApplication> MigrationDataAsync(this WebApplication app)
        {
       await     using var scope = app.Services.CreateAsyncScope();
            var dbcontextservice = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var pendingmigrations = await dbcontextservice.Database.GetPendingMigrationsAsync();
            if (pendingmigrations.Any())
              await   dbcontextservice.Database.MigrateAsync();

            return app;
        }

        public static async Task<WebApplication> MigrationIdentityDataAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbcontextservice = scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();
            var pendingmigrations = await dbcontextservice.Database.GetPendingMigrationsAsync();
            if (pendingmigrations.Any())
                await dbcontextservice.Database.MigrateAsync();

            return app;
        }
        public static async Task<WebApplication> SeedDataAsync(this WebApplication app) 
        { 
        
                await   using var scope = app .Services.CreateAsyncScope();
            var DataInitializerservice = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Default");
         await   DataInitializerservice.InitializeAsync();
            return app;
        
        
        }

        public static async Task<WebApplication> SeedIdentityDataAsync(this WebApplication app)
        {

            await using var scope = app.Services.CreateAsyncScope();
            var DataInitializerservice = scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Identity");
            await DataInitializerservice.InitializeAsync();
            return app;


        }
    }
}
