using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Store.G02.Services.Abstractions;
using Store.G02.Services.Mapping;
using Store.G02.Services.Mapping.Auth;
using Store.G02.Services.Mapping.Orders;
using Store.G02.Services.Mapping.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services
{
    public static class ApplicationServicesRegistration
    {
        public static IServiceCollection addapplicationservice(this IServiceCollection services, IConfiguration Configuration)
        {

            services.AddAutoMapper(m => m.AddProfile(new ProductProfile(Configuration)));
            services.AddAutoMapper(m => m.AddProfile(new BasketProfile()));
            services.AddAutoMapper(m => m.AddProfile(new OrderProfile()));
            services.AddAutoMapper(m => m.AddProfile(new AuthProfile()));

            services.AddScoped<IServiceManager, ServiceManager>();

            return services;
        }
    }
}
