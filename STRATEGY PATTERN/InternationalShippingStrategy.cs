using System;

namespace Lab_Modul06
{
    public class InternationalShippingStrategy : IShippingStrategy
    {
        public decimal CalculateShippingCost(decimal weight, decimal distance)
        {
            return weight * 1.0m + distance * 0.5m + 15;
        }

        public string GetStrategyName()
        {
            return "Международная доставка";
        }
    }
}