
using BookMyNest.Data;
using BookMyNest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookMyNest.Controllers
{
    public class RoomsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RoomsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all rooms
        public async Task<IActionResult> Index()
        {
            var rooms = await _context.Rooms
                .Include(r => r.RoomType)
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();

            return View(rooms);
        }

        // Add room page
        public async Task<IActionResult> Create()
        {
            await LoadRoomTypes();
            return View();
        }

        // Save room
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Room room)
        {
            if (await _context.Rooms.AnyAsync(
                r => r.RoomNumber == room.RoomNumber))
            {
                ModelState.AddModelError(
                    "RoomNumber", "Room number already exists.");
            }

            if (!ModelState.IsValid)
            {
                await LoadRoomTypes(room.RoomTypeId);
                return View(room);
            }

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Edit room page
        public async Task<IActionResult> Edit(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            await LoadRoomTypes(room.RoomTypeId);
            return View(room);
        }

        // Update room
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Room room)
        {
            if (id != room.RoomId)
                return BadRequest();

            if (await _context.Rooms.AnyAsync(
                r => r.RoomNumber == room.RoomNumber &&
                     r.RoomId != id))
            {
                ModelState.AddModelError(
                    "RoomNumber", "Room number already exists.");
            }

            if (!ModelState.IsValid)
            {
                await LoadRoomTypes(room.RoomTypeId);
                return View(room);
            }

            _context.Rooms.Update(room);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Delete confirmation page
        public async Task<IActionResult> Delete(int id)
        {
            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.RoomId == id);

            if (room == null)
                return NotFound();

            return View(room);
        }

        // Delete room
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var room = await _context.Rooms.FindAsync(id);

            if (room == null)
                return NotFound();

            //if (await _context.Bookings.AnyAsync(
            //    b => b.RoomId == id && b.Status != "Cancelled"))
            //{
            //    TempData["Error"] =
            //        "Room has booking history and cannot be deleted.";

            //    return RedirectToAction(nameof(Index));
            //}

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadRoomTypes(int? selectedId = null)
        {
            var types = await _context.RoomTypes
                .OrderBy(r => r.Name)
                .ToListAsync();

            ViewBag.RoomTypeId = new SelectList(
                types, "RoomTypeId", "Name", selectedId);
        }
    }
}
