using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos
{
    public class MenuItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; } = true;
        public bool IsDeleted { get; set; } = false;  // حذف نرم [citation:8]
        public int CategoryId { get; set; }
       
    }
}
