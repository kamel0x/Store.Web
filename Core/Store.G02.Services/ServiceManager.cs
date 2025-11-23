using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities.Identity;
using Store.G02.Services.Abstractions;
using Store.G02.Services.Abstractions.Auth;
using Store.G02.Services.Abstractions.Cache;
using Store.G02.Services.Abstractions.Orders;
using Store.G02.Services.Abstractions.Payments;
using Store.G02.Services.Abstractions.Products;
using Store.G02.Services.Auth;
using Store.G02.Services.Cache;
using Store.G02.Services.Orders;
using Store.G02.Services.Payments;
using Store.G02.Services.Products;
using Store.G02.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services
{
    public class ServiceManager(IUnitOfWork _uow, IMapper _map, IBasketRepo bas, ICacheRepo cache,
        UserManager<AppUser> _usermanager, IOptions<JwtOptions> opt  ,IConfiguration config) : IServiceManager
    {
        public IProductService ProductService { get; } = new ProductService(_uow, _map);

        public IBasketService BasketService { get; } = new BasketService(bas, _map);

        public ICacheService CacheService { get; } = new CacheService(cache);

        public IAuthService AuthService { get; } = new AuthService(_usermanager, opt /*config*/, _map);

        public IOrderService OrderService { get; } = new OrderService(_uow, _map, bas);

        public IPaymentService PaymentService { get; } = new PaymentService (bas, _uow, config, _map);
    }
}
