using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Domain.Entities.Products
{
    public class Product : BaseEntite<int>
    {
        public string name { get; set; }
        public string description { get; set; }
        public decimal price { get; set; }
        public string pictureurl { get; set; }
        public int BrandId { get; set; }
        public ProductBrand Brand { get; set; }
        public int TypeId { get; set; }
        public ProductType Type { get; set; }
    }
}
