using P05_DIP.DIP_Problem;
using P05_DIP.DIP_Solution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmailNotification = P05_DIP.DIP_Solution.EmailNotification;
using OrderService = P05_DIP.DIP_Solution.OrderService;

namespace P05_DIP
{
    public class Program
    {
        static void Main(string[] args)
        {
            // DIP Problem
            //DIP_Problem_Main.DIP_Problem_MainMethod();

            // DIP Solution
            DIP_Solution_MainMethod();
        }

        public static void DIP_Solution_MainMethod()
        {
            // Use Email notification
            INotification email = new EmailNotification();
            OrderService orderEmail = new OrderService(email);
            orderEmail.PlaceOrder("Laptop");

            Console.WriteLine();

            // Use SMS notification — No changes in OrderService
            INotification sms = new SmsNotification();
            OrderService orderSms = new OrderService(sms);
            orderSms.PlaceOrder("Mobile");
        }
    }
}
