using TurnBasedRPG;

class Program
{
    public static void Main(string[] args)
    {
        Dragon dragon = new Dragon();
        Goblin goblin = new Goblin();

        Buff dragonBuffCommand = new Buff(dragon);
        Heal goblinHealCommand = new Heal(goblin);

        Field field = new Field();

        field.SetCommand(dragonBuffCommand);
        field.EnterField();
        field.ExitField();

        field.SetCommand(goblinHealCommand);
        field.EnterField();
        field.ExitField();
    }
}
