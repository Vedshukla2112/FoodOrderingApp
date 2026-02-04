using FoodOrderingApp.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;

namespace FoodOrderingApp.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var cart = SessionCartHelper.GetCart(HttpContext);
            ViewBag.CartCount = cart.Sum(item => item.Quantity);

            base.OnActionExecuting(context);
        }
    }
}
