using System;

namespace Lab_Modul06
{
    public class DeliveryContext
    {
        private IShippingStrategy shippingStrategy;

        public void SetShippingStrategy(IShippingStrategy strategy)
        {
            shippingStrategy = strategy;
            Console.WriteLine($"Выбрана стратегия: {strategy.GetStrategyName()}");
        }

        public decimal CalculateCost(decimal weight, decimal distance)
        {
            if (shippingStrategy == null)
            {
                throw new InvalidOperationException("Стратегия доставки не установлена");
            }

            if (weight <= 0)
            {
                throw new ArgumentException("Вес должен быть положительным числом");
            }

            if (distance <= 0)
            {
                throw new ArgumentException("Расстояние должно быть положительным числом");
            }

            return shippingStrategy.CalculateShippingCost(weight, distance);
        }
    }
}