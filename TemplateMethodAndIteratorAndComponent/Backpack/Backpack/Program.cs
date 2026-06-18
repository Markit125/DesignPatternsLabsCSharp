using InventoryComponent;

class Program
{
    public static void Main(string[] args)
    {
        Inventory backpack = new Backpack("Backpack");
        Inventory bigPocket = new Backpack("Big pocket");
        Inventory miniPocket = new Backpack("Mini pocket");
        Inventory smallPocket = new Backpack("Small pocket");
        Inventory littlePocket = new Backpack("Little pocket");
        Inventory phone = new Item("Phone");
        Inventory knife = new Item("Knife");
        Inventory sunglasses = new Item("Sunglasses");
        Inventory tent = new Item("Tent");
        Inventory stove = new Item("Stove");

        backpack.AddSubordinate(miniPocket);
        backpack.AddSubordinate(bigPocket);
        bigPocket.AddSubordinate(smallPocket);
        bigPocket.AddSubordinate(littlePocket);

        backpack.AddSubordinate(tent);
        backpack.AddSubordinate(sunglasses);
        bigPocket.AddSubordinate(stove);
        littlePocket.AddSubordinate(phone);
        smallPocket.AddSubordinate(knife);

        Console.WriteLine("Items in backpack:");
        foreach (Inventory item in backpack)
        {
            item.PrintName();
        }

        Console.WriteLine();

        Inventory someItem = backpack.GetSubordinate(2);
        Console.WriteLine("Remove item:");
        someItem.PrintName();
        backpack.RemoveSubordinate(tent);

        Console.WriteLine();

        backpack.PrintContent();
    }
}
