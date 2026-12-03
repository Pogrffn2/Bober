namespace WebApplication7.Models
{
    public class Product
    {
        // Пустой конструктор нужен для работы HTML-форм (Create и Edit)
        public Product() { }

        public Product(int id, string characterName, string drinkName, string category, string? categoryBadge, string viewDescription, string tasteDescription, decimal price, int userId)
        {
            Id = id;
            CharacterName = characterName;
            DrinkName = drinkName;
            Category = category;
            CategoryBadge = categoryBadge;
            ViewDescription = viewDescription;
            TasteDescription = tasteDescription;
            Price = price;
            UserId = userId;
        }

        public int Id { get; set; }
        public string CharacterName { get; set; } = string.Empty;
        public string DrinkName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? CategoryBadge { get; set; }
        public string ViewDescription { get; set; } = string.Empty;
        public string TasteDescription { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int UserId { get; set; }
    }
}
