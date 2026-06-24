using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResturantBooking.Models;

namespace ResturantBooking.Controllers
{
    public class TimeSlotController : Controller
    {
        private readonly Context _context;
        public TimeSlotController(Context context) => _context = context;

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");
        private string? CurrentRole => HttpContext.Session.GetString("UserRole");

        public async Task<IActionResult> Index()
        {
            return View(await _context.TimeSlots.ToListAsync());
        }

        public IActionResult Create()
        {
            if (CurrentRole != "Admin") return RedirectToAction("Index");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TimeSlot model)
        {
            if (CurrentRole != "Admin") return RedirectToAction("Index");
            ModelState.Remove("Bookings");

            if (!ModelState.IsValid) return View(model);

            _context.TimeSlots.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (CurrentRole != "Admin") return RedirectToAction("Index");
            var slot = await _context.TimeSlots.FindAsync(id);
            if (slot == null) return NotFound();
            return View(slot);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TimeSlot model)
        {
            if (id != model.Id) return BadRequest();
            ModelState.Remove("Bookings");

            if (!ModelState.IsValid) return View(model);

            var existing = await _context.TimeSlots.FindAsync(id);
            if (existing == null) return NotFound();

            existing.StartTime = model.StartTime;
            existing.EndTime = model.EndTime;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (CurrentRole != "Admin") return RedirectToAction("Index");
            var slot = await _context.TimeSlots.FindAsync(id);
            if (slot == null) return NotFound();
            return View(slot);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var slot = await _context.TimeSlots.FindAsync(id);
            if (slot != null) { _context.TimeSlots.Remove(slot); await _context.SaveChangesAsync(); }
            return RedirectToAction("Index");
        }
    }
}
