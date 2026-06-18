namespace Observer
{
    internal class EmailObserver : IOrderObserver
    {
        public void Update(Order order)
        {
            Console.WriteLine($"Email sent for Order {order.orderNumber} on {order.date} with total amount {order.totalAmount}");
        }
    }

    internal class SmsObserver : IOrderObserver
    {
        public void Update(Order order)
        {
            Console.WriteLine($"SMS sent for Order {order.orderNumber} on {order.date} with total amount {order.totalAmount}");
        }
    }
}
