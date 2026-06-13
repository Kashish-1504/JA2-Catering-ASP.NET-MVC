using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JA2Catering.Data;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Dashboard()
    {
        var orders = _context.Orders.ToList();
        return View(orders);
    }

    // Update Order Status
    public IActionResult UpdateStatus(int id, string status)
    {
        var order = _context.Orders.Find(id);
        order.Status = status;

        _context.SaveChanges();

        return RedirectToAction("Dashboard");
    }
}
