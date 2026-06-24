using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ResturantBooking.Models;

namespace ResturantBooking.Controllers
{
    public class MenuItemController : Controller
    {
        private readonly Context _context;
        public MenuItemController(Context context) => _context = context;

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");

        public async Task<IActionResult> Index(int? restaurantId)
        {
            var query = _context.MenuItems.Include(m => m.Restaurant).AsQueryable();
            if (restaurantId.HasValue)
                query = query.Where(m => m.RestaurantId == restaurantId);

            ViewBag.RestaurantId = restaurantId;
            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Create(int? restaurantId)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", restaurantId);
            return View(new MenuItem { RestaurantId = restaurantId ?? 0 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuItem model)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            ModelState.Remove("Restaurant");

            if (!ModelState.IsValid)
            {
                ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", model.RestaurantId);
                return View(model);
            }

            _context.MenuItems.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { restaurantId = model.RestaurantId });
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return NotFound();
            ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", item.RestaurantId);
            return View(item);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MenuItem model)
        {
            if (id != model.Id) return BadRequest();
            ModelState.Remove("Restaurant");

            if (!ModelState.IsValid)
            {
                ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", model.RestaurantId);
                return View(model);
            }

            var existing = await _context.MenuItems.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Name = model.Name;
            existing.Description = model.Description;
            existing.Price = model.Price;
            existing.ImageUrl = model.ImageUrl;
            existing.RestaurantId = model.RestaurantId;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { restaurantId = model.RestaurantId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var item = await _context.MenuItems.Include(m => m.Restaurant).FirstOrDefaultAsync(m => m.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return NotFound();
            int restaurantId = item.RestaurantId;
            _context.MenuItems.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { restaurantId });
        }
    }
}
