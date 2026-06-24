using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ResturantBooking.Models;

namespace ResturantBooking.Controllers
{
    public class BookingController : Controller
    {
        private readonly Context _context;
        private const int PageSize = 8;

        public BookingController(Context context) => _context = context;

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");
        private string? CurrentRole => HttpContext.Session.GetString("UserRole");

        public async Task<IActionResult> Index(int page = 1)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            IQueryable<Booking> query = _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Table).ThenInclude(t => t.Restaurant)
                .Include(b => b.TimeSlot);

            if (CurrentRole == "Customer")
                query = query.Where(b => b.CustomerId == CurrentUserId);
            else if (CurrentRole == "RestaurantOwner")
                query = query.Where(b => b.Table.Restaurant.OwnerId == CurrentUserId);

            int total = await query.CountAsync();
            var bookings = await query
                .OrderByDescending(b => b.BookingDate)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)PageSize);

            return View(bookings);
        }

        public async Task<IActionResult> Create(int? restaurantId)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            await ReloadCreateDropdowns(new Booking(), restaurantId);
            return View(new Booking { BookingDate = DateTime.Today.AddDays(1), CustomerId = CurrentUserId.Value });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking model)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            model.CustomerId = CurrentUserId.Value;

            bool conflict = await _context.Bookings.AnyAsync(b =>
                b.TableId == model.TableId &&
                b.TimeSlotId == model.TimeSlotId &&
                b.BookingDate.Date == model.BookingDate.Date &&
                b.Status != BookingStatus.Cancelled);

            if (conflict)
                ModelState.AddModelError("", "This table is already booked for the selected date and time slot.");

            ModelState.Remove("Customer"); ModelState.Remove("Table"); ModelState.Remove("TimeSlot");

            if (!ModelState.IsValid) { await ReloadCreateDropdowns(model); return View(model); }

            _context.Bookings.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Booking confirmed!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Table).ThenInclude(t => t.Restaurant)
                .Include(b => b.TimeSlot)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            if (CurrentRole == "Customer" && booking.CustomerId != CurrentUserId) return Forbid();
            await ReloadCreateDropdowns(booking);
            return View(booking);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking model)
        {
            if (id != model.Id) return BadRequest();
            ModelState.Remove("Customer"); ModelState.Remove("Table"); ModelState.Remove("TimeSlot");
            if (!ModelState.IsValid) { await ReloadCreateDropdowns(model); return View(model); }

            var existing = await _context.Bookings.FindAsync(id);
            if (existing == null) return NotFound();

            existing.TableId = model.TableId;
            existing.TimeSlotId = model.TimeSlotId;
            existing.BookingDate = model.BookingDate;
            existing.NumberOfGuests = model.NumberOfGuests;
            existing.Status = model.Status;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Booking updated.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, BookingStatus status)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();
            booking.Status = status;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Status updated.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var booking = await _context.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Table).ThenInclude(t => t.Restaurant)
                .Include(b => b.TimeSlot)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null) { _context.Bookings.Remove(booking); await _context.SaveChangesAsync(); }
            TempData["Success"] = "Booking removed.";
            return RedirectToAction("Index");
        }

        private async Task ReloadCreateDropdowns(Booking model, int? restaurantId = null)
        {
            ViewBag.Restaurants = new SelectList(await _context.Restaurants.ToListAsync(), "Id", "Name", restaurantId);
            ViewBag.Tables = new SelectList(await _context.Tables.Include(t => t.Restaurant).ToListAsync(), "Id", "TableNumber", model.TableId);
            ViewBag.TimeSlots = new SelectList(await _context.TimeSlots.ToListAsync(), "Id", "DisplayTime", model.TimeSlotId);
        }
    }
}
