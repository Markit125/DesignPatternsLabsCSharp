using TurnBasedRPG;

class Client
{
    public static void Main(string[] args)
    {
        SpecialEnemy specialEnemy = new SpecialEnemy();
        IEnemy specialEnemyAdopt = new EnemyAdapter(specialEnemy);

        Console.WriteLine(specialEnemyAdopt.Attack());
    }
}
