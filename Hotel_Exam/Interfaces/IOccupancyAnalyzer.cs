using Hotel_Exam.Models;

namespace Hotel_Exam.Interfaces
{
    public interface IOccupancyAnalyzer
    {
        double OccupancyPercent(List<Booking> bookings, int totalRooms, DateTime startDate, DateTime endDate);
    }
}
