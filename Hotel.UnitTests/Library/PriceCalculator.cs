using System;

namespace Hotel.Library
{
    /// <summary>Калькулятор стоимости проживания и доплат.</summary>
    public class PriceCalculator : IPriceCalculator
    {
        /// <summary>Метод 1. Стоимость проживания: число суток × цена за ночь.</summary>
        /// <exception cref="ArgumentException">Если цена номера отрицательна.</exception>
        /// <exception cref="InvalidDateRangeException">Если <paramref name="checkOut"/> ≤ <paramref name="checkIn"/>.</exception>
        public decimal CalculateStayCost(DateTime checkIn, DateTime checkOut, decimal roomPrice)
        {
            if (roomPrice < 0)
                throw new ArgumentException("Цена номера не может быть отрицательной.", nameof(roomPrice));
            if (checkOut <= checkIn)
                throw new InvalidDateRangeException("Дата выезда должна быть позже даты заезда.");

            int nights = (checkOut - checkIn).Days;
            return nights * roomPrice;
        }

        /// <summary>Метод 2. Доплата за ранний заезд — 500.</summary>
        public decimal EarlyCheckInFee() => 500m;

        /// <summary>Метод 3. Доплата за поздний выезд — 700.</summary>
        public decimal LateCheckOutFee() => 700m;
    }
}
