using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using WarehouseSystem.Models;

namespace WarehouseSystem.Data
{
    public class SuppliersRepository
    {
        // 添加供应商
        public void Add(Supplier supplier)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Suppliers (Name, Contact, Address, CreateTime) VALUES (@n, @c, @a, @t)";

            cmd.Parameters.AddWithValue("@n", supplier.Name);
            cmd.Parameters.AddWithValue("@c", supplier.Contact ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@a", supplier.Address ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@t", supplier.CreateTime);

            cmd.ExecuteNonQuery();
        }

        // 获取所有供应商
        public List<Supplier> GetAll()
        {
            var suppliers = new List<Supplier>();

            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new SqliteCommand("SELECT Id, Name, Contact, Address, CreateTime FROM Suppliers", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                suppliers.Add(new Supplier
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Contact = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Address = reader.IsDBNull(3) ? null : reader.GetString(3),
                    CreateTime = reader.GetString(4)
                });
            }

            return suppliers;
        }

        // 更新供应商
        public void Update(Supplier supplier)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Suppliers SET Name=@n, Contact=@c, Address=@a WHERE Id=@id";

            cmd.Parameters.AddWithValue("@n", supplier.Name);
            cmd.Parameters.AddWithValue("@c", supplier.Contact ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@a", supplier.Address ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@id", supplier.Id);

            cmd.ExecuteNonQuery();
        }

        // 删除供应商
        public void Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Suppliers WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
