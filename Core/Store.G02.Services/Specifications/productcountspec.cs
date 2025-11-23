using Store.G02.Domain.Entities.Products;
using Store.G02.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Specifications
{
    public class productcountspec : BaseSpecifications<int, Product>
    {
        public productcountspec(productparameters parameters) : base
            (
                 p => (!parameters.brandid.HasValue || p.BrandId == parameters.brandid) && (!parameters.typeid.HasValue || p.TypeId == parameters.typeid)
                    && (string.IsNullOrEmpty(parameters.search) || p.Name.ToLower().Contains(parameters.search.ToLower()))
            )
        {


        }
    }
}
