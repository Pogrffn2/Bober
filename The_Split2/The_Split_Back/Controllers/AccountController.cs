using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    public class AccountController : Controller
    {
        private readonly string _connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Взрослая академия\\Desktop\\The Split Back\\The_Split_Back\\DataBase\\SplitDataBase.mdf\";Integrated Security=True";

        // Вспомогательный метод для хеширования пароля (SHA256)
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // 1. Отображение страницы Входа
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 2. Обработка отправки формы Входа (кнопка ВОЙТИ)
        [HttpPost]
        public async Task<IActionResult> Login(AccountViewModel model)
        {
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                ModelState.AddModelError("", "Заполните логин и пароль.");
                return View(model);
            }

            string hashedPassword = HashPassword(model.Password);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                // Проверяем как хешированный пароль, так и обычный (для старых тестовых аккаунтов вроде Pogran)
                string query = @"SELECT Id, Username, Role 
                                 FROM Users 
                                 WHERE Username = @Username 
                                   AND (Password = @HashedPassword OR Password = @PlainPassword)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", model.Username);
                    cmd.Parameters.AddWithValue("@HashedPassword", hashedPassword);
                    cmd.Parameters.AddWithValue("@PlainPassword", model.Password);

                    await conn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            string userId = reader["Id"].ToString()!.Trim();
                            string username = reader["Username"].ToString()!.Trim();
                            string role = reader["Role"].ToString()!.Trim();

                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.NameIdentifier, userId),
                                new Claim(ClaimTypes.Name, username),
                                new Claim(ClaimTypes.Role, role)
                            };

                            var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
                            await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity));

                            return RedirectToAction("Index", "Products");
                        }
                    }
                }
            }

            ModelState.AddModelError("", "Неверный логин или пароль.");
            return View(model);
        }

        // 3. Отображение страницы Регистрации
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // 4. Обработка отправки формы Регистрации (кнопка СОЗДАТЬ с автовходом)
        [HttpPost]
        public async Task<IActionResult> Register(AccountViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int newUserId;
            string hashedPassword = HashPassword(model.Password);

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Username", model.Username);
                    await conn.OpenAsync();
                    int count = (int)await checkCmd.ExecuteScalarAsync();

                    if (count > 0)
                    {
                        ModelState.AddModelError("", "Этот логин уже занят.");
                        return View(model);
                    }
                }

                // Сохраняем хеш пароля и сразу возвращаем Id созданного пользователя
                string insertQuery = @"INSERT INTO Users (Username, Email, Password, Role) 
                                       OUTPUT INSERTED.Id 
                                       VALUES (@Username, @Email, @Password, 'User')";

                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@Username", model.Username);
                    insertCmd.Parameters.AddWithValue("@Email", model.Email ?? (object)DBNull.Value);
                    insertCmd.Parameters.AddWithValue("@Password", hashedPassword);

                    newUserId = (int)await insertCmd.ExecuteScalarAsync();
                }
            }

            // === АВТОВХОД ПОСЛЕ УСПЕШНОЙ РЕГИСТРАЦИИ ===
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, newUserId.ToString()),
                new Claim(ClaimTypes.Name, model.Username),
                new Claim(ClaimTypes.Role, "User")
            };

            var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
            await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Products");
        }

        // 5. Выход из аккаунта
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Index", "Products");
        }

        // 6. Перенаправление на новый Личный кабинет (/Cabinet/Profile)
        [HttpGet]
        public IActionResult Profile()
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login");
            }

            return RedirectToAction("Profile", "Cabinet");
        }
    }
}
