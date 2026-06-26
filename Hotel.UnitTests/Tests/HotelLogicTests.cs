using System;
using System.Collections.Generic;
using Hotel.Library;

namespace Hotel.UnitTests
{
    [TestFixture]
    public class PriceCalculatorTests
    {
        private PriceCalculator _calc = null!;

        [SetUp]
        public void SetUp() => _calc = new PriceCalculator();

        // ===== Метод 1: CalculateStayCost — Тест 1, Тест 2, Тест 5 =====

        // Тест 1. Проживание 1 сутки.
        [Test]
        public void CalculateStayCost_OneNight_ReturnsRoomPrice()
        {
            var cost = _calc.CalculateStayCost(new DateTime(2026, 6, 1), new DateTime(2026, 6, 2), 3000m);
            Assert.That(cost, Is.EqualTo(3000m));
        }

        // Тест 2. Проживание 5 суток.
        [Test]
        public void CalculateStayCost_FiveNights_ReturnsFiveTimesPrice()
        {
            var cost = _calc.CalculateStayCost(new DateTime(2026, 6, 1), new DateTime(2026, 6, 6), 3000m);
            Assert.That(cost, Is.EqualTo(15000m));
        }

        // Тест 5. Некорректный диапазон дат вызывает исключение.
        [Test]
        public void CalculateStayCost_CheckOutBeforeCheckIn_ThrowsInvalidDateRange()
        {
            Assert.Throws<InvalidDateRangeException>(
                () => _calc.CalculateStayCost(new DateTime(2026, 6, 6), new DateTime(2026, 6, 1), 3000m));
        }

        // Граничное: выезд равен заезду (0 суток).
        [Test]
        public void CalculateStayCost_CheckOutEqualsCheckIn_ThrowsInvalidDateRange()
        {
            var d = new DateTime(2026, 6, 1);
            Assert.Throws<InvalidDateRangeException>(() => _calc.CalculateStayCost(d, d, 3000m));
        }

        // Ошибочные данные: отрицательная цена.
        [Test]
        public void CalculateStayCost_NegativePrice_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => _calc.CalculateStayCost(new DateTime(2026, 6, 1), new DateTime(2026, 6, 2), -100m));
        }

        // ===== Метод 2: EarlyCheckInFee — Тест 3. Ранний заезд =====

        // Тест 3. Доплата за ранний заезд = 500.
        [Test]
        public void EarlyCheckInFee_Returns500()
            => Assert.That(_calc.EarlyCheckInFee(), Is.EqualTo(500m));

        // Тест 3 (составной): база + ранний заезд (1 сутки * 3000 + 500 = 3500).
        [Test]
        public void StayCostPlusEarlyCheckIn_OneNight_Returns3500()
        {
            var total = _calc.CalculateStayCost(new DateTime(2026, 6, 1), new DateTime(2026, 6, 2), 3000m)
                      + _calc.EarlyCheckInFee();
            Assert.That(total, Is.EqualTo(3500m));
        }

        // ===== Метод 3: LateCheckOutFee — Тест 4. Поздний выезд =====

        // Тест 4. Доплата за поздний выезд = 700.
        [Test]
        public void LateCheckOutFee_Returns700()
            => Assert.That(_calc.LateCheckOutFee(), Is.EqualTo(700m));

        // Тест 4 (составной): база + поздний выезд (1 сутки * 3000 + 700 = 3700).
        [Test]
        public void StayCostPlusLateCheckOut_OneNight_Returns3700()
        {
            var total = _calc.CalculateStayCost(new DateTime(2026, 6, 1), new DateTime(2026, 6, 2), 3000m)
                      + _calc.LateCheckOutFee();
            Assert.That(total, Is.EqualTo(3700m));
        }
    }

    [TestFixture]
    public class OccupancyAnalyzerTests
    {
        private OccupancyAnalyzer _analyzer = null!;

        [SetUp]
        public void SetUp() => _analyzer = new OccupancyAnalyzer();

        private static List<Booking> SampleBookings() => new()
        {
            new Booking(1, 1, new DateTime(2026, 6, 1), new DateTime(2026, 6, 5), "Иванов"),
        };

        // ===== Метод 4: OccupancyPercent =====

        // Позитивный: 1 занятый номер из 2 → 50%.
        [Test]
        public void OccupancyPercent_OneOfTwoRooms_Returns50()
        {
            var r = _analyzer.OccupancyPercent(SampleBookings(), 2,
                new DateTime(2026, 6, 1), new DateTime(2026, 6, 5));
            Assert.That(r, Is.EqualTo(50.0).Within(0.001));
        }

        // Граничный: бронирование вне периода → 0%.
        [Test]
        public void OccupancyPercent_BookingOutsidePeriod_ReturnsZero()
        {
            var r = _analyzer.OccupancyPercent(SampleBookings(), 2,
                new DateTime(2026, 7, 1), new DateTime(2026, 7, 5));
            Assert.That(r, Is.EqualTo(0.0).Within(0.001));
        }

        // Негативный: число номеров = 0.
        [Test]
        public void OccupancyPercent_ZeroTotalRooms_ThrowsArgumentException()
            => Assert.Throws<ArgumentException>(() => _analyzer.OccupancyPercent(
                SampleBookings(), 0, new DateTime(2026, 6, 1), new DateTime(2026, 6, 5)));

        // Негативный: некорректный диапазон дат.
        [Test]
        public void OccupancyPercent_InvalidDateRange_ThrowsInvalidDateRange()
            => Assert.Throws<InvalidDateRangeException>(() => _analyzer.OccupancyPercent(
                SampleBookings(), 2, new DateTime(2026, 6, 5), new DateTime(2026, 6, 1)));
    }

    [TestFixture]
    public class RecommendationServiceTests
    {
        private RecommendationService _service = null!;

        [SetUp]
        public void SetUp() => _service = new RecommendationService();

        private static List<Room> SampleRooms() => new()
        {
            new Room(1, "101", "Стандарт", 2000m),
            new Room(2, "201", "Люкс", 5000m),
        };

        // ===== Метод 5: RecommendRoomCategory =====

        // Позитивный: бюджет покрывает оба → самый дорогой подходящий.
        [Test]
        public void RecommendRoomCategory_BudgetCoversLux_ReturnsLux()
            => Assert.That(_service.RecommendRoomCategory(6000m, SampleRooms()), Is.EqualTo("Люкс"));

        // Граничный: хватает только на стандарт.
        [Test]
        public void RecommendRoomCategory_BudgetCoversOnlyStandard_ReturnsStandard()
            => Assert.That(_service.RecommendRoomCategory(2500m, SampleRooms()), Is.EqualTo("Стандарт"));

        // Негативный: нулевой бюджет.
        [Test]
        public void RecommendRoomCategory_ZeroBudget_ThrowsArgumentException()
            => Assert.Throws<ArgumentException>(() => _service.RecommendRoomCategory(0m, SampleRooms()));

        // Негативный: пустой список.
        [Test]
        public void RecommendRoomCategory_EmptyRoomList_ThrowsArgumentException()
            => Assert.Throws<ArgumentException>(() => _service.RecommendRoomCategory(5000m, new List<Room>()));
    }
}
