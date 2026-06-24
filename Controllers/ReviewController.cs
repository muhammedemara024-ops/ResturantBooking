using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ResturantBooking.Models;

namespace ResturantBooking.Controllers
{
    public class ReviewController : Controller
    {
        private readonly Context _context;
        public ReviewController(Context context) => _context = context;

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");
        private string? CurrentRole => HttpContext.Session.GetString("UserRole");

        public async Task<IActionResult> Index(int? restaurantId)
        {
            var query = _context.Reviews
                .Include(r => r.Customer)
                .Include(r => r.Restaurant)
                .AsQueryable();

            if (restaurantId.HasValue)
                query = query.Where(r => r.RestaurantId == restaurantId);

            ViewBag.RestaurantId = restaurantId;
            return View(await query.OrderByDescending(r => r.CreatedAt).ToListAsync());
        }

        public async Task<IActionResult> Create(int? restaurantId)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", restaurantId);
            return View(new Review { RestaurantId = restaurantId ?? 0, Rating = 5 });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review model)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            model.CustomerId = CurrentUserId.Value;
            model.CreatedAt = DateTime.Now;

            ModelState.Remove("Customer");
            ModelState.Remove("Restaurant");

            if (!ModelState.IsValid)
            {
                ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", model.RestaurantId);
                return View(model);
            }

            _context.Reviews.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Review submitted!";
            return RedirectToAction("Index", new { restaurantId = model.RestaurantId });
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var review = await _context.Reviews
                .Include(r => r.Customer)
                .Include(r => r.Restaurant)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (review == null) return NotFound();

            if (CurrentRole != "Admin" && review.CustomerId != CurrentUserId)
                return Forbid();

            return View(review);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review != null) { _context.Reviews.Remove(review); await _context.SaveChangesAsync(); }
            return RedirectToAction("Index");
        }
    }
}
