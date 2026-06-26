using System;
using System.Collections.Generic;
using System.Linq;

namespace Hotel.Library
{
    /// <summary>Подбор категории номера под бюджет гостя.</summary>
    public class RecommendationService : IRecommendationService
    {
        /// <summary>Метод 5. Категория самого дорогого номера, укладывающегося в бюджет.</summary>
        /// <exception cref="ArgumentException">Если бюджет не положителен или список номеров пуст.</exception>
        public string RecommendRoomCategory(decimal budget, List<Room> availableRooms)
        {
            if (budget <= 0)
                throw new ArgumentException("Бюджет должен быть больше нуля.", nameof(budget));
            if (availableRooms == null || availableRooms.Count == 0)
                throw new ArgumentException("Нет доступных номеров.", nameof(availableRooms));

            var suitable = availableRooms
                .Where(r => r.Price <= budget)
                .OrderByDescending(r => r.Price)
                .ToList();

            return suitable.Count == 0
                ? "Нет подходящей категории для данного бюджета"
                : suitable[0].Category;
        }
    }
}
