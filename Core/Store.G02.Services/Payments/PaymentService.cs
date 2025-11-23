using AutoMapper;
using Microsoft.Extensions.Configuration;
using Store.G02.Domain.Contracts;
using Store.G02.Domain.Entities.Orders;
using Store.G02.Domain.Entities.Products;
using Store.G02.Domain.Exceptions;
using Store.G02.Services.Abstractions.Payments;
using Store.G02.Shared.Dtos;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Services.Payments
{
    public class PaymentService(IBasketRepo _basketrepo, IUnitOfWork _uow, IConfiguration config, IMapper _map) : IPaymentService
    {
        public async Task<BasketDto> CreatePaymentIntentAsync(string BasketId)
        {
            var basket = await _basketrepo.GetBasketAsync(BasketId);
            if (basket is null) throw new BasketNotFoundException(BasketId);

            foreach (var item in basket.Items)
            {
                var product = await _uow.GetRepo<int, Domain.Entities.Products.Product>().GetAsync(item.Id);
                if(product is null) throw new ProductNotFoundException(item.Id);

                item.Price = product.Price;
            }
            var subtotal = basket.Items.Sum(o => o.Price * o.Quantity);
            if(!basket.DeliveryMethodId.HasValue) throw new DeliveryMethodNotFoundException(-1);
            var deliverymethod = await _uow.GetRepo<int, DeliveryMethod>().GetAsync(basket.DeliveryMethodId.Value);
            if(deliverymethod is null) throw new DeliveryMethodNotFoundException(basket.DeliveryMethodId.Value);

            basket.ShippingCost = deliverymethod.Price;

            var amount = subtotal + deliverymethod.Price;

            StripeConfiguration.ApiKey = config["StripeOptions:Secretkey"];
            PaymentIntent paymentintent;
            PaymentIntentService paymentIntentService = new PaymentIntentService();

            if(basket.PaymentIntentId is null)
            {
                var options = new PaymentIntentCreateOptions()
                {
                    Amount = (long)amount * 100,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string>() { "card" }
                };
                paymentintent = await paymentIntentService.CreateAsync(options);

            }
            else
            {
                var options = new PaymentIntentUpdateOptions()
                {
                    Amount = (long)amount * 100,
                };
                paymentintent = await paymentIntentService.UpdateAsync(basket.PaymentIntentId, options);
            }

            basket.PaymentIntentId = paymentintent.Id;
            basket.ClientSecret = paymentintent.ClientSecret;

            basket = await _basketrepo.UpdateBasketAsync(basket, TimeSpan.FromDays(1));
            return _map.Map<BasketDto>(basket);
        }
    }
}
