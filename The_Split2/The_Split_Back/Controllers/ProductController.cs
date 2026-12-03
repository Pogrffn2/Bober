using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication7.Controllers;
using WebApplication7.Models;

namespace Products.Controllers
{
    public class ProductsController : Controller
    {
        public async Task<IActionResult> Index()
        {
            var products = await ProductsReprasitory.GetProductAsync();
            return View(products);
        }

        // Страница конкретного напитка + отзывы о нём (/Products/Details/{id})
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var product = await ProductsReprasitory.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Загружаем все отзывы пользователей для этого напитка
            ViewBag.Reviews = await ReviewRepository.GetReviewsByProductIdAsync(id);
            return View(product);
        }
    }
}
