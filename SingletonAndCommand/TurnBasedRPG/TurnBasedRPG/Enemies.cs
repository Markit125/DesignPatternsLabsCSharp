namespace TurnBasedRPG
{
    internal interface IEnemy
    {
        string Damage();
        string Heal();
        string BuffON();
        string BuffOFF();
    }

    internal class Goblin : IEnemy
    {
        public string Damage()
        {
            return "Goblin got damage";
        }

        public string Heal()
        {
            return "Goblin has been healed";
        }

        public string BuffON()
        {
            return "Goblin has been buffed";
        }

        public string BuffOFF()
        {
            return "Goblin has lost buff";
        }
    }

    internal class Dragon : IEnemy
    {
        public string Damage()
        {
            return "Dragon got damage";
        }

        public string Heal()
        {
            return "Dragon has been healed";
        }

        public string BuffON()
        {
            return "Dragon has been buffed";
        }

        public string BuffOFF()
        {
            return "Dragon has lost buff";
        }
    }
}
