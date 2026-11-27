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
            // TODO: Реализовать расчет с учетом сезонного коэффициента
            throw new NotImplementedException();
        }
    }
}
