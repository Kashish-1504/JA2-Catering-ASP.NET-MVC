using JA2Catering.Models;
using JA2Catering.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class FoodController : Controller
{
    private readonly ApplicationDbContext _context;

    public FoodController(ApplicationDbContext context)
    {
        _context = context;
    }

    // ✅ SHOW MENU (with category filter)
    public IActionResult Index(string category)
    {
        var foods = _context.Foods.AsQueryable();

        if (!string.IsNullOrEmpty(category) && category != "All")
            foods = foods.Where(f => f.Category == category);

        return View(foods.ToList());
    }

    // ✅ DETAILS
    public IActionResult Details(int id)
    {
        var food = _context.Foods.FirstOrDefault(f => f.Id == id);
        if (food == null)
            return NotFound();

        return View(food);
    }

    // ✅ CREATE (ADMIN ONLY)
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Food food)
    {
        if (ModelState.IsValid)
        {
            _context.Foods.Add(food);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Food");
        }
        return View(food);
    }

    // ✅ EDIT (ADMIN ONLY)
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(int id)
    {
        var food = _context.Foods.Find(id);
        if (food == null)
            return NotFound();

        return View(food);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(Food food)
    {
        if (ModelState.IsValid)
        {
            _context.Foods.Update(food);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        return View(food);
    }

    // ✅ DELETE (ADMIN ONLY)
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var food = _context.Foods.Find(id);
        if (food == null)
            return NotFound();

        return View(food);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var food = await _context.Foods.FindAsync(id);
        if (food != null)
        {
            _context.Foods.Remove(food);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
}