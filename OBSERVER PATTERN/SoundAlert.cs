using System;

namespace Lab_Modul06
{
    public class SoundAlert : IObserver
    {
        private float thresholdTemp;

        public SoundAlert(float threshold)
        {
            thresholdTemp = threshold;
        }

        public void Update(float temperature)
        {
            if (temperature > thresholdTemp)
            {
                Console.WriteLine($"Звуковое оповещение: Температура превысила порог ({thresholdTemp}°C)!");
            }
        }
    }
}