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
            // TODO: Реализовать расчет с учетом надбавки за выходные
            throw new NotImplementedException();
        }
    }
}
