using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResturantBooking.Models;

namespace ResturantBooking.Controllers
{
    public class HomeController : Controller
    {
        private readonly Context _context;
        public HomeController(Context context) => _context = context;

        public async Task<IActionResult> Index()
        {
            ViewBag.RestaurantCount = await _context.Restaurants.CountAsync();
            ViewBag.BookingCount = await _context.Bookings.CountAsync();
            ViewBag.UserCount = await _context.Users.CountAsync();

            var featured = await _context.Restaurants
                .Include(r => r.Reviews)
                .Include(r => r.Tables)
                .Take(6)
                .ToListAsync();

            return View(featured);
        }

        public IActionResult Privacy() => View();
    }
}
