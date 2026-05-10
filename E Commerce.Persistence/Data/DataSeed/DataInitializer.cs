using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext _dbContext;
        public DataInitializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task InitializeAsync()
        {
            try
            {
                var HasProducts = await _dbContext.Products.AnyAsync();
                var HasBrands = await _dbContext.ProductBrands.AnyAsync(); 
                var HasTypes = await _dbContext.ProductTypes.AnyAsync();
                if (HasProducts && HasBrands && HasTypes) return;
                if (!HasBrands)
                {
                    await SeedDataFromJsonAsync<ProductBrand, int>("brands.json",_dbContext.ProductBrands);
                }

                if (!HasTypes) 
                { 
                   await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);
                }
                await _dbContext.SaveChangesAsync();

                if (!HasProducts)
                {
                   await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);
                }
                await _dbContext.SaveChangesAsync();

            }
            catch(Exception ex) 
            {
                Console.WriteLine($"Error While Seeding Data : {ex}");

            }
            
        }
        private async Task SeedDataFromJsonAsync<T, TKey>(string fileName, DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            // Get the current directory (ECommerce.Web)
            var currentDirectory = Directory.GetCurrentDirectory();

            // Go up one level to the solution directory, then navigate to the Persistence project
            var filePath = Path.GetFullPath(Path.Combine(currentDirectory, "..", "E-Commerce.Persistence", "Data", "DataSeed", "JSONFiles", fileName));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            try
            {
                using var dataStream = File.OpenRead(filePath);
                var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStream, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data != null)
                {
                    await dbset.AddRangeAsync(data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error While Reading JSON File : {ex}");
            }
        }

        //private async Task SeedDataFromJsonAsync<T, TKey>(string fileName, DbSet<T> dbset) where T : BaseEntity<TKey>
        //{
        //    var FilePath = @"..\E-Commerce.Persistence\Data\DataSeed\JSONFiles\" + fileName;
        //    if (!File.Exists(FilePath)) throw new FileNotFoundException($"File not found: {FilePath}");
        //    try
        //    {
        //        using var dataStream = File.OpenRead(FilePath);
        //        var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStream, new JsonSerializerOptions()
        //        {
        //            PropertyNameCaseInsensitive = true
        //        });
        //        if (data != null)
        //        {
        //           await dbset.AddRangeAsync(data);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        {
        //            Console.WriteLine($"Error While Reading JSON File : {ex}");

        //        }


        //    }
        //}
    }
}
