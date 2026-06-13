using System.ComponentModel.DataAnnotations;

namespace JA2Catering.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Food is required")]
        public int FoodId { get; set; }

        [Range(1, 100, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required]
        public int OrderId { get; set; }

        // 🔥 THIS IS THE FIX
        public Food Food { get; set; }
    }
}