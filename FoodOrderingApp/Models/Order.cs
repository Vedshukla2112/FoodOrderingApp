using System.Collections.Generic;

namespace FoodOrderingApp.Models
{
    public class Order
    {
        public List<CartItem> Items { get; set; }
        public decimal TotalAmount { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string PaymentMethod { get; set; }
    }
}
