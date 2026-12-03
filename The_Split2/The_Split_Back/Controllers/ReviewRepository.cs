using System.Data.SqlClient;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    public static class ReviewRepository
    {
        private static readonly string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Взрослая академия\\Desktop\\The Split Back\\The_Split_Back\\DataBase\\SplitDataBase.mdf\";Integrated Security=True";

        // 1. Получить все отзывы КОНКРЕТНОГО пользователя (для /Cabinet/MyItems у роли User)
        public static async Task<List<Review>> GetReviewsByUserIdAsync(int userId)
        {
            var reviews = new List<Review>();
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string sql = @"SELECT r.Id, r.ProductId, r.UserId, r.Rating, r.Comment, r.CreatedAt, p.DrinkName 
                               FROM Reviews r
                               INNER JOIN Products p ON r.ProductId = p.Id
                               WHERE r.UserId = @UserId
                               ORDER BY r.CreatedAt DESC";

                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@UserId", userId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        reviews.Add(new Review(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            reader.GetInt32(2),
                            reader.GetInt32(3),
                            reader.GetString(4),
                            reader.GetDateTime(5),
                            reader.GetString(6), // DrinkName
                            null
                        ));
                    }
                }
            }
            return reviews;
        }

        // 2. Получить отзывы для КОНКРЕТНОГО напитка (для вывода на странице напитка)
        public static async Task<List<Review>> GetReviewsByProductIdAsync(int productId)
        {
            var reviews = new List<Review>();
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string sql = @"SELECT r.Id, r.ProductId, r.UserId, r.Rating, r.Comment, r.CreatedAt, u.Username 
                               FROM Reviews r
                               INNER JOIN Users u ON r.UserId = u.Id
                               WHERE r.ProductId = @ProductId
                               ORDER BY r.CreatedAt DESC";

                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@ProductId", productId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        reviews.Add(new Review(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            reader.GetInt32(2),
                            reader.GetInt32(3),
                            reader.GetString(4),
                            reader.GetDateTime(5),
                            null,
                            reader.GetString(6) // Username автора
                        ));
                    }
                }
            }
            return reviews;
        }

        // 3. Получить ОДИН отзыв с проверкой владельца (WHERE Id = @Id AND UserId = @UserId)
        public static async Task<Review?> GetReviewByIdAndUserAsync(int id, int userId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string sql = @"SELECT r.Id, r.ProductId, r.UserId, r.Rating, r.Comment, r.CreatedAt, p.DrinkName 
                               FROM Reviews r
                               INNER JOIN Products p ON r.ProductId = p.Id
                               WHERE r.Id = @Id AND r.UserId = @UserId";

                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UserId", userId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Review(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            reader.GetInt32(2),
                            reader.GetInt32(3),
                            reader.GetString(4),
                            reader.GetDateTime(5),
                            reader.GetString(6),
                            null
                        );
                    }
                }
            }
            return null;
        }

        // 4. Добавить новый отзыв (для /Cabinet/Create у роли User)
        public static async Task AddReviewAsync(Review review)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string sql = @"INSERT INTO Reviews (ProductId, UserId, Rating, Comment, CreatedAt) 
                               VALUES (@ProductId, @UserId, @Rating, @Comment, GETDATE())";

                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@ProductId", review.ProductId);
                command.Parameters.AddWithValue("@UserId", review.UserId);
                command.Parameters.AddWithValue("@Rating", review.Rating);
                command.Parameters.AddWithValue("@Comment", review.Comment);

                await command.ExecuteNonQueryAsync();
            }
        }

        // 5. Обновить отзыв с проверкой владельца (WHERE Id = @Id AND UserId = @UserId)
        public static async Task UpdateReviewByUserAsync(Review review)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                string sql = @"UPDATE Reviews 
                               SET ProductId = @ProductId, 
                                   Rating = @Rating, 
                                   Comment = @Comment 
                               WHERE Id = @Id AND UserId = @UserId";

                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Id", review.Id);
                command.Parameters.AddWithValue("@UserId", review.UserId);
                command.Parameters.AddWithValue("@ProductId", review.ProductId);
                command.Parameters.AddWithValue("@Rating", review.Rating);
                command.Parameters.AddWithValue("@Comment", review.Comment);

                await command.ExecuteNonQueryAsync();
            }
        }

        // 6. Удалить отзыв с проверкой владельца (WHERE Id = @Id AND UserId = @UserId)
        public static async Task DeleteReviewByUserAsync(int id, int userId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("DELETE FROM Reviews WHERE Id = @Id AND UserId = @UserId", connection);
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@UserId", userId);

                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
