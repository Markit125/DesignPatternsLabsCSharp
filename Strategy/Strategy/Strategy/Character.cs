namespace Strategy
{
    internal class Character
    {
        protected IWeaponBehavior _weapon;

        public void Fight()
        {
            _weapon.UseWeapon();
        }

        public void SetWeapon(IWeaponBehavior weapon)
        {
            _weapon = weapon;
        }
    }
}
