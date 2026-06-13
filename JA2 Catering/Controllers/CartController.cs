using JA2Catering.Data;
using JA2Catering.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Authorize] // 🔥 VERY IMPORTANT
[Route("Cart")]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // ✅ Show only logged-in user's cart
    [HttpGet("Index")]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        var items = _context.CartItems
            .Where(c => c.UserId == user.Id)
            .ToList();

        return View(items);
    }

    // ✅ Add to cart (only for logged-in user)
    [HttpGet("Add")]
    public async Task<IActionResult> Add(int id)
    {
        var food = _context.Foods.FirstOrDefault(f => f.Id == id);

        if (food == null)
        {
            return Content("Food not found (ID = " + id + ")");
        }

        var user = await _userManager.GetUserAsync(User);

        var existingItem = _context.CartItems
            .FirstOrDefault(c => c.FoodId == id && c.UserId == user.Id);

        if (existingItem != null)
        {
            existingItem.Quantity += 1; // ✅ increase quantity
        }
        else
        {
            var item = new CartItem
            {
                FoodId = food.Id,
                FoodName = food.Name,
                Price = food.Price,
                ImageUrl = food.ImageUrl,
                Quantity = 1,   // ✅ set initial quantity
                UserId = user.Id
            };

            _context.CartItems.Add(item);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    // ✅ Remove only user's item
    [HttpGet("Remove")]
    public async Task<IActionResult> Remove(int id)
    {
        var user = await _userManager.GetUserAsync(User);

        var item = _context.CartItems
            .FirstOrDefault(c => c.Id == id && c.UserId == user.Id);

        if (item != null)
        {
            _context.CartItems.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
    [HttpGet("Increase/{id}")]
    public async Task<IActionResult> Increase(int id)
    {
        var user = await _userManager.GetUserAsync(User);

        var item = _context.CartItems
            .FirstOrDefault(c => c.Id == id && c.UserId == user.Id);

        if (item != null)
        {
            item.Quantity += 1;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
    [HttpGet("Decrease/{id}")]
    public async Task<IActionResult> Decrease(int id)
    {
        var user = await _userManager.GetUserAsync(User);

        var item = _context.CartItems
            .FirstOrDefault(c => c.Id == id && c.UserId == user.Id);

        if (item != null)
        {
            if (item.Quantity > 1)
            {
                item.Quantity -= 1;
            }
            else
            {
                _context.CartItems.Remove(item);
            }

            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
}