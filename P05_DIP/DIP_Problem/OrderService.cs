using System;

namespace P05_DIP.DIP_Problem
{
    // High-level module → Order service
    public class OrderService
    {
        private readonly EmailNotification emailNotification;

        public OrderService()
        {
            emailNotification = new EmailNotification(); //  Direct dependency : Tightly coupled
        }

        public void PlaceOrder(string product)
        {
            Console.WriteLine($"Order placed for: {product}");
            emailNotification.SendEmail($"Your order for {product} has been placed!");
        }
    }
}
