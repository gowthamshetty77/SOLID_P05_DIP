namespace P05_DIP.DIP_Problem
{
    public class DIP_Problem_Main
    {
        public static void DIP_Problem_MainMethod()
        {
            OrderService orderService = new OrderService();
            orderService.PlaceOrder("Laptop");
        }
    }
}
