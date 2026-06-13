using JA2Catering.Data;      // 🔥 ADD THIS (MAIN FIX)
using JA2Catering.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class OrderController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrderController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Place Order (Login Required)
    [Authorize]
    public IActionResult PlaceOrder(int foodId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.Now,
            Status = "Pending",
            Items = new List<OrderItem>
            {
                new OrderItem { FoodId = foodId, Quantity = 1 }
            }
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        return RedirectToAction("MyOrders");
    }

    // My Orders (History)
    [Authorize]
    public IActionResult MyOrders()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var orders = _context.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Food)
            .Where(o => o.UserId == userId)
            .ToList();

        return View(orders);
    }

    // Track Order
    [Authorize]
    public IActionResult Track(int id)
    {
        var order = _context.Orders.Find(id);
        return View(order);
    }

    // Reorder
    [Authorize]
    public IActionResult Reorder(int id)
    {
        var oldOrder = _context.Orders
            .Include(o => o.Items)
            .FirstOrDefault(o => o.Id == id);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var newOrder = new Order
        {
            UserId = userId,
            OrderDate = DateTime.Now,
            Status = "Pending",
            Items = oldOrder.Items.Select(i => new OrderItem
            {
                FoodId = i.FoodId,
                Quantity = i.Quantity
            }).ToList()
        };

        _context.Orders.Add(newOrder);
        _context.SaveChanges();

        return RedirectToAction("MyOrders");
    }
    public IActionResult AllOrders()
    {
        var orders = _context.Orders
            .OrderByDescending(o => o.Id)
            .ToList();

        return View(orders);
    }
}
