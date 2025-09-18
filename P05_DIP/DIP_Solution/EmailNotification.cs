using System;

namespace P05_DIP.DIP_Solution
{
    // Low-level module 1 → Email
    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email sent: {message}");
        }
    }
}
