using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Security.Claims;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    [Authorize]
    public class CabinetController : Controller
    {
        private readonly string _connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\Взрослая академия\\Desktop\\The Split Back\\The_Split_Back\\DataBase\\SplitDataBase.mdf\";Integrated Security=True";

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(idClaim, out int userId) ? userId : 0;
        }

        // 1. Главная ЛК (/Cabinet)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int userId = GetCurrentUserId();
            ViewBag.Username = User.Identity?.Name;
            ViewBag.Role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (User.IsInRole("Admin"))
            {
                var allProducts = await ProductsReprasitory.GetProductAsync();
                ViewBag.AllItemsCount = allProducts.Count;
            }
            else
            {
                var myReviews = await ReviewRepository.GetReviewsByUserIdAsync(userId);
                ViewBag.MyItemsCount = myReviews.Count;
            }

            return View();
        }

        // 2. Мои записи (/Cabinet/MyItems)
        [HttpGet]
        public async Task<IActionResult> MyItems()
        {
            if (User.IsInRole("Admin"))
            {
                var allProducts = await ProductsReprasitory.GetProductAsync();
                ViewBag.Products = allProducts;
                return View();
            }

            int userId = GetCurrentUserId();
            var myReviews = await ReviewRepository.GetReviewsByUserIdAsync(userId);
            ViewBag.Reviews = myReviews;
            return View();
        }

        // 3. Добавить запись — форма (/Cabinet/Create)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (!User.IsInRole("Admin"))
            {
                ViewBag.ProductsList = await ProductsReprasitory.GetProductAsync();
            }
            return View();
        }

        // 3. Добавить запись — сохранение (/Cabinet/Create)
        [HttpPost]
        public async Task<IActionResult> Create(Product product, Review review)
        {
            int userId = GetCurrentUserId();

            if (User.IsInRole("Admin"))
            {
                product.UserId = userId;

                if (product.Category == "light")
                {
                    product.Category = "light";
                    product.CategoryBadge = "☀️ Светлая сторона";
                }
                else
                {
                    product.Category = "dark";
                    product.CategoryBadge = "🌙 Тёмная сторона";
                }

                await ProductsReprasitory.AddProductAsync(product);
            }
            else
            {
                review.UserId = userId;
                await ReviewRepository.AddReviewAsync(review);
            }

            return RedirectToAction("MyItems");
        }

        // 4. Редактировать запись — форма (/Cabinet/Edit/{id})
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (User.IsInRole("Admin"))
            {
                var product = await ProductsReprasitory.GetProductByIdAsync(id);
                if (product == null) return NotFound();
                ViewBag.ProductModel = product;
                return View();
            }

            var review = await ReviewRepository.GetReviewByIdAndUserAsync(id, GetCurrentUserId());
            if (review == null) return NotFound();

            ViewBag.ProductsList = await ProductsReprasitory.GetProductAsync();
            ViewBag.ReviewModel = review;
            return View();
        }

        // 4. Редактировать запись — сохранение (/Cabinet/Edit/{id})
        [HttpPost]
        public async Task<IActionResult> Edit(Product product, Review review)
        {
            if (User.IsInRole("Admin"))
            {
                if (product.Category == "light")
                {
                    product.Category = "light";
                    product.CategoryBadge = "☀️ Светлая сторона";
                }
                else
                {
                    product.Category = "dark";
                    product.CategoryBadge = "🌙 Тёмная сторона";
                }

                await ProductsReprasitory.UpdateProductAsync(product);
            }
            else
            {
                review.UserId = GetCurrentUserId();
                await ReviewRepository.UpdateReviewByUserAsync(review);
            }

            return RedirectToAction("MyItems");
        }

        // 5. Удалить запись (/Cabinet/Delete/{id})
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (User.IsInRole("Admin"))
            {
                await ProductsReprasitory.DeleteProductAsync(id);
            }
            else
            {
                await ReviewRepository.DeleteReviewByUserAsync(id, GetCurrentUserId());
            }

            return RedirectToAction("MyItems");
        }
        // 6. Профиль (/Cabinet/Profile)
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            int userId = GetCurrentUserId();
            User? user = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                var cmd = new SqlCommand("SELECT Id, Username, Email, Role, CreatedAt FROM Users WHERE Id = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", userId);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        string rawRole = reader.GetString(3).Trim();
                        UserRole parsedRole = Enum.TryParse<UserRole>(rawRole, false, out var r)
                            ? r
                            : UserRole.User;

                        user = new User(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.IsDBNull(2) ? "" : reader.GetString(2),
                            "",
                            parsedRole,
                            reader.IsDBNull(4) ? DateTime.Now : reader.GetDateTime(4)
                        );
                    }
                }
            }

            if (user == null) return RedirectToAction("Login", "Account");
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(User model)
        {
            int userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(model.Username))
            {
                ModelState.AddModelError("", "Имя пользователя не может быть пустым.");
                return View(model);
            }

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @Username AND Id != @Id", conn);
                checkCmd.Parameters.AddWithValue("@Username", model.Username);
                checkCmd.Parameters.AddWithValue("@Id", userId);

                int count = (int)await checkCmd.ExecuteScalarAsync();
                if (count > 0)
                {
                    ModelState.AddModelError("", "Это имя пользователя уже занято.");
                    return View(model);
                }

                var updateCmd = new SqlCommand("UPDATE Users SET Username = @Username, Email = @Email WHERE Id = @Id", conn);
                updateCmd.Parameters.AddWithValue("@Username", model.Username);
                updateCmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(model.Email) ? (object)DBNull.Value : model.Email);
                updateCmd.Parameters.AddWithValue("@Id", userId);

                await updateCmd.ExecuteNonQueryAsync();
            }

            string role = (User.FindFirst(ClaimTypes.Role)?.Value ?? "User").Trim();
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, model.Username),
                new Claim(ClaimTypes.Role, role)
            };
            var claimsIdentity = new ClaimsIdentity(claims, "CookieAuth");
            await HttpContext.SignInAsync("CookieAuth", new ClaimsPrincipal(claimsIdentity));

            ViewBag.SuccessMessage = "Данные профиля успешно обновлены!";
            return View(model);
        }

        // 7. Смена пароля (/Cabinet/ChangePassword)
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                ViewBag.ErrorMessage = "Заполните все поля.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.ErrorMessage = "Новый пароль и подтверждение не совпадают.";
                return View();
            }

            int userId = GetCurrentUserId();
            string currentDbPassword = "";

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                var selectCmd = new SqlCommand("SELECT Password FROM Users WHERE Id = @Id", conn);
                selectCmd.Parameters.AddWithValue("@Id", userId);
                currentDbPassword = (await selectCmd.ExecuteScalarAsync())?.ToString() ?? "";

                string oldPasswordHash = AccountController.HashPassword(oldPassword);
                if (currentDbPassword != oldPasswordHash && currentDbPassword != oldPassword)
                {
                    ViewBag.ErrorMessage = "Старый пароль введён неверно.";
                    return View();
                }

                string newPasswordHash = AccountController.HashPassword(newPassword);
                var updateCmd = new SqlCommand("UPDATE Users SET Password = @NewPassword WHERE Id = @Id", conn);
                updateCmd.Parameters.AddWithValue("@NewPassword", newPasswordHash);
                updateCmd.Parameters.AddWithValue("@Id", userId);

                await updateCmd.ExecuteNonQueryAsync();
            }

            ViewBag.SuccessMessage = "Пароль успешно изменён и захеширован!";
            return View();
        }
    }
}
