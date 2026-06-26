using System;

namespace Hotel.Library
{
    /// <summary>Некорректный диапазон дат (выезд не позже заезда либо end ≤ start).</summary>
    public class InvalidDateRangeException : Exception
    {
        public InvalidDateRangeException()
            : base("Некорректный диапазон дат.") { }

        public InvalidDateRangeException(string message)
            : base(message) { }
    }
}
