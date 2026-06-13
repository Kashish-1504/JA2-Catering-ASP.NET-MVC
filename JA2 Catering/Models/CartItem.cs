namespace JA2Catering.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public int FoodId { get; set; }
        public string FoodName { get; set; }
        public decimal Price { get; set; }

        public string ImageUrl { get; set; }

        public int Quantity { get; set; }   // ✅ ADD THIS

        public string UserId { get; set; }
    }
}