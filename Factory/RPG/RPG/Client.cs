namespace RPG
{
    internal class Client
    {
        private IEnemyFactory _enemyFactory;

        public void Main()
        {
            SpawnEnemy("Wizard");
            SpawnEnemy("Warrior");
            SpawnEnemy("Warrior");
            SpawnEnemy("Wizard");
        }

        public void SpawnEnemy(string enemy)
        {
            if (enemy == "Wizard")
            {
                _enemyFactory = new Wizard();
            }
            else if (enemy == "Warrior")
            {
                _enemyFactory = new Warrior();
            } else
            {
                return;
            }

            IWeapon weapon = _enemyFactory.GetWeapon();
            IArmor armor = _enemyFactory.GetArmor();
            Console.WriteLine($"New enemy {enemy} who have {weapon.Item()} and {armor.Item()} has been spawned");
        }
    }
}
