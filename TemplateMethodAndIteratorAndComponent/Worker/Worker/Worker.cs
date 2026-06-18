using System.Collections;

namespace WorkersInfo
{
    internal class Worker
    {
        public string name;
        public string surname;
        public string position;
        public int salary;

        public Worker(string name, string surname, string position, int salary)
        {
            this.name = name;
            this.surname = surname;
            this.position = position;
            this.salary = salary;
        }
    }

    internal class Workers : IEnumerable, IEnumerator
    {
        private List<Worker> _workers;
        private int _position;

        public Workers()
        {
            _workers = new List<Worker>();
            _position = -1;
        }

        public void AddWorker(Worker worker)
        {
            _workers.Add(worker);
        }

        public float CalculateAverageSalary()
        {
            float sum = 0;
            foreach (Worker worker in _workers) {
                sum += worker.salary;
            }

            return sum / _workers.Count;
        }

        object IEnumerator.Current
        {
            get
            {
                if (_position >= _workers.Count)
                {
                    throw new InvalidOperationException();
                }
                return _workers[_position];
            }
        }

        public IEnumerator GetEnumerator()
        {
            return this;
        }

        public bool MoveNext()
        {
            _position++;
            return _position < _workers.Count;
        }

        public void Reset()
        {
            _position = -1;
        }
    }
}
