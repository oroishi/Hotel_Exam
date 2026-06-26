namespace Hotel_Exam.BusinessLogic
{
    public class PriceCalculator
    {
        public decimal CalculateStayCost(DateTime checkIn, DateTime checkOut, decimal roomPrice)
        {
            if (checkOut <= checkIn)
            {
                throw new ArgumentException("Дата выезда должна быть позже даты заезда");
            }

            int days = (checkOut - checkIn).Days;
            return days * roomPrice;
        }

        public decimal EarlyCheckInFee() => 500m;

        public decimal LateCheckOutFee() => 700m;
    }
}
