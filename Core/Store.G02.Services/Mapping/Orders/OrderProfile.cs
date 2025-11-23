using AutoMapper;
using Store.G02.Domain.Entities.Orders;
using Store.G02.Shared.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Mapping.Orders
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<OrderAddress, OrderAddressDto>().ReverseMap();

            CreateMap<Order, OrderResponse>()
                .ForMember(o => o.Deliverymethod, r => r.MapFrom(s => s.Deliverymethod.ShortName))
                .ForMember(o => o.total, r => r.MapFrom(s => s.GetTotal()));


            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(p => p.ProductId, o => o.MapFrom(s => s.product.ProductId))
                .ForMember(p => p.ProductName, o => o.MapFrom(s => s.product.ProductName))
                .ForMember(p => p.PictureUrl, o => o.MapFrom(s => s.product.PictureUrl));

            CreateMap<DeliveryMethod, DeliveryMethodResponse>();
        }
    }
}
