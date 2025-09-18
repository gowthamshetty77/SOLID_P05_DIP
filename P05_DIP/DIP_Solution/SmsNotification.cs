using System;

namespace P05_DIP.DIP_Solution
{
    // Low-level module 2 → SMS
    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS sent: {message}");
        }
    }
}
