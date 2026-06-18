namespace TurnBasedRPG
{
    internal class Field
    {
        private ICommand _command;

        public Field()
        {
            _command = new NoCommand();
        }

        public void SetCommand(ICommand command)
        {
            _command = command;
        }

        public void EnterField()
        {
            _command.Execute();
        }

        public void ExitField()
        {
            _command.UnDO();
        }
    }
}
