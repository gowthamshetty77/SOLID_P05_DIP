using System;

namespace P05_DIP.DIP_Solution
{
    // High-level module → Order service
    public class OrderService
    {
        private readonly INotification notification;

        // Injecting abstraction instead of creating concrete objects
        public OrderService(INotification notification)
        {
            this.notification = notification;
        }

        public void PlaceOrder(string product)
        {
            Console.WriteLine($"Order placed for: {product}");
            notification.Send($"Your order for {product} has been placed!");
        }
    }
}
