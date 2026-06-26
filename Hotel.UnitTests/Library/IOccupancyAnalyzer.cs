using System;
using System.Collections.Generic;

namespace Hotel.Library
{
    /// <summary>Контракт анализа загруженности отеля.</summary>
    public interface IOccupancyAnalyzer
    {
        /// <summary>Метод 4. Процент загруженности за период <c>[startDate; endDate)</c>.</summary>
        double OccupancyPercent(List<Booking> bookings, int totalRooms, DateTime startDate, DateTime endDate);
    }
}
