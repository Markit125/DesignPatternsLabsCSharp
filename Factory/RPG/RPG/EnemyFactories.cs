namespace RPG
{
    internal class Wizard : IEnemyFactory
    {
        public IArmor GetArmor()
        {
            return new Cloak();
        }

        public IWeapon GetWeapon()
        {
            return new Wand();
        }
    }

    internal class Warrior : IEnemyFactory
    {
        public IArmor GetArmor()
        {
            return new BodyArmor();
        }

        public IWeapon GetWeapon()
        {
            return new Sword();
        }
    }
}
