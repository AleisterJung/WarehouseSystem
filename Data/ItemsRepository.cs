using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using WarehouseSystem.Models;

namespace WarehouseSystem.Data
{
    public class ItemsRepository
    {
        // 添加物品
        public void Add(Item item)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Items (Name, SKU, SupplierId, Stock, Location, UpdateTime) VALUES (@n, @s, @sid, @st, @l, @t)";

            cmd.Parameters.AddWithValue("@n", item.Name);
            cmd.Parameters.AddWithValue("@s", item.SKU ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@sid", item.SupplierId);
            cmd.Parameters.AddWithValue("@st", item.Stock);
            cmd.Parameters.AddWithValue("@l", item.Location ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@t", item.UpdateTime);

            cmd.ExecuteNonQuery();
        }

        // 获取所有物品
        public List<Item> GetAll()
        {
            var items = new List<Item>();

            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new SqliteCommand("SELECT Id, Name, SKU, SupplierId, Stock, Location, UpdateTime FROM Items", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                items.Add(new Item
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    SKU = reader.IsDBNull(2) ? null : reader.GetString(2),
                    SupplierId = reader.GetInt32(3),
                    Stock = reader.GetInt32(4),
                    Location = reader.IsDBNull(5) ? null : reader.GetString(5),
                    UpdateTime = reader.GetString(6)
                });
            }

            return items;
        }

        // 更新物品
        public void Update(Item item)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Items SET Name=@n, SKU=@s, SupplierId=@sid, Stock=@st, Location=@l, UpdateTime=@t WHERE Id=@id";

            cmd.Parameters.AddWithValue("@n", item.Name);
            cmd.Parameters.AddWithValue("@s", item.SKU ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@sid", item.SupplierId);
            cmd.Parameters.AddWithValue("@st", item.Stock);
            cmd.Parameters.AddWithValue("@l", item.Location ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@t", item.UpdateTime);
            cmd.Parameters.AddWithValue("@id", item.Id);

            cmd.ExecuteNonQuery();
        }

        // 删除物品
        public void Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Items WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
