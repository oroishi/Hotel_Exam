namespace Hotel_Exam.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string GuestName { get; set; }

        public Booking(int bookingId, int roomId, DateTime checkInDate, DateTime checkOutDate, string guestName)
        {
            BookingId = bookingId;
            RoomId = roomId;
            CheckInDate = checkInDate;
            CheckOutDate = checkOutDate;
            GuestName = guestName;
        }

        public Booking() { }
    }
}
