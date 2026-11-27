using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelsManager
{
    public class RegularPriceStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            if (days <= 0)
                throw new ArgumentException("Количество дней должно быть больше нуля.", nameof(days));

            decimal total = basePrice * days;
            // Скидка 10% при длительном проживании (от 7 ночей)
            if (days >= 7)
            {
                total *= 0.90m;
            }
            return total;
        }
    }
}
