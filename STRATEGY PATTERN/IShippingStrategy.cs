using System;

namespace Lab_Modul06
{
    public interface IShippingStrategy
    {
        decimal CalculateShippingCost(decimal weight, decimal distance);
        string GetStrategyName();
    }
}