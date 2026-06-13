namespace JA2Catering.Models;
using System.ComponentModel.DataAnnotations;

public class Food
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Food name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2-100 characters")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Category is required")]
    public string Category { get; set; } // Lunch, Dinner, Cuisine

    [Required(ErrorMessage = "Price is required")]
    [Range(1, 10000, ErrorMessage = "Price must be between 1 and 10000")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Image URL is required")]
    [Url(ErrorMessage = "Enter a valid image URL")]
    public string ImageUrl { get; set; }
    public string Description { get; set; }
}
