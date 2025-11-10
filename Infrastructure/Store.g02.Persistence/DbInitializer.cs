using Microsoft.EntityFrameworkCore;
using Store.Domain.Contracts;
using Store.Domain.Entities.Products;
using Store.g02.Persistence.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Store.g02.Persistence
{
    public class DbInitializer(StoreDbcontext _context) : IDbInitializer
    {
        public async Task InitializerAsync()
        {
            if (_context.Database.GetPendingMigrations().Any())
            {
                _context.Database.Migrate();
            }

            var brand = await File.ReadAllTextAsync(@"..\Infrastructure\Store.g02.Persistence\Data\DataSeeding\brands.json");
            var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brand);
            if (brands == null || !brands.Any())
            {
                throw new InvalidOperationException("error");
            }
            var ExitingId =await _context.Brand.Select(b => b.Id).ToListAsync();
            var NewBrand =  brands.Where(p=>!ExitingId.Contains(p.Id)).ToList();
            if (NewBrand.Any()&& NewBrand.Count>0)
            {
                _context.Brand.AddRange(NewBrand);
            }

            var type = await File.ReadAllTextAsync(@"..\Infrastructure\Store.g02.Persistence\Data\DataSeeding\types.json");
            var typesfromjson = JsonSerializer.Deserialize<List<ProductType>>(type);
            if (typesfromjson == null || !typesfromjson.Any())
            {
                throw new InvalidOperationException("error");
            }
            var ExitingTypeId = await _context.Types.Select(t=>t.Id).ToListAsync();
            var NewType =  typesfromjson.Where(t => !ExitingTypeId.Contains(t.Id)).ToList();
            if (NewType.Any())
            {
                await _context.Types.AddRangeAsync(NewType);
            }

            var products =await File.ReadAllTextAsync(@"..\Infrastructure\Store.g02.Persistence\Data\DataSeeding\products.json");
            var ProductFromJson = JsonSerializer.Deserialize<List<Product>>(products);
            if (ProductFromJson == null || !ProductFromJson.Any())
            {
                throw new InvalidOperationException("error");
            }
            var ExitingProductId =await _context.products.Select(p=>p.Id).ToListAsync();
            var NewProduct = ProductFromJson.Where(p =>! ExitingProductId.Contains(p.Id)).ToList();
            if (NewProduct.Any())
            {
                await _context.products.AddRangeAsync(NewProduct);
            }
            await _context.SaveChangesAsync();

        }
    }
}



