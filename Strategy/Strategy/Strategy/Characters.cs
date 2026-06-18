namespace Strategy
{
    internal class Knight : Character
    {
        public Knight()
        {
            SetWeapon(new SwordBehavior());
        }
    }

    internal class Queen : Character
    {
        public Queen()
        {
            SetWeapon(new BowAndArrowBehavior());
        }
    }

    internal class Troll : Character
    {
        public Troll()
        {
            SetWeapon(new AxeBehavior());
        }
    }

    internal class King : Character
    {
        public King()
        {
            SetWeapon(new KnifeBehavior());
        }
    }
}
