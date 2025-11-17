using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Shared.Dtos.BasletsDtos
{
    public class CustomrBasketDto
    {
        public string id { get; set; }
        public IEnumerable<BasketIttemDto> BasketIttemDtos {get;set;}
}
}
