namespace Iterator
{
    internal interface IIterator
    {
        bool IsDone();
        string FirstItem();
        string CurrentItem();
        string NextItem();
    }

    internal class MyIterator : IIterator
    {
        private List<string> _aggregate;
        private int _currentIndex;

        public MyIterator(List<string> aggregate)
        {
            _currentIndex = -1;
            _aggregate = aggregate;
        }

        public bool IsDone()
        {
            return _currentIndex + 1 >= _aggregate.Count;
        }

        public string FirstItem()
        {
            if (_aggregate.Count == 0)
            {
                throw new InvalidOperationException("Collection is empty");
            }
            
            return _aggregate[0];
        }

        public string CurrentItem()
        {
            if (_currentIndex < 0 || _aggregate.Count <= _currentIndex)
            {
                throw new InvalidOperationException("Current index is out of bounds.");
            }
            return _aggregate[_currentIndex];
        }

        public string NextItem()
        {
            _currentIndex++;
            return CurrentItem();
        }
    }
}
