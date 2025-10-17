using System;

namespace Lab_Modul06
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nВЫБЕРИТЕ ПАТТЕРН ДЛЯ ТЕСТИРОВАНИЯ:");
                Console.WriteLine("1. Strategy (Доставка)");
                Console.WriteLine("2. Observer (Погодная станция)");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        TestStrategy();
                        break;
                    case "2":
                        TestObserver();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }

        static void TestStrategy()
        {
            Console.WriteLine("\n=== ТЕСТ STRATEGY (ДОСТАВКА) ===");

            DeliveryContext deliveryContext = new DeliveryContext();

            Console.WriteLine("\nВыберите тип доставки:");
            Console.WriteLine("1. Стандартная");
            Console.WriteLine("2. Экспресс");
            Console.WriteLine("3. Международная");
            Console.Write("\nВаш выбор: ");

            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        deliveryContext.SetShippingStrategy(new StandardShippingStrategy());
                        break;
                    case "2":
                        deliveryContext.SetShippingStrategy(new ExpressShippingStrategy());
                        break;
                    case "3":
                        deliveryContext.SetShippingStrategy(new InternationalShippingStrategy());
                        break;
                    default:
                        Console.WriteLine("Неверный выбор");
                        return;
                }

                Console.Write("Введите вес посылки (кг): ");
                decimal weight = Convert.ToDecimal(Console.ReadLine());

                Console.Write("Введите расстояние доставки (км): ");
                decimal distance = Convert.ToDecimal(Console.ReadLine());

                decimal cost = deliveryContext.CalculateCost(weight, distance);
                Console.WriteLine($"\nСтоимость доставки: {cost:F2} тг");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: введите корректное число");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }

        static void TestObserver()
        {
            Console.WriteLine("\n=== ТЕСТ OBSERVER (ПОГОДНАЯ СТАНЦИЯ) ===");

            WeatherStation weatherStation = new WeatherStation();

            // Создание наблюдателей
            WeatherDisplay mobileApp = new WeatherDisplay("Мобильное приложение");
            WeatherDisplay digitalBillboard = new WeatherDisplay("Электронное табло");
            EmailNotifier emailNotifier = new EmailNotifier("KakoitoEmail@email.com");
            SoundAlert soundAlert = new SoundAlert(30.0f);

            // Регистрация наблюдателей
            Console.WriteLine("\nРегистрация наблюдателей:");
            weatherStation.RegisterObserver(mobileApp);
            weatherStation.RegisterObserver(digitalBillboard);
            weatherStation.RegisterObserver(emailNotifier);
            weatherStation.RegisterObserver(soundAlert);

            // Изменение температуры
            weatherStation.SetTemperature(25.0f);
            weatherStation.SetTemperature(30.0f);
            weatherStation.SetTemperature(35.0f);

            // Удаление наблюдателя
            Console.WriteLine("\nУдаление электронного табло:");
            weatherStation.RemoveObserver(digitalBillboard);

            weatherStation.SetTemperature(28.0f);

            // Попытка удалить несуществующего наблюдателя
            Console.WriteLine("\nПопытка удалить несуществующего наблюдателя:");
            WeatherDisplay fakeDisplay = new WeatherDisplay("Несуществующий");
            weatherStation.RemoveObserver(fakeDisplay);

            Console.WriteLine("\nНажмите Enter...");
            Console.ReadLine();
        }
    }
}