using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Store.Domain.Entities.Products;
using Store.g02.Services.Mapping;
using Store.g02.Shared.Dtos.Products;

namespace Store.g02.Services.ProductServices
{
    public class ProductProfile : Profile
    {
        public ProductProfile(IConfiguration configuration)
        {
            CreateMap<Product, ProductResponse>()
                .ForMember(o => o.Brand, o => o.MapFrom(s => s.Brand.Name))
                .ForMember(s => s.Type, s => s.MapFrom(s => s.Type.Name))
                .ForMember(s => s.pictureurl, o => o.MapFrom(new IPicResolver(configuration)));
                


            CreateMap<ProductBrand, BrandResponse>();
            CreateMap<ProductType,TypeResponse>();
        }
    }
}
