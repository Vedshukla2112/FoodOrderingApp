using FoodOrderingApp.Models;
using FoodOrderingApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FoodOrderingApp.Controllers
{
    public class PaymentController : BaseController
    {
        public IActionResult Index()
        {
            var cart = SessionCartHelper.GetCart(HttpContext);

            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Pay(Order order)
        {
            var cart = SessionCartHelper.GetCart(HttpContext);

            if (cart == null || cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            // ✅ merge form data + cart data
            order.Items = cart;
            order.TotalAmount = cart.Sum(i => i.Food.Price * i.Quantity);

            // ✅ clear cart after success
            SessionCartHelper.ClearCart(HttpContext);

            return View("Confirmation", order);
        }
    }
}
