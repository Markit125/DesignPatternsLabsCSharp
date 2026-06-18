using System.Collections;

namespace InventoryComponent
{
    internal abstract class Inventory : IEnumerable<Inventory>
    {
        public string Name { get; }

        public void PrintName()
        {
            Console.WriteLine(Name);
        }

        public abstract void PrintContent(int tabsCount);
        public void PrintContent()
        {
            PrintContent(0);
        }

        public Inventory(string name)
        {
            Name = name;
        }

        public virtual void AddSubordinate(Inventory subordinate)
        {
            throw new InvalidOperationException("this operation does not accepted");
        }

        public virtual void RemoveSubordinate(Inventory subordinate)
        {
            throw new InvalidOperationException("this operation does not accepted");
        }

        public virtual Inventory GetSubordinate(int index)
        {
            throw new InvalidOperationException("this operation does not accepted");
        }

        public virtual IEnumerator<Inventory> GetEnumerator()
        {
            throw new InvalidOperationException("this operation does not accepted");
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    internal class Backpack : Inventory
    {
        private List<Inventory> _inventory;

        public Backpack(string name) : base(name)
        {
            _inventory = new List<Inventory>();
        }

        public override void AddSubordinate(Inventory subordinate)
        {
            _inventory.Add(subordinate);
        }

        public override void RemoveSubordinate(Inventory subordinate)
        {
            _inventory.Remove(subordinate);
        }

        public override Inventory GetSubordinate(int index)
        {
            return _inventory[index];
        }

        public override void PrintContent(int tabsCount)
        {
            string tabs = new string('\t', tabsCount);
            if (_inventory.Count == 0)
            {
                Console.WriteLine(tabs + "Empty " + Name);
                return;
            }

            Console.WriteLine(tabs + Name + " with content {");

            foreach (Inventory item in _inventory)
            {
                item.PrintContent(tabsCount + 1);
            }
            Console.WriteLine(tabs + "}");
        }

        public override IEnumerator<Inventory> GetEnumerator()
        {
            foreach (Inventory item in _inventory)
            {
                yield return item;
            }
        }
    }

    internal class Item : Inventory
    {
        public Item(string name) : base(name)
        {
        }

        public override void PrintContent(int tabCount)
        {
            Console.WriteLine(new string('\t', tabCount) + Name);
        }

        public override IEnumerator<Inventory> GetEnumerator()
        {
            yield return this;
        }
    }
}
