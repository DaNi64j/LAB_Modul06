using System;
using System.Collections.Generic;

namespace Lab_Modul06
{
    public class WeatherStation : ISubject
    {
        private List<IObserver> observers;
        private float temperature;

        public WeatherStation()
        {
            observers = new List<IObserver>();
        }

        public void RegisterObserver(IObserver observer)
        {
            if (!observers.Contains(observer))
            {
                observers.Add(observer);
                Console.WriteLine("Наблюдатель зарегистрирован");
            }
        }

        public void RemoveObserver(IObserver observer)
        {
            if (observers.Contains(observer))
            {
                observers.Remove(observer);
                Console.WriteLine("Наблюдатель удален");
            }
            else
            {
                Console.WriteLine("Наблюдатель не найден");
            }
        }

        public void NotifyObservers()
        {
            foreach (var observer in observers)
            {
                observer.Update(temperature);
            }
        }

        public void SetTemperature(float newTemperature)
        {
            Console.WriteLine($"\nИзменение температуры: {newTemperature}°C");
            temperature = newTemperature;
            NotifyObservers();
        }

        public float GetTemperature()
        {
            return temperature;
        }
    }
}