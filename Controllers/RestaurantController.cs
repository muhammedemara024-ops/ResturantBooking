using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResturantBooking.Models;

namespace ResturantBooking.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly Context _context;
        private readonly IWebHostEnvironment _env;
        private const int PageSize = 6;

        public RestaurantController(Context context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private int? CurrentUserId => HttpContext.Session.GetInt32("UserId");
        private string? CurrentRole => HttpContext.Session.GetString("UserRole");

        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            var query = _context.Restaurants
                .Include(r => r.Owner)
                .Include(r => r.Reviews)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(r =>
                    r.Name.Contains(search) ||
                    r.Address.Contains(search) ||
                    (r.Description != null && r.Description.Contains(search)));

            int totalItems = await query.CountAsync();
            var restaurants = await query
                .OrderBy(r => r.Name)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)PageSize);
            ViewBag.TotalItems = totalItems;

            return View(restaurants);
        }

        public async Task<IActionResult> Details(int id)
        {
            var restaurant = await _context.Restaurants
                .Include(r => r.Owner)
                .Include(r => r.Tables)
                .Include(r => r.MenuItems)
                .Include(r => r.Reviews!).ThenInclude(rv => rv.Customer)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (restaurant == null) return NotFound();
            return View(restaurant);
        }

        public IActionResult Create()
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            if (CurrentRole != "RestaurantOwner" && CurrentRole != "Admin")
            {
                TempData["Error"] = "Only Restaurant Owners can create restaurants.";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Restaurant model, IFormFile? imageFile)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");

            model.OwnerId = CurrentUserId.Value;
            ModelState.Remove("Owner");
            ModelState.Remove("Tables");
            ModelState.Remove("MenuItems");
            ModelState.Remove("Reviews");
            ModelState.Remove("ImageUrl");
            ModelState.Remove("imageFile");

            if (!ModelState.IsValid) return View(model);

            if (imageFile != null && imageFile.Length > 0)
                model.ImageUrl = await SaveImage(imageFile, "restaurants");

            _context.Restaurants.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Restaurant created successfully!";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var restaurant = await _context.Restaurants.FindAsync(id);
            if (restaurant == null) return NotFound();
            if (CurrentRole != "Admin" && restaurant.OwnerId != CurrentUserId)
            {
                TempData["Error"] = "You are not authorized to edit this restaurant.";
                return RedirectToAction("Index");
            }
            return View(restaurant);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Restaurant model, IFormFile? imageFile, bool removeImage = false)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            if (id != model.Id) return BadRequest();

            var existing = await _context.Restaurants.FindAsync(id);
            if (existing == null) return NotFound();
            if (CurrentRole != "Admin" && existing.OwnerId != CurrentUserId) return Forbid();

            ModelState.Remove("Owner");
            ModelState.Remove("Tables");
            ModelState.Remove("MenuItems");
            ModelState.Remove("Reviews");
            ModelState.Remove("ImageUrl");
            ModelState.Remove("imageFile");

            if (!ModelState.IsValid) return View(model);

            existing.Name = model.Name;
            existing.Address = model.Address;
            existing.PhoneNumber = model.PhoneNumber;
            existing.Description = model.Description;

            if (removeImage && !string.IsNullOrEmpty(existing.ImageUrl))
            {
                DeleteImage(existing.ImageUrl);
                existing.ImageUrl = null;
            }
            else if (imageFile != null && imageFile.Length > 0)
            {
                if (!string.IsNullOrEmpty(existing.ImageUrl))
                    DeleteImage(existing.ImageUrl);
                existing.ImageUrl = await SaveImage(imageFile, "restaurants");
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Restaurant updated.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var restaurant = await _context.Restaurants
                .Include(r => r.Owner)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (restaurant == null) return NotFound();
            if (CurrentRole != "Admin" && restaurant.OwnerId != CurrentUserId)
            {
                TempData["Error"] = "Not authorized.";
                return RedirectToAction("Index");
            }
            return View(restaurant);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (CurrentUserId == null) return RedirectToAction("Login", "Account");
            var restaurant = await _context.Restaurants.FindAsync(id);
            if (restaurant == null) return NotFound();

            if (!string.IsNullOrEmpty(restaurant.ImageUrl))
                DeleteImage(restaurant.ImageUrl);

            _context.Restaurants.Remove(restaurant);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Restaurant deleted.";
            return RedirectToAction("Index");
        }

        private async Task<string> SaveImage(IFormFile file, string folder)
        {
            var allowedExt = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExt.Contains(ext))
                throw new InvalidOperationException("Invalid image type.");

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", folder);
            Directory.CreateDirectory(uploadsFolder);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/uploads/{folder}/{fileName}";
        }

        private void DeleteImage(string imageUrl)
        {
            try
            {
                var fullPath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
                if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
            }
            catch { }
        }
    }
}
