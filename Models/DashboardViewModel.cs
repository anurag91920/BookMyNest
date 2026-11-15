using BookMyNest.Models;

namespace BookMyNest.Models
{
    public class DashboardViewModel
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int TotalBookings { get; set; }

        public decimal Revenue { get; set; }

        public double OccupancyRate { get; set; }

        public List<Booking> RecentBookings { get; set; } = new();
    }
}