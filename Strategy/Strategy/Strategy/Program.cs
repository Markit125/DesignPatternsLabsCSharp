using Strategy;

class Program
{
    static void Main(string[] args)
    {
        Character knight = new Knight();
        Character queen = new Queen();
        Character troll = new Troll();
        Character king = new King();

        knight.Fight();
        queen.Fight();
        troll.Fight();
        king.Fight();

        knight.SetWeapon(new AxeBehavior());
        knight.Fight();
    }
}
