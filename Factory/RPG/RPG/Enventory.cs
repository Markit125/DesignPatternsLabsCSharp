namespace RPG
{
    internal interface IArmor
    {
        string Item();
    }

    internal interface IWeapon
    {
        string Item();
    }

    internal class BodyArmor : IArmor
    {
        public string Item()
        {
            return "The armor: Body Armor";
        }
    }

    internal class Cloak : IArmor
    {
        public string Item()
        {
            return "The armor: Cloak";
        }
    }

    internal class Sword : IWeapon
    {
        public string Item()
        {
            return "The weapon: Sword";
        }
    }

    internal class Wand : IWeapon
    {
        public string Item()
        {
            return "The weapon: Wand";
        }
    }
}
