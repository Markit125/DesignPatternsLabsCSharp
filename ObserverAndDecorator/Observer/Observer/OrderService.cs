namespace Observer
{
    internal class OrderService : IOrderService, IOrderNotifier
    {
        private readonly List<IOrderObserver> _observers = new List<IOrderObserver>();

        public void Attach(IOrderObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IOrderObserver observer)
        {
            if (_observers.IndexOf(observer) >= 0)
            {
                _observers.Remove(observer);
            }
        }

        public void Notify(Order order)
        {
            foreach (var observer in _observers)
            {
                observer.Update(order);
            }
        }

        public void UpdateOrder(Order order)
        {
            Notify(order);
        }
    }
}
