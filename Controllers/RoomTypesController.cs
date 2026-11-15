
using BookMyNest.Data;
using BookMyNest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookMyNest.Controllers
{
    public class RoomTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all room types
        public async Task<IActionResult> Index()
        {
            var roomTypes = await _context.RoomTypes
                .OrderBy(r => r.Name)
                .ToListAsync();

            return View(roomTypes);
        }

        // Add Room Type page
        public IActionResult Create()
        {
            return View();
        }

        // Save Room Type
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoomType roomType)
        {
            if (!ModelState.IsValid)
            {
                return View(roomType);
            }

            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Room Type added successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Edit Room Type page
        public async Task<IActionResult> Edit(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
                return NotFound();

            return View(roomType);
        }

        // Update Room Type
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RoomType roomType)
        {
            if (id != roomType.RoomTypeId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(roomType);

            _context.RoomTypes.Update(roomType);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Room Type updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Delete confirmation page
        public async Task<IActionResult> Delete(int id)
        {
            var roomType = await _context.RoomTypes
                .FirstOrDefaultAsync(r => r.RoomTypeId == id);

            if (roomType == null)
                return NotFound();

            return View(roomType);
        }

        // Delete Room Type
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var roomType = await _context.RoomTypes.FindAsync(id);

            if (roomType == null)
                return NotFound();

            // Prevent deleting a type that is assigned to rooms
            bool hasRooms = await _context.Rooms
                .AnyAsync(r => r.RoomTypeId == id);

            if (hasRooms)
            {
                TempData["Error"] =
                    "This Room Type is assigned to rooms. Delete or reassign those rooms first.";

                return RedirectToAction(nameof(Index));
            }

            _context.RoomTypes.Remove(roomType);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Room Type deleted successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
