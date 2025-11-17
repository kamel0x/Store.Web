using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Entities.Basket
{
    public class CustomrBasket
    {
        public string id {  get; set; }
        public IEnumerable <BasketIttem> itetem { get; set; }
    }
}
