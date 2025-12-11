using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using WarehouseSystem.Models;

namespace WarehouseSystem.Data
{
    internal class UsersRepository
    {
        /// <summary>
        /// 添加用户
        /// </summary>
        public void Add(User user)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Users (Username, PasswordHash, Role, CreateTime, LastLogin) VALUES (@u, @p, @r, @c, @l)";

            cmd.Parameters.AddWithValue("@u", user.Username);
            cmd.Parameters.AddWithValue("@p", user.PasswordHash);
            cmd.Parameters.AddWithValue("@r", user.Role);
            cmd.Parameters.AddWithValue("@c", user.CreateTime);
            cmd.Parameters.AddWithValue("@l", user.LastLogin ?? (object)DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// 获取所有用户
        /// </summary>
        public List<User> GetAll()
        {
            var users = new List<User>();

            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new SqliteCommand("SELECT Id, Username, PasswordHash, Role, CreateTime, LastLogin FROM Users", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Role = reader.GetString(3),
                    CreateTime = reader.GetString(4),
                    LastLogin = reader.IsDBNull(5) ? null : reader.GetString(5)
                });
            }

            return users;
        }

        /// <summary>
        /// 根据用户名查找用户
        /// </summary>
        public User? GetByUsername(string username)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, PasswordHash, Role, CreateTime, LastLogin FROM Users WHERE Username=@u";
            cmd.Parameters.AddWithValue("@u", username);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Role = reader.GetString(3),
                    CreateTime = reader.GetString(4),
                    LastLogin = reader.IsDBNull(5) ? null : reader.GetString(5)
                };
            }

            return null;
        }

        /// <summary>
        /// 更新用户信息
        /// </summary>
        public void Update(User user)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Users SET PasswordHash=@p, Role=@r, LastLogin=@l WHERE Username=@u";

            cmd.Parameters.AddWithValue("@p", user.PasswordHash);
            cmd.Parameters.AddWithValue("@r", user.Role);
            cmd.Parameters.AddWithValue("@l", user.LastLogin ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@u", user.Username);

            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        public void Delete(string username)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Users WHERE Username=@u";
            cmd.Parameters.AddWithValue("@u", username);

            cmd.ExecuteNonQuery();
        }
       
        

    }
}
