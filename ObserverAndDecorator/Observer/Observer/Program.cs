using Observer;

class Program
{
    static void Main(string[] args)
    {
        OrderService orderService = new OrderService();
        Order order = new Order();

        SmsObserver smsObserver = new SmsObserver();
        EmailObserver emailObserver = new EmailObserver();

        orderService.Attach(smsObserver);
        orderService.Attach(emailObserver);

        Random rand = new Random();

        var refreshOrder = () =>
        {
            order.orderNumber = rand.Next().ToString();
            order.date = DateTime.Now;
            order.totalAmount = (Decimal)Math.Round(rand.NextDouble() * 50_000, 2);
        };

        refreshOrder();
        orderService.UpdateOrder(order);

        orderService.Detach(smsObserver);

        refreshOrder();
        orderService.UpdateOrder(order);
    }
}
