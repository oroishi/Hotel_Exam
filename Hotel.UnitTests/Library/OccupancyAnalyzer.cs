using System;
using System.Collections.Generic;
using System.Linq;

namespace Hotel.Library
{
    /// <summary>Анализ загруженности (заполняемости) отеля.</summary>
    public class OccupancyAnalyzer : IOccupancyAnalyzer
    {
        /// <summary>Метод 4. Процент загруженности отеля за период <c>[startDate; endDate)</c>.</summary>
        /// <exception cref="ArgumentException">Если число номеров не положительно.</exception>
        /// <exception cref="InvalidDateRangeException">Если <paramref name="endDate"/> ≤ <paramref name="startDate"/>.</exception>
        public double OccupancyPercent(List<Booking> bookings, int totalRooms, DateTime startDate, DateTime endDate)
        {
            if (totalRooms <= 0)
                throw new ArgumentException("Число номеров должно быть больше нуля.", nameof(totalRooms));
            if (endDate <= startDate)
                throw new InvalidDateRangeException("Дата окончания должна быть позже даты начала.");

            int active = bookings.Count(b =>
                b.CheckInDate < endDate && b.CheckOutDate > startDate);

            return (double)active / totalRooms * 100;
        }
    }
}
