using System;

namespace Lab_Modul06
{
    public class ExpressShippingStrategy : IShippingStrategy
    {
        public decimal CalculateShippingCost(decimal weight, decimal distance)
        {
            return (weight * 0.75m + distance * 0.2m) + 10;
        }

        public string GetStrategyName()
        {
            return "Экспресс-доставка";
        }
    }
}