using Store.Domain.Entities.Basket;
using Store.g02.Shared.Dtos.BasletsDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Services.Abstractions.Baskets
{
    public interface IBasketservies 
    {
        Task<CustomrBasketDto ?> Getbyid (string id);
        Task <bool> delete (string Id); 
        Task<CustomrBasketDto ?> createandupdataasync (CustomrBasketDto Basket , TimeSpan timeSpan);
    }
}
