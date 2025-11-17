using Store.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Contracts
{
    public interface IBasketRebositorey
    {
        Task <CustomrBasket ?> GetCustomrBasketAsync (string id);
        Task<CustomrBasket ?> CreateAndUpdateAsync(CustomrBasket customrBasket, TimeSpan timeSpan);
        Task <bool> Delete (string ID);
    }
}
