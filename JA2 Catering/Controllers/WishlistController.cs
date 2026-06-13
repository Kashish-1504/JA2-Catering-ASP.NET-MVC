using JA2Catering.Data;
using JA2Catering.Models;
using Microsoft.AspNetCore.Mvc;

public class WishlistController : Controller
{
    private readonly ApplicationDbContext _context;

    public WishlistController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var items = _context.WishlistItems.ToList();
        return View(items);
    }

    public IActionResult Add(int id)
    {
        var food = _context.Foods.FirstOrDefault(f => f.Id == id);

        if (food == null)
        {
            return NotFound();
        }

        var item = new WishlistItem
        {
            FoodId = food.Id,          // ✅ correct
            FoodName = food.Name,
            Price = food.Price,
            ImageUrl = food.ImageUrl
        };

        _context.WishlistItems.Add(item);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
    public IActionResult Remove(int id)
    {
        var item = _context.WishlistItems.Find(id);

        if (item != null)
        {
            _context.WishlistItems.Remove(item);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}
