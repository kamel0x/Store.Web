using AutoMapper;
using Microsoft.Extensions.Configuration;
using Store.Domain.Entities.Products;
using Store.g02.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Services.Mapping
{
    public class IPicResolver (IConfiguration configuration) : IValueResolver<Product, ProductResponse, string>
    {
        public string Resolve(Product source, ProductResponse destination, string destMember, ResolutionContext context)
        {
           if (!string.IsNullOrEmpty(source.pictureurl))
            {
                return $"{configuration["BaseUrl"]}/{source.pictureurl}" ;
            }
           return string.Empty ;
        }
    }
}
            