using InventoryWithInterface;

class Program
{
    public static void Main(string[] args)
    {
        Backpack backpack = new Backpack("Backpack");
        Backpack bigPocket = new Backpack("Big pocket");
        Backpack miniPocket = new Backpack("Mini pocket");
        Backpack smallPocket = new Backpack("Small pocket");
        Backpack littlePocket = new Backpack("Little pocket");
        Item phone = new Item("Phone");
        Item knife = new Item("Knife");
        Item sunglasses = new Item("Sunglasses");
        Item tent = new Item("Tent");
        Item stove = new Item("Stove");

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
        foreach (IInventory item in backpack)
        {
            item.PrintName();
        }

        Console.WriteLine("Items in the big pocket of backpack:");
        foreach (IInventory item in bigPocket)
        {
            item.PrintName();
        }
    }
}
