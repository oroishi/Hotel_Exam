using Hotel_Exam.Interfaces;
using Hotel_Exam.Models;

namespace Hotel_Exam.BusinessLogic
{
    public class OccupancyAnalyzer : IOccupancyAnalyzer
    {
        public double OccupancyPercent(List<Booking> bookings, int totalRooms, DateTime startDate, DateTime endDate)
        {
            if (totalRooms <= 0)
            {
                throw new ArgumentException("Число номеров должно быть больше нуля");
            }

            if (endDate <= startDate)
            {
                throw new ArgumentException("Дата окончания должна быть позже даты начала");
            }

            int activeBookings = bookings.Count(b =>
                b.CheckInDate < endDate && b.CheckOutDate > startDate);

            return (double)activeBookings / totalRooms * 100;
        }
    }
}
