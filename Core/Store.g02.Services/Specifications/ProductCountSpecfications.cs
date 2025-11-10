using Store.Domain.Entities.Products;
using Store.g02.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Services.Specifications
{
     public class ProductCountSpecfications  : BaseSpecifications <Product , int>
    {
        public ProductCountSpecfications (ProductQueryParameters parameters) : base
            (
               p=> ((! parameters.BrandId.HasValue || p.BrandId== parameters.BrandId)
               &&
               (! parameters.TypeId.HasValue || p.TypeId== parameters.TypeId)
               &&
               (string.IsNullOrEmpty(parameters.Search) || p.name.ToLower().Contains (parameters.Search.ToLower()))
               )
            )
        {

        } 
    }
}
