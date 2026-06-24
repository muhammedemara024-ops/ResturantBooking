using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ResturantBooking.Models;

namespace ResturantBooking.Controllers
{
    public class TableController : Controller
    {
        private readonly Context _context;
        public TableController(Context context) => _context = context;

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");
        private string? CurrentRole => HttpContext.Session.GetString("UserRole");

        public async Task<IActionResult> Index(int? restaurantId)
        {
            var query = _context.Tables.Include(t => t.Restaurant).AsQueryable();
            if (restaurantId.HasValue)
                query = query.Where(t => t.RestaurantId == restaurantId);

            ViewBag.RestaurantId = restaurantId;
            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Create(int? restaurantId)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            var restaurants = CurrentRole == "Admin"
                ? await _context.Restaurants.ToListAsync()
                : await _context.Restaurants.Where(r => r.OwnerId == CurrentUserId).ToListAsync();

            ViewBag.Restaurants = new SelectList(restaurants, "Id", "Name", restaurantId);
            return View(new Table { RestaurantId = restaurantId ?? 0 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Table model)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            ModelState.Remove("Restaurant");
            ModelState.Remove("Bookings");

            if (!ModelState.IsValid)
            {
                ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", model.RestaurantId);
                return View(model);
            }

            _context.Tables.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { restaurantId = model.RestaurantId });
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var table = await _context.Tables.Include(t => t.Restaurant).FirstOrDefaultAsync(t => t.Id == id);
            if (table == null) return NotFound();

            ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", table.RestaurantId);
            return View(table);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Table model)
        {
            if (id != model.Id) return BadRequest();

            ModelState.Remove("Restaurant");
            ModelState.Remove("Bookings");

            if (!ModelState.IsValid)
            {
                ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", model.RestaurantId);
                return View(model);
            }

            var existing = await _context.Tables.FindAsync(id);
            if (existing == null) return NotFound();

            existing.TableNumber = model.TableNumber;
            existing.Capacity = model.Capacity;
            existing.IsAvailable = model.IsAvailable;
            existing.RestaurantId = model.RestaurantId;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { restaurantId = model.RestaurantId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var table = await _context.Tables.Include(t => t.Restaurant).FirstOrDefaultAsync(t => t.Id == id);
            if (table == null) return NotFound();
            return View(table);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null) return NotFound();

            int restaurantId = table.RestaurantId;
            _context.Tables.Remove(table);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { restaurantId });
        }
    }
}
