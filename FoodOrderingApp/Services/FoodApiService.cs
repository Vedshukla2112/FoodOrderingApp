using FoodOrderingApp.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace FoodOrderingApp.Services
{
    public class FoodApiService
    {
        private readonly HttpClient _httpClient;

        public FoodApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<FoodItem>> GetMealsByCuisineAsync(string cuisine)
        {
            var foodItems = new List<FoodItem>();

            string url = $"https://www.themealdb.com/api/json/v1/1/filter.php?a={cuisine}";
            var response = await _httpClient.GetStringAsync(url);

            using var jsonDoc = JsonDocument.Parse(response);
            var meals = jsonDoc.RootElement.GetProperty("meals");

            foreach (var meal in meals.EnumerateArray())
            {
                int mealId = int.Parse(meal.GetProperty("idMeal").GetString());

                foodItems.Add(new FoodItem
                {
                    Id = mealId,
                    Name = meal.GetProperty("strMeal").GetString(),
                    ImageUrl = meal.GetProperty("strMealThumb").GetString(),

                    // ✅ UNIQUE & STABLE PRICE PER FOOD ITEM
                    Price = ((mealId % 40)*5) + 100
                });
            }

            return foodItems;
        }
    }
}
