namespace RPG
{
    internal interface IEnemyFactory
    {
        IWeapon GetWeapon();
        IArmor GetArmor();
    }
}
