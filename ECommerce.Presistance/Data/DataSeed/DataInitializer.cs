using ECommerce.Presistance.Data.DBContexts;
using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity;
using ECommercee.Domain.Entity.OrderModule;
using ECommercee.Domain.Entity.ProductModule;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Presistance.Data.DataSeed
{
    public class DataInitializer(StoreDbContext dbContext) : IDataInitializer
    {
        private readonly StoreDbContext _dbContext = dbContext;

        
        public async Task InitializeAsync()
        {
            try 
            {
                var hasproduct =  await _dbContext.Products.AnyAsync();
                var hasbrands = await _dbContext.ProductBrands.AnyAsync();
                var hastypes =await _dbContext.ProductTypes.AnyAsync();
                var hasdeliverymethod = await _dbContext.Set<DeliveryMethod>().AnyAsync();
                if (hasproduct && hasbrands && hastypes && hasdeliverymethod) return;
                if (!hasbrands)

              await      SeedDataFromJson<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                await _dbContext.SaveChangesAsync();


                if (!hastypes)

               await     SeedDataFromJson<ProductType, int>("types.json", _dbContext.ProductTypes);
             await   _dbContext.SaveChangesAsync();


                if (!hasproduct)

              await      SeedDataFromJson<Product, int>("products.json", _dbContext.Products);
             await   _dbContext.SaveChangesAsync();

                if (!hasdeliverymethod)
                    await SeedDataFromJson<DeliveryMethod, int>("delivery.json", _dbContext.Set<DeliveryMethod>());
                await _dbContext.SaveChangesAsync();    
            }
            catch (Exception ex)
            {
                Console.WriteLine( $"Error {ex} from data seed");
            }

        }

        private async Task SeedDataFromJson<T,TKey>(string Filename, DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            var FilePath = @"..\ECommerce.Presistance\Data\DataSeed\JSONFiles\" + Filename;
            if (!File.Exists(FilePath)) throw new FileNotFoundException($"File {Filename} is not exist");
            try
            {
                using var datastream= File.OpenRead(FilePath);
                var data = await JsonSerializer.DeserializeAsync<List<T>>(datastream,new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive= true
                });
                if (data is not null) 
                { 
                   await dbset.AddRangeAsync(data);
                }
            }
            catch(Exception ex) 
            {
                Console.WriteLine($" Error While Reading JsonFile {ex} ");
            }

        }
    }
}
