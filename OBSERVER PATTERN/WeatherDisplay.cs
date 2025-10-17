using System;

namespace Lab_Modul06
{
    public class WeatherDisplay : IObserver
    {
        private string name;

        public WeatherDisplay(string name)
        {
            this.name = name;
        }

        public void Update(float temperature)
        {
            Console.WriteLine($"{name} показывает новую температуру: {temperature}°C");
        }
    }
}