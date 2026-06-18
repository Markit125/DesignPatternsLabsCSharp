namespace TurnBasedRPG
{
    internal interface ICommand
    {
        void Execute();
        void UnDO();
    }

    internal class Buff : ICommand
    {
        private IEnemy _receiver;

        public Buff(IEnemy receiver)
        {
            _receiver = receiver;
        }

        public void Execute()
        {
            Console.WriteLine(_receiver.BuffON());
        }

        public void UnDO()
        {
            Console.WriteLine(_receiver.BuffOFF());
        }
    }

    internal class Heal : ICommand
    {
        private IEnemy _receiver;

        public Heal(IEnemy receiver)
        {
            _receiver = receiver;
        }

        public void Execute()
        {
            Console.WriteLine(_receiver.Heal());
        }

        public void UnDO()
        {
            Console.WriteLine(_receiver.Damage());
        }
    }

    internal class NoCommand : ICommand
    {
        public void Execute() { }
        public void UnDO() { }
    }
}
