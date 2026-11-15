using BookMyNest.Data;
using BookMyNest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BookMyNest.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            int totalRooms = await _context.Rooms.CountAsync();

            int availableRooms = await _context.Rooms
                .CountAsync(r => r.Status == "Available");

            int occupiedRooms = await _context.Rooms
                .CountAsync(r => r.Status == "Occupied");

            int totalBookings = await _context.Bookings.CountAsync();

            decimal revenue = await _context.Bookings
                .Where(b => b.Status != "Cancelled")
                .SumAsync(b => (decimal?)b.TotalAmount) ?? 0;

            double occupancyRate = totalRooms == 0
                ? 0
                : (double)occupiedRooms / totalRooms * 100;

            var recentBookings = await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType)
                .OrderByDescending(b => b.BookingId)
                .Take(5)
                .ToListAsync();

            var model = new DashboardViewModel
            {
                TotalRooms = totalRooms,
                AvailableRooms = availableRooms,
                OccupiedRooms = occupiedRooms,
                TotalBookings = totalBookings,
                Revenue = revenue,
                OccupancyRate = occupancyRate,
                RecentBookings = recentBookings
            };

            return View(model);
        }
    }
}