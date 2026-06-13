using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JA2Catering.Data;
using JA2Catering.Models;

namespace JA2Catering.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ OPEN BOOKING PAGE
        [Authorize]
        public IActionResult Create(string eventName, string packageName, decimal price)
        {
            var booking = new Booking
            {
                EventName = eventName,
                PackageName = packageName,
                Price = price
            };

            return View(booking);
        }

        [HttpPost]
        [Authorize]
        public IActionResult Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                           ?? User.Identity?.Name;

                booking.UserName = email?.Trim().ToLower();
                booking.PaymentStatus = "Pending";
                booking.BookingDate = DateTime.Now;

                _context.Bookings.Add(booking);
                _context.SaveChanges();

                return RedirectToAction("Success");
            }

            return View(booking);
        }

        // ✅ SUCCESS PAGE
        public IActionResult Success()
        {
            return View();
        }
        [Authorize]
        public IActionResult MyBookings()
        {
            var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                       ?? User.Identity?.Name;

            email = email?.Trim().ToLower();

            var bookings = _context.Bookings
                .Where(b => b.UserName.ToLower() == email)
                .OrderByDescending(b => b.BookingDate)
                .ToList();

            return View(bookings);
        }
    }
}
