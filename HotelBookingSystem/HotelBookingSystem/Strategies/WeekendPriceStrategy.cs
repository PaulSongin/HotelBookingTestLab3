using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelsManager
{
    public class WeekendPriceStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            if (days <= 0)
                throw new ArgumentException("Количество дней должно быть больше нуля.", nameof(days));

            decimal total = 0m;
            for (int i = 0; i < days; i++)
            {
                var currentDay = checkInDate.AddDays(i).DayOfWeek;
                bool isWeekend = currentDay == DayOfWeek.Saturday || currentDay == DayOfWeek.Sunday;
                total += isWeekend ? basePrice * 1.20m : basePrice;
            }
            return total;
        }
    }
}
