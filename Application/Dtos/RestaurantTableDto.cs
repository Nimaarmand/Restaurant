using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dtos
{
    public class RestaurantTableDto
    {
        public int Id { get; set; }
        public string TableNumber { get; set; }
        public int Capacity { get; set; }
        public bool IsOccupied { get; set; } = false;
    }
}
