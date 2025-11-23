namespace Store.G02.Domain.Entities.Orders
{
    public class OrderItem : BaseEntity<int>
    {
        public OrderItem() { }
        public OrderItem(ProductInOrderItem product, decimal price, int quantity)
        {
            this.product = product;
            this.price = price;
            this.quantity = quantity;
        }

        public ProductInOrderItem product { get; set; }
        public decimal price { get; set; }
        public int quantity { get; set; }

    }
}