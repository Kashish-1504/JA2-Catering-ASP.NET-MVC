using JA2Catering.Models;

public class CheckoutPageViewModel
{
    public List<CartItem> CartItems { get; set; }

    public string FullName { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string PhoneNumber { get; set; }
}