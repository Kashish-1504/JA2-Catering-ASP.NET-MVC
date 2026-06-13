using System.ComponentModel.DataAnnotations;
namespace JA2Catering.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        [RegularExpression("Pending|Preparing|OutForDelivery|Delivered",
            ErrorMessage = "Invalid order status")]
        public string Status { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
