namespace JA2Catering.Models
{
    public class Booking
    {
        public int Id { get; set; }

        // EVENT INFO
        public string EventName { get; set; }
        public string PackageName { get; set; }

        // USER DETAILS
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }

        // EVENT DETAILS
        public int Guests { get; set; }
        public DateTime EventDate { get; set; }
        public string EventTime { get; set; }

        // ADDRESS DETAILS
        public string Address { get; set; }
        public string City { get; set; }
        public string Pincode { get; set; }

        // EXTRA OPTIONS
        public string? SpecialRequest { get; set; }

        // PAYMENT
        public decimal Price { get; set; }
        public string? PaymentStatus { get; set; }
        public string? UserName { get; set; }
        public DateTime BookingDate { get; set; } = DateTime.Now;
    }
}
