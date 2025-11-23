using AutoMapper;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities;
using Store.G02.Domain.Exceptions;
using Store.G02.Services.Abstractions;
using Store.G02.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services
{
    public class BasketService(IBasketRepo basketrepo, IMapper map) : IBasketService
    {
        public async Task<BasketDto?> GetBasketAsync(string id)
        {
            var basket = await basketrepo.GetBasketAsync(id);
            if (basket is null) throw new BasketNotFoundException(id);
            var result = map.Map<BasketDto>(basket);    
            return result;
        }

        public async Task<BasketDto?> UpdateBasketAsync(BasketDto basketdto, TimeSpan duration)
        {
            var basket = map.Map<CustomerBasket>(basketdto);
            basket = await basketrepo.UpdateBasketAsync(basket, duration);
            if (basket is null) throw new BasketCreateOrUpdateBadRequestException();
            var result = map.Map<BasketDto>(basket);
            return result;
        }

        public async Task<bool> DeleteBasketAsync(string id)
        {
            var flag = await basketrepo.DeleteBasketAsync(id);
            if(flag == false) throw new BasketDeleteBadRequestException();
            return flag;
        }



    }
}
