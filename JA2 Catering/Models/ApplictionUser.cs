namespace JA2Catering.Models;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100)]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Address is required")]
    public string Address { get; set; }
}
