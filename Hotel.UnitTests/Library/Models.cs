using System;

namespace Hotel.Library
{
    /// <summary>Номер отеля.</summary>
    public class Room
    {
        public int RoomId { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public Room() { }
        public Room(int roomId, string number, string category, decimal price)
        {
            RoomId = roomId; Number = number; Category = category; Price = price;
        }
    }

    /// <summary>Бронирование номера на период <c>[CheckInDate; CheckOutDate)</c>.</summary>
    public class Booking
    {
        public int BookingId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string GuestName { get; set; } = string.Empty;

        public Booking() { }
        public Booking(int bookingId, int roomId, DateTime checkInDate, DateTime checkOutDate, string guestName)
        {
            BookingId = bookingId; RoomId = roomId;
            CheckInDate = checkInDate; CheckOutDate = checkOutDate;
            GuestName = guestName;
        }
    }
}
