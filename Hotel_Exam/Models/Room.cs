namespace Hotel_Exam.Models
{
    public class Room
    {
        public int RoomId { get; set; }
        public string Number { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }

        public Room(int roomId, string number, string category, decimal price)
        {
            RoomId = roomId;
            Number = number;
            Category = category;
            Price = price;
        }

        public Room() { }
    }
}
