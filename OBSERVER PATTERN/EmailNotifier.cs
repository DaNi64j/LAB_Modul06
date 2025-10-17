using System;

namespace Lab_Modul06
{
    public class EmailNotifier : IObserver
    {
        private string email;

        public EmailNotifier(string email)
        {
            this.email = email;
        }

        public void Update(float temperature)
        {
            Console.WriteLine($"Email отправлен на {email}: Температура изменилась на {temperature}°C");
        }
    }
}