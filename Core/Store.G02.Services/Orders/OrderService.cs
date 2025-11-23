using AutoMapper;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities.Orders;
using Store.G02.Domain.Entities.Products;
using Store.G02.Domain.Exceptions;
using Store.G02.Services.Abstractions.Orders;
using Store.G02.Services.Specifications.Orders;
using Store.G02.Shared.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Orders
{
    public class OrderService(IUnitOfWork _uow, IMapper _map, IBasketRepo _basketrepo) : IOrderService
    {
        public async Task<OrderResponse?> CreateOrderAsync(OrderRequest request, string useremail)
        {
            var orderaddress = _map.Map<OrderAddress>(request.shiptoaddress);

            var deliverymethod = await _uow.GetRepo<int, DeliveryMethod>().GetAsync(request.DeliverymethodId);
            if (deliverymethod is null) throw new DeliveryMethodNotFoundException(request.DeliverymethodId);

            var basket = await _basketrepo.GetBasketAsync(request.BasketId);
            if (basket is null) throw new BasketNotFoundException(request.BasketId);

            var orderitems = new List<OrderItem>();
            foreach(var item in basket.Items)
            {
                var product = await _uow.GetRepo<int, Product>().GetAsync(item.Id);
                if (product is null) throw new ProductNotFoundException(item.Id);
                if (product.Price != item.Price) item.Price = product.Price;

                var productiorderitem = new ProductInOrderItem(item.Id, item.ProductName, item.PictureUrl);
                var orderitem = new OrderItem(productiorderitem, item.Price, item.Quantity);
                orderitems.Add(orderitem);
            }

            var subtotal = orderitems.Sum(o => o.price * o.quantity);

           

            var order = new Order(useremail, orderaddress, deliverymethod, orderitems, subtotal, basket.PaymentIntentId);
            await _uow.GetRepo<Guid, Order>().AddAsync(order);
            var count = await _uow.SaveChangesAsync();
            if (count <= 0) throw new CreateOrderBadRequestException();
            return _map.Map<OrderResponse>(order);
        }

        public async Task<IEnumerable<DeliveryMethodResponse>> GetAllDeliveryMethodsAsync()
        {
            var deliverymethods = await _uow.GetRepo<int, DeliveryMethod>().GetAllAsync();
            return _map.Map<IEnumerable<DeliveryMethodResponse>>(deliverymethods);
        }

        public async Task<OrderResponse?> GetOrderByIdForSpecificUserAsync(Guid Id, string useremail)
        {
            var spec = new OrderSpecification(Id, useremail);
            var order = await _uow.GetRepo<Guid, Order>().GetAsync(spec);
            return _map.Map<OrderResponse>(order);
        }

        public async Task<IEnumerable<OrderResponse>> GetOrdersForSpecificUserAsync(string useremail)
        {
            var spec = new OrderSpecification(useremail);
            var order = await _uow.GetRepo<Guid, Order>().GetAllAsync(spec);
            return _map.Map<IEnumerable<OrderResponse>>(order);
        }
    }
}
