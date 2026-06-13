using JA2Catering.Models;
using JA2Catering.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace JA2Catering.Controllers
{
    public class EventController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EventController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ SHOW ALL EVENTS
        public IActionResult Index()
        {
            var events = _context.Events.ToList();
            return View(events);
        }

        // ✅ DETAILS
        public IActionResult Details(int id)
        {
            var ev = _context.Events.FirstOrDefault(e => e.Id == id);

            if (ev == null)
                return NotFound();

            return View(ev);
        }

        // ✅ CREATE (GET)
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // ✅ CREATE (POST)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Event ev)
        {
            if (ModelState.IsValid)
            {
                _context.Events.Add(ev);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(ev);
        }

        // ✅ EDIT (GET)
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var ev = _context.Events.Find(id);

            if (ev == null)
                return NotFound();

            return View(ev);
        }

        // ✅ EDIT (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Event ev)
        {
            if (ModelState.IsValid)
            {
                var existing = _context.Events.Find(ev.Id);

                if (existing == null)
                    return NotFound();

                existing.Name = ev.Name;
                existing.Description = ev.Description;
                existing.Price = ev.Price;
                existing.ImageUrl = ev.ImageUrl;

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(ev);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var ev = _context.Events.Find(id);

            if (ev != null)
            {
                _context.Events.Remove(ev);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
