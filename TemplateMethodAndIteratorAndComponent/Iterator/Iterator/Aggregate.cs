namespace Iterator
{
    internal interface IAggregate
    {
        int Count { get; }

        IIterator GetIterator();
    }

    internal class MyAggregate : IAggregate
    {
        private List<string> _values;
        public int Count { get { return _values.Count; } }

        public MyAggregate(List<string> values)
        {
            _values = values;
        }

        public IIterator GetIterator()
        {
            return new MyIterator(_values);
        }
    }
}
