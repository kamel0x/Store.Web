using Store.Domain.Entities.Products;
using Store.g02.Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Services.Specifications
{
    public class ProductsandTybesandBrandsSpecification : BaseSpecifications<Product,int> 
    {
       public ProductsandTybesandBrandsSpecification(int id) : base(p => p.Id==id)
        {
            includes.Add(p=>p.Type);
            includes.Add (p=>p.Brand);
        }

        public ProductsandTybesandBrandsSpecification(ProductQueryParameters parameters) : base
            (
                p=> 
                (
                    ! parameters.BrandId.HasValue || p.BrandId == parameters.BrandId
                    &&
                    !parameters.TypeId.HasValue || p.TypeId == parameters.TypeId
                    &&
                    string.IsNullOrEmpty(parameters.Search) || p.name.ToLower().Contains(parameters.Search.ToLower())
                )
                
           )
        {
            includes.Add(p=>p.Brand);
            includes.Add(p=>p.Type);
            if (string.IsNullOrEmpty(parameters.Sorting))
            {
                switch (parameters.Sorting.ToLower()) 
                {
                    case "priceasnc":
                        orderbydesnc(p => p.price);
                        break;
                    case "pricedesnc":
                        orderbydesnc(p=>p.price);
                        break;
                    default:
                        orderbyasnc(p => p.name);
                        break;

                            
                }
                     
                    
            }
            else
            {
                orderbyasnc (p => p.name);
            }

            Pagination (parameters.PageIndex, parameters.PageSize);


        }
        public ProductsandTybesandBrandsSpecification (int? price, int? from, int ? to) : base
            (
                p=>
                (
                    !price.HasValue || p.price == price
                    &&
                    !from.HasValue || p.price >= from
                    &&
                    !to.HasValue || p.price <= to
                )
            )
        {
            includes.Add (p=>p.Type);
            includes.Add(p => p.Brand);
        }

        
    }
}
