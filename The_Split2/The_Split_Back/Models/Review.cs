namespace WebApplication7.Models
{
    public class Review
    {
        public Review() { }

        public Review(int id, int productId, int userId, int rating, string comment, DateTime createdAt, string? drinkName = null, string? username = null)
        {
            Id = id;
            ProductId = productId;
            UserId = userId;
            Rating = rating;
            Comment = comment;
            CreatedAt = createdAt;
            DrinkName = drinkName;
            Username = username;
        }

        public int Id { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public int Rating { get; set; } = 5;
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? DrinkName { get; set; }
        public string? Username { get; set; }
    }
}
