using FoodOrderingApp.Models;
using FoodOrderingApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;

namespace FoodOrderingApp.Controllers
{
    public class CartController : BaseController
    {
        public IActionResult Index()
        {
            var cart = SessionCartHelper.GetCart(HttpContext);

            var total = cart.Sum(item => item.Food.Price * item.Quantity);
            ViewBag.CartTotal = total;

            return View(cart);
        }


        public IActionResult AddToCart(int id, string cuisine)
        {
            var cart = SessionCartHelper.GetCart(HttpContext);

            var food = FoodStore.CurrentMenu
                .FirstOrDefault(f => f.Id == id);

            if (food == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var item = cart.FirstOrDefault(c => c.Food.Id == id);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    Food = food,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            SessionCartHelper.SaveCart(HttpContext, cart);

            return RedirectToAction("Index", "Home", new { cuisine = cuisine});
        }

        public IActionResult Increase(int id, string cuisine)
        {
            var cart = SessionCartHelper.GetCart(HttpContext);

            var item = cart.FirstOrDefault(c => c.Food.Id == id);
            if (item != null)
            {
                item.Quantity++;
            }

            SessionCartHelper.SaveCart(HttpContext, cart);

            // 🔁 Redirect back to Home if cuisine exists
            if (!string.IsNullOrEmpty(cuisine))
            {
                return RedirectToAction("Index", "Home", new { cuisine });
            }

            return RedirectToAction("Index");
        }

        public IActionResult Decrease(int id, string cuisine)
        {
            var cart = SessionCartHelper.GetCart(HttpContext);

            var item = cart.FirstOrDefault(c => c.Food.Id == id);
            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
            }

            SessionCartHelper.SaveCart(HttpContext, cart);

            // 🔁 Redirect back to Home if cuisine exists
            if (!string.IsNullOrEmpty(cuisine))
            {
                return RedirectToAction("Index", "Home", new { cuisine });
            }

            return RedirectToAction("Index");
        }


    }
}
