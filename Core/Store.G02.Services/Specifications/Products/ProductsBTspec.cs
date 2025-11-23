using Store.G02.Domain.Entities.Products;
using Store.G02.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Specifications.Products
{
    public class ProductsBTspec : BaseSpecifications<int, Product>
    {
        public ProductsBTspec(int id) : base(p => p.Id == id)
        {
            Applyinclude();
        }
        public ProductsBTspec(productparameters parameters) : base
            (
                    p => (!parameters.brandid.HasValue || p.BrandId == parameters.brandid) && (!parameters.typeid.HasValue || p.TypeId == parameters.typeid) 
                    && (string.IsNullOrEmpty(parameters.search) || p.Name.ToLower().Contains(parameters.search.ToLower()))
            )
        {
            if(!string.IsNullOrEmpty(parameters.sort))
            {
                switch(parameters.sort.ToLower())
                {
                    case "priceasc":
                        //orderby = p => p.Price;
                        addorderby(p => p.Price);
                        break;
                    case "pricedesc":
                        //orderbyDesc = p => p.Price;
                        addorderbydesc(p => p.Price);
                        break;
                    default:
                        //orderby = p => p.Name;
                        addorderby(p => p.Name);
                        break;
                }
            }
            else
            {
                //orderby = p => p.Name;
                addorderby(p => p.Name);
            }
            applypagination(parameters.pageindex, parameters.pagesize);
            Applyinclude();
        }
        private void Applyinclude()
        {
            include.Add(p => p.Brand);
            include.Add(p => p.Type);
        }
    }
}
