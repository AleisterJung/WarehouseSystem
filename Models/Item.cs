using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseSystem.Models
{
    public class Item
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? SKU { get; set; }

        public int SupplierId { get; set; }

        public int Stock {  get; set; }

        public string? Location {  get; set; }

        public string UpdateTime {  get; set; }
    }
}
