using AutoMapper;
using Store.Domain.Contracts;
using Store.Domain.Entities.Basket;
using Store.Domain.Excaptions.BadrequestExcaptions;
using Store.Domain.Excaptions.Notfoundexcaption;
using Store.g02.Services.Abstractions.Baskets;
using Store.g02.Shared.Dtos.BasletsDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Services.BasketServise
{
    public class Basketseviecs (IBasketRebositorey _rebositorey ,IMapper _mapper): IBasketservies
    {
        public async Task<CustomrBasketDto?> createandupdataasync(CustomrBasketDto Basket , TimeSpan timeSpan)
        {
            var basket = _mapper.Map<CustomrBasket>(Basket);
            var result = await _rebositorey.CreateAndUpdateAsync(basket,timeSpan);
            if (result == null) throw new BasketBadRequest();
            var res = _mapper.Map<CustomrBasketDto>(result);
            return res;


        }

        public async Task <bool> delete(string Id)
        {
            
            var result = await _rebositorey.Delete(Id);
            if (!result) throw new BasketBadRequest();
            return result;
            

        }

        public async Task<CustomrBasketDto?> Getbyid(string id)
        {
            var basket= await _rebositorey.GetCustomrBasketAsync(id);
            if (basket == null) throw new Basketexcaption(id);
            var result = _mapper.Map<CustomrBasketDto>(basket);
            return result;
        }
    }
}
