using System.Data.SqlClient;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    public static class ProductsReprasitory
    {
        private static readonly string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Взрослая академия\\Desktop\\The Split Back\\The_Split_Back\\DataBase\\SplitDataBase.mdf\";Integrated Security=True";

        // Вспомогательный метод для безопасного чтения строки из БД
        private static Product MapProduct(SqlDataReader reader)
        {
            return new Product(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4), // Защита от NULL
                reader.GetString(5),
                reader.GetString(6),
                reader.GetDecimal(7),
                reader.GetInt32(8) // UserId
            );
        }

        // 1. Получить ВСЕ товары (для каталога и для Admin)
        public static async Task<List<Product>> GetProductAsync()
        {
            var products = new List<Product>();
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("SELECT * FROM Products", connection);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        products.Add(MapProduct(reader));
                    }
                }
            }
            return products;
        }

        // 2. Получить товары только КОНКРЕТНОГО пользователя (для /Cabinet/MyItems)
        public static async Task<List<Product>> GetProductsByUserIdAsync(int userId)
        {
            var products = new List<Product>();
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("SELECT * FROM Products WHERE UserId = @UserId", connection);
                command.Parameters.AddWithValue("@UserId", userId);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        products.Add(MapProduct(reader));
                    }
                }
            }
            return products;
        }

        // 3. Получить ОДИН товар по Id (для /Cabinet/Edit/{id})
        public static async Task<Product?> GetProductByIdAsync(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("SELECT * FROM Products WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return MapProduct(reader);
                    }
                }
            }
            return null;
        }

        // 4. Добавить новый товар (для /Cabinet/Create)
        public static async Task AddProductAsync(Product product)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string sql = @"INSERT INTO Products (CharacterName, DrinkName, Category, CategoryBadge, ViewDescription, TasteDescription, Price, UserId) 
                               VALUES (@CharacterName, @DrinkName, @Category, @CategoryBadge, @ViewDescription, @TasteDescription, @Price, @UserId)";
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@CharacterName", product.CharacterName);
                command.Parameters.AddWithValue("@DrinkName", product.DrinkName);
                command.Parameters.AddWithValue("@Category", product.Category);
                command.Parameters.Add("@CategoryBadge", System.Data.SqlDbType.NVarChar).Value = (object?)product.CategoryBadge ?? DBNull.Value;
                command.Parameters.AddWithValue("@ViewDescription", product.ViewDescription);
                command.Parameters.AddWithValue("@TasteDescription", product.TasteDescription);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@UserId", product.UserId);

                await command.ExecuteNonQueryAsync();
            }
        }

        // 5. Обновить существующий товар (для /Cabinet/Edit/{id})
        public static async Task UpdateProductAsync(Product product)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string sql = @"UPDATE Products 
                               SET CharacterName = @CharacterName, 
                                   DrinkName = @DrinkName, 
                                   Category = @Category, 
                                   CategoryBadge = @CategoryBadge, 
                                   ViewDescription = @ViewDescription, 
                                   TasteDescription = @TasteDescription, 
                                   Price = @Price 
                               WHERE Id = @Id";
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", product.Id);
                command.Parameters.AddWithValue("@CharacterName", product.CharacterName);
                command.Parameters.AddWithValue("@DrinkName", product.DrinkName);
                command.Parameters.AddWithValue("@Category", product.Category);
                command.Parameters.Add("@CategoryBadge", System.Data.SqlDbType.NVarChar).Value = (object?)product.CategoryBadge ?? DBNull.Value;
                command.Parameters.AddWithValue("@ViewDescription", product.ViewDescription);
                command.Parameters.AddWithValue("@TasteDescription", product.TasteDescription);
                command.Parameters.AddWithValue("@Price", product.Price);

                await command.ExecuteNonQueryAsync();
            }
        }

        // 6. Удалить товар (для /Cabinet/Delete/{id})
        public static async Task DeleteProductAsync(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("DELETE FROM Products WHERE Id = @Id", connection);
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
        // 7. Получить ОДИН товар с проверкой владельца (WHERE Id = @Id AND UserId = @UserId)
        public static async Task<Product?> GetProductByIdAndUserAsync(int id, int userId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("SELECT * FROM Products WHERE Id = @Id AND UserId = @UserId", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UserId", userId);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return MapProduct(reader);
                    }
                }
            }
            return null;
        }

        // 8. Обновить товар с проверкой владельца (WHERE Id = @Id AND UserId = @UserId)
        public static async Task UpdateProductByUserAsync(Product product)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string sql = @"UPDATE Products 
                               SET CharacterName = @CharacterName, 
                                   DrinkName = @DrinkName, 
                                   Category = @Category, 
                                   CategoryBadge = @CategoryBadge, 
                                   ViewDescription = @ViewDescription, 
                                   TasteDescription = @TasteDescription, 
                                   Price = @Price 
                               WHERE Id = @Id AND UserId = @UserId";
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", product.Id);
                command.Parameters.AddWithValue("@UserId", product.UserId);
                command.Parameters.AddWithValue("@CharacterName", product.CharacterName);
                command.Parameters.AddWithValue("@DrinkName", product.DrinkName);
                command.Parameters.AddWithValue("@Category", product.Category);
                command.Parameters.AddWithValue("@CategoryBadge", (object?)product.CategoryBadge ?? DBNull.Value);
                command.Parameters.AddWithValue("@ViewDescription", product.ViewDescription);
                command.Parameters.AddWithValue("@TasteDescription", product.TasteDescription);
                command.Parameters.AddWithValue("@Price", product.Price);

                await command.ExecuteNonQueryAsync();
            }
        }

        // 9. Удалить товар с проверкой владельца (WHERE Id = @Id AND UserId = @UserId)
        public static async Task DeleteProductByUserAsync(int id, int userId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("DELETE FROM Products WHERE Id = @Id AND UserId = @UserId", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UserId", userId);
                await command.ExecuteNonQueryAsync();
            }
        }

    }
}
