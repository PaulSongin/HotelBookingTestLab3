using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelsManager
{
    public class SeasonalPriceStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            if (days <= 0)
                throw new ArgumentException("Количество дней должно быть больше нуля.", nameof(days));

            int month = checkInDate.Month;
            decimal coefficient = month switch
            {
                6 or 7 or 8 or 12 or 1 => 1.30m, // Высокий сезон (+30%)
                3 or 4 or 10 or 11 => 0.85m,     // Низкий сезон (скидка 15%)
                _ => 1.00m                       // Обычный сезон
            };

            return basePrice * days * coefficient;
        }
    }
}
