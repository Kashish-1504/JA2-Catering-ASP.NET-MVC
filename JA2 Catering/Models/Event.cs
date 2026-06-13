using System.ComponentModel.DataAnnotations;

namespace JA2Catering.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Event name is required")]
        [StringLength(100)]
        public string Name { get; set; } // Birthday, Wedding

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(100, 100000, ErrorMessage = "Price must be valid")]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }
    }
}
