using System;

namespace Lab_Modul06
{
    public class StandardShippingStrategy : IShippingStrategy
    {
        public decimal CalculateShippingCost(decimal weight, decimal distance)
        {
            return weight * 0.5m + distance * 0.1m;
        }

        public string GetStrategyName()
        {
            return "Стандартная доставка";
        }
    }
}