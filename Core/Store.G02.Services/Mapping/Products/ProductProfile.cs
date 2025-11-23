using AutoMapper;
using Microsoft.Extensions.Configuration;
using Store.G02.Domain.Entities.Products;
using Store.G02.Shared.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Mapping.Products
{
    public class ProductProfile : Profile
    {
        public ProductProfile(IConfiguration config)
        {
            CreateMap<Product, ProductResponse>()
                .ForMember(u => u.Brand, o => o.MapFrom(s => s.Brand.Name))
                .ForMember(u => u.Type, o => o.MapFrom(s => s.Type.Name))
                //.ForMember(u => u.PictureUrl, o => o.MapFrom(s => $"{config["BaseUrl"]}/{s.PictureUrl}"));
                .ForMember(u => u.PictureUrl, o => o.MapFrom(new PictureUrlResolver(config)));


            CreateMap<ProductBrand, BrandTypeResponse>();
            CreateMap<ProductType, BrandTypeResponse>();

        }

    }
}
