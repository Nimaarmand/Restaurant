using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos
{
    /// <summary>
    /// OrderItem.cs — قلم سفارش
    /// </summary>
    public class OrderItemDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }  // ثبت لحظه‌ای قیمت [citation:1]
    }
}
