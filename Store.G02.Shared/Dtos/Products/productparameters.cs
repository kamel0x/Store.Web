using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Shared.Dtos.Products
{
    public class productparameters
    {
        public int pagesize { get; set; } = 5;
        public int pageindex { get; set; } = 1;
        public string? search {  get; set; }
        public string? sort { get; set; }
        public int? typeid { get; set; }
        public int? brandid { get; set; }
    }
}
