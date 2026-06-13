namespace JA2Catering.Models;

public class UserAddress
{
    public int Id { get; set; }

    public string UserId { get; set; }
    public ApplicationUser User { get; set; }

    public string FullName { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string PhoneNumber { get; set; }

    public bool IsDefault { get; set; }
}
