using Microsoft.Data.Sqlite;
using Hotel_Exam.Models;

namespace Hotel_Exam.Data
{
    public class DatabaseManager
    {
        private readonly string _connectionString;

        public DatabaseManager(string dbPath = "hotel.db")
        {
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();

                string createRoomsTable = @"
                    CREATE TABLE IF NOT EXISTS Rooms (
                        RoomId INTEGER PRIMARY KEY AUTOINCREMENT,
                        Number TEXT NOT NULL UNIQUE,
                        Category TEXT NOT NULL,
                        Price REAL NOT NULL
                    )";

                string createBookingsTable = @"
                    CREATE TABLE IF NOT EXISTS Bookings (
                        BookingId INTEGER PRIMARY KEY AUTOINCREMENT,
                        RoomId INTEGER NOT NULL,
                        CheckInDate TEXT NOT NULL,
                        CheckOutDate TEXT NOT NULL,
                        GuestName TEXT NOT NULL,
                        FOREIGN KEY (RoomId) REFERENCES Rooms(RoomId)
                    )";

                using (var cmd = new SqliteCommand(createRoomsTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqliteCommand(createBookingsTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                InsertSampleData(conn);
            }
        }

        private void InsertSampleData(SqliteConnection conn)
        {
            string checkRooms = "SELECT COUNT(*) FROM Rooms";
            using (var cmd = new SqliteCommand(checkRooms, conn))
            {
                long count = (long)cmd.ExecuteScalar();
                if (count == 0)
                {
                    string insertRooms = @"
                        INSERT INTO Rooms (Number, Category, Price) VALUES
                        ('101', 'Стандарт', 1000),
                        ('102', 'Стандарт', 1000),
                        ('103', 'Стандарт', 1200),
                        ('201', 'Делюкс', 2000),
                        ('202', 'Делюкс', 2200),
                        ('301', 'Люкс', 5000),
                        ('302', 'Люкс', 5500),
                        ('401', 'Президентский', 10000)";

                    using (var cmdInsert = new SqliteCommand(insertRooms, conn))
                    {
                        cmdInsert.ExecuteNonQuery();
                    }
                }
            }
        }

        public List<Room> GetAllRooms()
        {
            var rooms = new List<Room>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT RoomId, Number, Category, Price FROM Rooms";
                using (var cmd = new SqliteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rooms.Add(new Room
                        {
                            RoomId = reader.GetInt32(0),
                            Number = reader.GetString(1),
                            Category = reader.GetString(2),
                            Price = (decimal)reader.GetDouble(3)
                        });
                    }
                }
            }
            return rooms;
        }

        public List<Booking> GetAllBookings()
        {
            var bookings = new List<Booking>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT BookingId, RoomId, CheckInDate, CheckOutDate, GuestName FROM Bookings";
                using (var cmd = new SqliteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bookings.Add(new Booking
                        {
                            BookingId = reader.GetInt32(0),
                            RoomId = reader.GetInt32(1),
                            CheckInDate = DateTime.Parse(reader.GetString(2)),
                            CheckOutDate = DateTime.Parse(reader.GetString(3)),
                            GuestName = reader.GetString(4)
                        });
                    }
                }
            }
            return bookings;
        }

        public void AddRoom(Room room)
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Rooms (Number, Category, Price) VALUES (@Number, @Category, @Price)";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Number", room.Number);
                    cmd.Parameters.AddWithValue("@Category", room.Category);
                    cmd.Parameters.AddWithValue("@Price", room.Price);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateRoom(Room room)
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "UPDATE Rooms SET Number=@Number, Category=@Category, Price=@Price WHERE RoomId=@RoomId";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomId", room.RoomId);
                    cmd.Parameters.AddWithValue("@Number", room.Number);
                    cmd.Parameters.AddWithValue("@Category", room.Category);
                    cmd.Parameters.AddWithValue("@Price", room.Price);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteRoom(int roomId)
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Rooms WHERE RoomId=@RoomId";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomId", roomId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void AddBooking(Booking booking)
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Bookings (RoomId, CheckInDate, CheckOutDate, GuestName) 
                               VALUES (@RoomId, @CheckInDate, @CheckOutDate, @GuestName)";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomId", booking.RoomId);
                    cmd.Parameters.AddWithValue("@CheckInDate", booking.CheckInDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@CheckOutDate", booking.CheckOutDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@GuestName", booking.GuestName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateBooking(Booking booking)
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = @"UPDATE Bookings SET RoomId=@RoomId, CheckInDate=@CheckInDate, 
                               CheckOutDate=@CheckOutDate, GuestName=@GuestName WHERE BookingId=@BookingId";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookingId", booking.BookingId);
                    cmd.Parameters.AddWithValue("@RoomId", booking.RoomId);
                    cmd.Parameters.AddWithValue("@CheckInDate", booking.CheckInDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@CheckOutDate", booking.CheckOutDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@GuestName", booking.GuestName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteBooking(int bookingId)
        {
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Bookings WHERE BookingId=@BookingId";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookingId", bookingId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public List<Room> SearchRooms(string searchTerm)
        {
            var rooms = new List<Room>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT RoomId, Number, Category, Price FROM Rooms 
                               WHERE Number LIKE @Search OR Category LIKE @Search";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Search", $"%{searchTerm}%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rooms.Add(new Room
                            {
                                RoomId = reader.GetInt32(0),
                                Number = reader.GetString(1),
                                Category = reader.GetString(2),
                                Price = (decimal)reader.GetDouble(3)
                            });
                        }
                    }
                }
            }
            return rooms;
        }

        public List<Booking> SearchBookings(string guestName)
        {
            var bookings = new List<Booking>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT BookingId, RoomId, CheckInDate, CheckOutDate, GuestName 
                               FROM Bookings WHERE GuestName LIKE @GuestName";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@GuestName", $"%{guestName}%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            bookings.Add(new Booking
                            {
                                BookingId = reader.GetInt32(0),
                                RoomId = reader.GetInt32(1),
                                CheckInDate = DateTime.Parse(reader.GetString(2)),
                                CheckOutDate = DateTime.Parse(reader.GetString(3)),
                                GuestName = reader.GetString(4)
                            });
                        }
                    }
                }
            }
            return bookings;
        }

        public List<Room> FilterRoomsByCategory(string category)
        {
            var rooms = new List<Room>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT RoomId, Number, Category, Price FROM Rooms WHERE Category = @Category";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Category", category);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rooms.Add(new Room
                            {
                                RoomId = reader.GetInt32(0),
                                Number = reader.GetString(1),
                                Category = reader.GetString(2),
                                Price = (decimal)reader.GetDouble(3)
                            });
                        }
                    }
                }
            }
            return rooms;
        }

        public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut)
        {
            var rooms = new List<Room>();
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT RoomId, Number, Category, Price FROM Rooms
                    WHERE RoomId NOT IN (
                        SELECT RoomId FROM Bookings
                        WHERE (CheckInDate < @CheckOut AND CheckOutDate > @CheckIn)
                    )";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CheckIn", checkIn.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@CheckOut", checkOut.ToString("yyyy-MM-dd"));
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rooms.Add(new Room
                            {
                                RoomId = reader.GetInt32(0),
                                Number = reader.GetString(1),
                                Category = reader.GetString(2),
                                Price = (decimal)reader.GetDouble(3)
                            });
                        }
                    }
                }
            }
            return rooms;
        }
    }
}
