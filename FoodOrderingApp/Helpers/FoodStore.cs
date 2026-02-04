using FoodOrderingApp.Models;
using System.Collections.Generic;

namespace FoodOrderingApp.Helpers
{
    public static class FoodStore
    {
        public static List<FoodItem> CurrentMenu { get; set; }
            = new List<FoodItem>();
    }
}
