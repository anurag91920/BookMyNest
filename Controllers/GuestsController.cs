
using BookMyNest.Data;
using BookMyNest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookMyNest.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GuestsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GuestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Guest List and Search
        public async Task<IActionResult> Index(string searchString)
        {
            var guests = _context.Guests.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                guests = guests.Where(g =>
                    g.GuestName.Contains(searchString) ||
                    g.Email.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            return View(await guests
                .OrderBy(g => g.GuestName)
                .ToListAsync());
        }

        // Add Guest - GET
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Add Guest - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guest guest)
        {
            if (ModelState.IsValid)
            {
                _context.Guests.Add(guest);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Guest added successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(guest);
        }

        // Edit Guest - GET
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
                return NotFound();

            return View(guest);
        }

        // Edit Guest - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Guest guest)
        {
            if (id != guest.GuestId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Guests.Update(guest);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Guest updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(guest);
        }

        // Delete Guest - GET
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var guest = await _context.Guests
                .FirstOrDefaultAsync(g => g.GuestId == id);

            if (guest == null)
                return NotFound();

            return View(guest);
        }

        // Guest Booking History
        public async Task<IActionResult> History(int id)
        {
            var guest = await _context.Guests
                .FirstOrDefaultAsync(g => g.GuestId == id);

            if (guest == null)
                return NotFound();

            var bookings = await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType)
                .Where(b => b.Email == guest.Email)
                .OrderByDescending(b => b.CheckInDate)
                .ToListAsync();

            ViewBag.Guest = guest;

            return View(bookings);
        }

        // Delete Guest - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var guest = await _context.Guests.FindAsync(id);

            if (guest == null)
                return NotFound();

            _context.Guests.Remove(guest);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Guest deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
