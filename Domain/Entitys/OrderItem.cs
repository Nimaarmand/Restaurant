namespace Domain.Entitys
{
    /// <summary>
    /// OrderItem.cs — قلم سفارش
    /// </summary>
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int MenuItemId { get; set; }
        public MenuItem MenuItem { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }  // ثبت لحظه‌ای قیمت [citation:1]
    }
}
