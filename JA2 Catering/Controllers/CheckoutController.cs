using JA2Catering.Data;
using JA2Catering.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JA2Catering.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ✅ SHOW CHECKOUT PAGE
        public async Task<IActionResult> Index()
        {
            var cartItems = _context.CartItems.ToList();

            var user = await _userManager.GetUserAsync(User);

            UserAddress defaultAddress = null;

            if (user != null)
            {
                // Get default address
                defaultAddress = _context.UserAddresses
                    .FirstOrDefault(a => a.UserId == user.Id && a.IsDefault);

                // Send all addresses to view (dropdown)
                ViewBag.Addresses = _context.UserAddresses
                    .Where(a => a.UserId == user.Id)
                    .ToList();
            }

            var model = new CheckoutPageViewModel
            {
                CartItems = cartItems,
                FullName = defaultAddress?.FullName,
                Address = defaultAddress?.Address,
                City = defaultAddress?.City,
                PhoneNumber = defaultAddress?.PhoneNumber
            };

            return View(model);
        }

        // ✅ PLACE ORDER
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(CheckoutPageViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            // ✅ Get ONLY current user's cart
            var cartItems = _context.CartItems
                .Where(c => c.UserId == user.Id)
                .ToList();

            if (!cartItems.Any())
            {
                return RedirectToAction("Index");
            }

            // ✅ SAFETY: Remove invalid FoodId (prevents crash)
            cartItems = cartItems
                .Where(c => _context.Foods.Any(f => f.Id == c.FoodId))
                .ToList();

            // ✅ SAVE ADDRESS
            if (user != null)
            {
                var oldAddresses = _context.UserAddresses
                    .Where(a => a.UserId == user.Id)
                    .ToList();

                foreach (var addr in oldAddresses)
                {
                    addr.IsDefault = false;
                }

                var newAddress = new UserAddress
                {
                    UserId = user.Id,
                    FullName = model.FullName,
                    Address = model.Address,
                    City = model.City,
                    PhoneNumber = model.PhoneNumber,
                    IsDefault = true
                };

                _context.UserAddresses.Add(newAddress);
            }

            // ✅ CREATE ORDER (FIXED)
            var order = new Order
            {
                UserId = user?.Id ?? "Guest",
                Status = "Pending",
                OrderDate = DateTime.Now,

                Items = cartItems.Select(c => new OrderItem
                {
                    FoodId = c.FoodId,
                    Quantity = c.Quantity   // ✅ IMPORTANT FIX
                }).ToList()
            };

            _context.Orders.Add(order);

            // ✅ CLEAR ONLY USER CART
            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            return RedirectToAction("Success");
        }

        // ✅ SUCCESS PAGE
        public IActionResult Success()
        {
            return View();
        }
    }
}
