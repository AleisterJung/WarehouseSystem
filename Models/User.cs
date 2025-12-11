using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }

        public string CreateTime { get; set; }

        public string? LastLogin { get; set; }
    }
}
