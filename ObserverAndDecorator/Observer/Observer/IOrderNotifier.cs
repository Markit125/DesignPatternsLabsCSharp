namespace Observer
{
    internal interface IOrderNotifier
    {
        void Attach(IOrderObserver observer);
        void Detach(IOrderObserver observer);
        void Notify(Order order);
    }
}
