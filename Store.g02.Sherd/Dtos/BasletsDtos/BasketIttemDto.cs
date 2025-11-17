using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Shared.Dtos.BasletsDtos
{
    public class BasketIttemDto
    {
        public int Id { get; set; }
        public string name { get; set; }
        public string Picurl { get; set; }
        public decimal price { get; set; }
        public int quntatim { get; set; }
    }
}
