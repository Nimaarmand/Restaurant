using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entitys
{
    /// <summary>
    /// Food.cs غذا های رستوران
    /// </summary>
    public class Food
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; } = true;
        public bool IsDeleted { get; set; } = false;

        // کلید خارجی به دسته‌بندی
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
