namespace Store.G02.Shared.Dtos.Orders
{
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string PictureUrl { get; set; }
        public decimal price { get; set; }
        public int quantity { get; set; }
    }
}