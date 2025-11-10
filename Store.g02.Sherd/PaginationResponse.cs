using Store.g02.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Shared
{
    public class PaginationResponse <tentity>
    {
        public PaginationResponse(int pageIndex, int pageSize, int count, IEnumerable<ProductResponse> products)
        {
            PageIndex=pageIndex;
            PageSize=pageSize;
            Count=count;
            Products=products;
        }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int Count {  get; set; }

        public IEnumerable <ProductResponse> Products { get; set; }
    }
}
