using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace WarehouseSystem.Data
{
    public static class DatabaseHelper
    {
        private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Warehouse.db");
        private static readonly string ConnectionString = $"Data Source={DbPath}";

        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
