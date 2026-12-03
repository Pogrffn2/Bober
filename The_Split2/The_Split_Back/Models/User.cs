namespace WebApplication7.Models
{
    public enum UserRole
    {
        user,
        User,
        Admin,
        admin
    }

    public class User
    {
        public User() { }

        public User(int id, string username, string? email, string password, UserRole role = UserRole.User, DateTime? createdAt = null)
        {
            Id = id;
            Username = username;
            Email = email;
            Password = password;
            Role = role;
            CreatedAt = createdAt ?? DateTime.Now;
        }

        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
