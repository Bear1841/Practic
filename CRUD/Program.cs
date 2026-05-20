using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace crud
{
    class Program
    {
        static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
               .SetBasePath(Directory.GetCurrentDirectory())
               .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
               .Build();

            string connectionString = configuration.GetConnectionString("DefaultConnection");


            if (string.IsNullOrEmpty(connectionString))
            {
                Console.WriteLine("Ошибка: Строка подключения не найдена в appsettings.json");
                return;
            }

            crud q1 = new crud(connectionString);

          
            Console.WriteLine("=== Вставка данных ===");
            q1.Insert();

            Console.WriteLine("\n=== Выборка после вставки ===");
            q1.Select();

            Console.WriteLine("\n=== Обновление данных ===");
            q1.Update();

            Console.WriteLine("\n=== Выборка после обновления ===");
            q1.Select();

            Console.WriteLine("\n=== Удаление данных ===");
            q1.Delete();

            Console.WriteLine("\n=== Выборка после удаления ===");
            q1.Select();
        }
    }

    class crud
    {
        private string _connectionString;

        public crud(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Select()
        {
            using (var connect = new SqlConnection(_connectionString))
            {
                connect.Open();
                string sql = "SELECT * FROM Products";
                using (var cmd = new SqlCommand(sql, connect))
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\nСписок продуктов:");
                    if (!reader.HasRows)
                    {
                        Console.WriteLine("Нет данных в таблице Products");
                        return;
                    }

                    while (reader.Read())
                    {
                        var Id = reader.GetInt32(0);
                        var Name = reader.GetString(1);
                        decimal? Price = reader.IsDBNull(2) ? null : reader.GetInt32(2);
                        Console.WriteLine($"{Id}: {Name} (Price: {Price?.ToString() ?? "нет"})");
                    }
                }
            }
        }

        public void Insert()
        {
            using (var connect = new SqlConnection(_connectionString))
            {
                connect.Open();

                // Проверка, существует ли уже запись с Id=1
                string checkSql = "SELECT COUNT(*) FROM Products WHERE Id = @Id";
                using (var checkCmd = new SqlCommand(checkSql, connect))
                {
                    checkCmd.Parameters.AddWithValue("@Id", 1);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        Console.WriteLine($"Продукт с Id=1 уже существует. Обновляем его цену...");
                        string updateSql = "UPDATE Products SET Name = @Name, Price = @Price WHERE Id = @Id";
                        using (var updateCmd = new SqlCommand(updateSql, connect))
                        {
                            updateCmd.Parameters.AddWithValue("@Id", 1);
                            updateCmd.Parameters.AddWithValue("@Name", "TestProduct");
                            updateCmd.Parameters.AddWithValue("@Price", 1500);
                            int rows = updateCmd.ExecuteNonQuery();
                            Console.WriteLine($"Обновлено продуктов: {rows}");
                        }
                        return;
                    }
                }

                // Вставка новой записи
                string sql = "INSERT INTO Products ( Name, Price) VALUES ( @Name, @Price)";
                using (var cmd = new SqlCommand(sql, connect))
                {
                    
                    cmd.Parameters.AddWithValue("@Name", "TestProduct");
                    cmd.Parameters.AddWithValue("@Price", 1500);
                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"Добавлено продуктов: {rows}");
                }
            }
        }

        public void Update()
        {
            using (var connect = new SqlConnection(_connectionString))
            {
                connect.Open();
                string sql = "UPDATE Products SET Price = @Price WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, connect))
                {
                    cmd.Parameters.AddWithValue("@Price", 3050);
                    cmd.Parameters.AddWithValue("@Id", 1);
                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"Обновлено цен: {rows}");
                }
            }
        }

        public void Delete()
        {
            using (var connect = new SqlConnection(_connectionString))
            {
                connect.Open();
                // ИСПРАВЛЕНО: удаляем из правильной таблицы
                string sql = "DELETE FROM Products WHERE Id = @Id";
                using (var cmd = new SqlCommand(sql, connect))
                {
                    cmd.Parameters.AddWithValue("@Id", 1);
                    int rows = cmd.ExecuteNonQuery();
                    Console.WriteLine($"Удалено продуктов: {rows}");
                }
            }
        }
    }
}
