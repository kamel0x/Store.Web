using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Shared.Dtos.Products
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public decimal price { get; set; }
        public string pictureurl { get; set; }
        public string Brand { get; set; }
        public string Type { get; set; }
    }
}
