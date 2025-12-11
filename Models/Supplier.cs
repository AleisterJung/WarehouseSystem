using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseSystem.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Contact { get; set; }

        public string? Address { get; set; }

        public string CreateTime { get; set; }
    }
}
