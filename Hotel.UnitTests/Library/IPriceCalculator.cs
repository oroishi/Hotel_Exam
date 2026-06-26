using System;

namespace Hotel.Library
{
    /// <summary>Контракт калькулятора стоимости проживания.</summary>
    public interface IPriceCalculator
    {
        /// <summary>Метод 1. Стоимость проживания: число суток × цена за ночь.</summary>
        decimal CalculateStayCost(DateTime checkIn, DateTime checkOut, decimal roomPrice);

        /// <summary>Метод 2. Доплата за ранний заезд.</summary>
        decimal EarlyCheckInFee();

        /// <summary>Метод 3. Доплата за поздний выезд.</summary>
        decimal LateCheckOutFee();
    }
}
