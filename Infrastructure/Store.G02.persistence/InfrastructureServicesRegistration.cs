using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Store.G02.Domain.Contracts;
using Store.G02.persistence.Data.Contexts;
using Store.G02.persistence.Identity.Contexts;
using Store.G02.persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.persistence
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection Addinfrastructureservices(this IServiceCollection services, IConfiguration Configuration)
        {

            services.AddDbContext<StoreDbContext>(
                o =>
                {
                    o.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
                });
            services.AddDbContext<IdentityStoreDbContext>(
                o =>
                {
                    o.UseSqlServer(Configuration.GetConnectionString("IdentityConnection"));
                });

            services.AddScoped<IDinitializer, Dbinitializer>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IBasketRepo, BasketRepo>();
            services.AddScoped<ICacheRepo, CacheRepo>();
            services.AddSingleton<IConnectionMultiplexer>(
                (serviceProvider) =>
                {
                    return ConnectionMultiplexer.Connect(Configuration.GetConnectionString("Redis")!);
                });
            return services;
        }
    }
}
