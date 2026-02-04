using FoodOrderingApp.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace FoodOrderingApp.Helpers
{
    public static class SessionCartHelper
    {
        private const string CartKey = "Cart";

        public static List<CartItem> GetCart(HttpContext context)
        {
            var cartJson = context.Session.GetString(CartKey);

            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }

            return JsonConvert.DeserializeObject<List<CartItem>>(cartJson);
        }

        public static void SaveCart(HttpContext context, List<CartItem> cart)
        {
            var cartJson = JsonConvert.SerializeObject(cart);
            context.Session.SetString(CartKey, cartJson);
        }

        public static void ClearCart(HttpContext context)
        {
            context.Session.Remove(CartKey);
        }
    }
}
