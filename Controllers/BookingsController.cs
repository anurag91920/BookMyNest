
using BookMyNest.Data;
using BookMyNest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookMyNest.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all bookings
        public async Task<IActionResult> Index()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType)
                .OrderByDescending(b => b.BookingId)
                .ToListAsync();

            return View(bookings);
        }

        // Create booking page
        public async Task<IActionResult> Create()
        {
            await LoadRooms();
            return View();
        }


        // Guest Check-In
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
                return NotFound();

            if (booking.Status != "Booked")
            {
                TempData["Error"] = "Only booked reservations can be checked in.";
                return RedirectToAction(nameof(Index));
            }

            booking.Status = "Checked-In";

            if (booking.Room != null)
                booking.Room.Status = "Occupied";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Guest checked in successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Guest Check-Out
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOut(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
                return NotFound();

            if (booking.Status != "Checked-In")
            {
                TempData["Error"] = "Only checked-in guests can be checked out.";
                return RedirectToAction(nameof(Index));
            }

            booking.Status = "Checked-Out";

            if (booking.Room != null)
                booking.Room.Status = "Available";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Guest checked out successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Cancel Booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
                return NotFound();

            if (booking.Status != "Booked")
            {
                TempData["Error"] = "Only booked reservations can be cancelled.";
                return RedirectToAction(nameof(Index));
            }

            booking.Status = "Cancelled";

            await _context.SaveChangesAsync();

            TempData["Success"] = "Booking cancelled successfully!";

            return RedirectToAction(nameof(Index));
        }


        // Save booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking booking)
        {
            if (booking.CheckInDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "CheckInDate", "Check-in date cannot be in the past.");
            }

            if (booking.CheckOutDate.Date <= booking.CheckInDate.Date)
            {
                ModelState.AddModelError(
                    "CheckOutDate", "Check-out must be after check-in.");
            }

            var room = await _context.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefaultAsync(r => r.RoomId == booking.RoomId);

            if (room == null)
            {
                ModelState.AddModelError(
                    "RoomId", "Please select a valid room.");
            }
            else
            {
                if (room.Status == "Maintenance")
                {
                    ModelState.AddModelError(
                        "RoomId", "This room is under maintenance.");
                }

                if (room.RoomType != null &&
                    booking.NumberOfGuests > room.RoomType.Capacity)
                {
                    ModelState.AddModelError(
                        "NumberOfGuests",
                        "Guest count exceeds room capacity.");
                }

                bool isAlreadyBooked = await _context.Bookings.AnyAsync(b =>
                    b.RoomId == booking.RoomId &&
                    b.Status != "Cancelled" &&
                    b.CheckInDate < booking.CheckOutDate &&
                    b.CheckOutDate > booking.CheckInDate);

                if (isAlreadyBooked)
                {
                    ModelState.AddModelError(
                        "RoomId",
                        "This room is already booked for selected dates.");
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadRooms(booking.RoomId);
                return View(booking);
            }

            int totalNights =
                (booking.CheckOutDate.Date - booking.CheckInDate.Date).Days;

            booking.TotalAmount =
                totalNights * room!.RoomType!.PricePerNight;

            booking.Status = "Booked";

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Booking created successfully!";

            return RedirectToAction(nameof(Index));
        }


        // View Booking Invoice
        public async Task<IActionResult> Invoice(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        private async Task LoadRooms(int? selectedId = null)
        {
            var rooms = await _context.Rooms
                .Include(r => r.RoomType)
                .Where(r => r.Status != "Maintenance")
                .OrderBy(r => r.RoomNumber)
                .ToListAsync();

            ViewBag.RoomId = new SelectList(
                rooms.Select(r => new
                {
                    r.RoomId,
                    DisplayName = r.RoomNumber + " - " +
                                  (r.RoomType != null
                                      ? r.RoomType.Name
                                      : "Unknown")
                }),
                "RoomId",
                "DisplayName",
                selectedId
            );
        }
    }
}
