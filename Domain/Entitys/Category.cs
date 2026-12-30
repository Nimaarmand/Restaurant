using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entitys
{
   
    /// <summary>
    /// Category.cs — دسته‌بندی منو
    /// </summary>
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<MenuItem> MenuItems { get; set; }
    }
}
