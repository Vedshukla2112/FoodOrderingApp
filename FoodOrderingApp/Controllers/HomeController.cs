using FoodOrderingApp.Models;
using FoodOrderingApp.Services;
using FoodOrderingApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FoodOrderingApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly FoodApiService _foodApiService;

        public HomeController()
        {
            _foodApiService = new FoodApiService();
        }

        public async Task<IActionResult> Index(string cuisine = "All")
        {
            List<FoodItem> foodItems = new List<FoodItem>();

            if (cuisine == "All")
            {
                var cuisines = new[] { "Indian", "Italian", "Chinese", "Mexican", "American" };

                foreach (var c in cuisines)
                {
                    var items = await _foodApiService.GetMealsByCuisineAsync(c);
                    foodItems.AddRange(items);
                }
            }
            else
            {
                foodItems = await _foodApiService.GetMealsByCuisineAsync(cuisine);
            }

            FoodStore.CurrentMenu = foodItems;
            ViewData["SelectedCuisine"] = cuisine;

            var cart = SessionCartHelper.GetCart(HttpContext);
            ViewBag.Cart = cart;
            ViewBag.CartCount = cart.Sum(i => i.Quantity);

            return View(foodItems);
        }
    }
}
