using System.Collections;

namespace InventoryWithInterface
{
    internal interface IInventory
    {
        string Name { get; }
        void PrintName();
    }

    internal class Backpack : IInventory, IEnumerable<IInventory>
    {
        private List<IInventory> _subordinates;

        public string Name { get; }

        public Backpack(string name)
        {
            _subordinates = new List<IInventory>();
            Name = name;
        }

        public void AddSubordinate(IInventory subordinate)
        {
            _subordinates.Add(subordinate);
        }

        public void RemoveSubordinate(IInventory subordinate)
        {
            _subordinates.Remove(subordinate);
        }

        public void PrintName()
        {
            Console.WriteLine(Name);
        }

        public IEnumerator<IInventory> GetEnumerator()
        {
            foreach (IInventory subordinate in _subordinates)
            {
                yield return subordinate;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    internal class Item : IInventory
    {
        public string Name { get; }

        public Item(string name)
        {
            Name = name;
        }

        public void PrintName()
        {
            Console.WriteLine(Name);
        }
    }
}
