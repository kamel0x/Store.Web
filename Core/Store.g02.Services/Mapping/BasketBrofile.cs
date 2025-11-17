using AutoMapper;
using Store.Domain.Entities.Basket;
using Store.g02.Shared.Dtos.BasletsDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.g02.Services.Mapping
{
    public class BasketBrofile : Profile
    {
        BasketBrofile()
        {
            CreateMap<BasketIttemDto,BasketIttem>().ReverseMap();
            CreateMap<CustomrBasketDto,CustomrBasket>().ReverseMap();
        }
    }
}
