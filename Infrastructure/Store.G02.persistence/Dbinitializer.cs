using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities.Identity;
using Store.G02.Domain.Entities.Orders;
using Store.G02.Domain.Entities.Products;
using Store.G02.persistence.Data.Contexts;
using Store.G02.persistence.Identity.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Store.G02.persistence
{
    public class Dbinitializer(StoreDbContext _cont, IdentityStoreDbContext _identity, 
        UserManager<AppUser> _usermanager, RoleManager<IdentityRole> _rolemanager) : IDinitializer
    {
       
        public async Task InitializeAsync()
        {

            if (_cont.Database.GetPendingMigrationsAsync().GetAwaiter().GetResult().Any())
            {
                await _cont.Database.MigrateAsync();
            }
            //C:\Users\ahmed\source\repos\Store.G02\Infrastructure\Store.G02.persistence\Data\DataSeeding\brands.json


            if (!_cont.ProductBrands.Any())
            {
                var brandsdata = await File.ReadAllTextAsync(@"..\Infrastructure\Store.G02.persistence\Data\DataSeeding\brands.json");

                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsdata);

                if (brands is not null && brands.Count > 0)
                {
                    await _cont.ProductBrands.AddRangeAsync(brands);
                }
            }
            if (!_cont.DeliveryMethod.Any())
            {
                var deliverydata = await File.ReadAllTextAsync(@"..\Infrastructure\Store.G02.persistence\Data\DataSeeding\delivery.json");

                var deliverymethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(deliverydata);

                if (deliverymethods is not null && deliverymethods.Count > 0)
                {
                    await _cont.DeliveryMethod.AddRangeAsync(deliverymethods);
                }
            }
            if (!_cont.ProductTypes.Any())
            {
                var typesdata = await File.ReadAllTextAsync(@"..\Infrastructure\Store.G02.persistence\Data\DataSeeding\types.json");

                var types = JsonSerializer.Deserialize<List<ProductType>>(typesdata);

                if (types is not null && types.Count > 0) 
                {
                    await _cont.ProductTypes.AddRangeAsync(types);
                }
            }
            if (!_cont.Products.Any())
            {
                var productsdata = await File.ReadAllTextAsync(@"..\Infrastructure\Store.G02.persistence\Data\DataSeeding\products.json");

                var products = JsonSerializer.Deserialize<List<Product>>(productsdata);

                if (products is not null && products.Count > 0)
                {
                    await _cont.Products.AddRangeAsync(products);
                }
            }

            await _cont.SaveChangesAsync();

        }

        public async Task InitializeIdentityAsync()
        {
            if (_identity.Database.GetPendingMigrationsAsync().GetAwaiter().GetResult().Any())
            {
                await _identity.Database.MigrateAsync();
            }
            if(! _identity.Roles.Any())
            {
                await _rolemanager.CreateAsync(new IdentityRole() { Name = "SuperAdmin" });
                await _rolemanager.CreateAsync(new IdentityRole() { Name = "Admin" });
            }
            if(! _identity.Users.Any())
            {
                var superadmin = new AppUser()
                {
                    UserName = "SuperAdmin",
                    DisplayName = "SuperAdmin",
                    Email = "SuperAdmin@gmail.com",
                    PhoneNumber = "01234567891"
                };
                var admin = new AppUser()
                {
                    UserName = "Admin",
                    DisplayName = "Admin",
                    Email = "Admin@gmail.com",
                    PhoneNumber = "01234567891"
                };
                await _usermanager.CreateAsync(superadmin, "P@ssW0rd");
                await _usermanager.CreateAsync(admin, "P@ssW0rd");

                await _usermanager.AddToRoleAsync(superadmin, "SuperAdmin");
                await _usermanager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}
