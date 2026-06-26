using System.Collections.Generic;

namespace Hotel.Library
{
    /// <summary>Контракт подбора категории номера.</summary>
    public interface IRecommendationService
    {
        /// <summary>Метод 5. Рекомендуемая категория номера в пределах бюджета.</summary>
        string RecommendRoomCategory(decimal budget, List<Room> availableRooms);
    }
}
