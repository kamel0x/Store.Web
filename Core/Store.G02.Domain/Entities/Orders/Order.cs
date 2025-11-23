using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.G02.Domain.Entities.Orders
{
    public class Order : BaseEntity<Guid>
    {
        public Order() { }
        public Order(string userEmail, OrderAddress shippingAddress, DeliveryMethod deliverymethod, ICollection<OrderItem> items, decimal subtotal, string? paymentIntentId)
        {
            UserEmail = userEmail;
            ShippingAddress = shippingAddress;
            Deliverymethod = deliverymethod;
            Items = items;
            this.subtotal = subtotal;
            PaymentIntentId = paymentIntentId;
        }

        public string UserEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus status { get; set; } = OrderStatus.Pending;
        public OrderAddress ShippingAddress { get; set; }
        public DeliveryMethod Deliverymethod { get; set; }
        public int DeliverymethodId { get; set; }
        public ICollection<OrderItem> Items { get; set; }
        public decimal subtotal { get; set; }
        //[NotMapped]
        //public decimal total { get; set; }
        public decimal GetTotal() => subtotal + Deliverymethod.Price;   //not mapped
        public string? PaymentIntentId { get; set; }

    }
}
