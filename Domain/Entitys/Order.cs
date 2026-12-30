namespace Domain.Entitys
{
    /// <summary>
    /// Order.cs سفارشات
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal TotalAmount { get; set; }
        public int? TableId { get; set; }
        public RestaurantTable? Table { get; set; }
        public string? CustomerName { get; set; }
        public ICollection<OrderItem> Items { get; set; }
    }
}
