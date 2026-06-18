namespace SideScroller
{
    internal interface IHeroState
    {
        void HandleInput(Hero hero, string key);
    }

    internal class IdleState : IHeroState
    {
        public void HandleInput(Hero hero, string key)
        {
            if (key == "w")
            {
                Console.WriteLine(hero.name + " starts jump");
                hero.SetState(new JumpingState());
            }
        }
    }

    internal class JumpingState : IHeroState
    {
        public void HandleInput(Hero hero, string key)
        {
            Console.WriteLine(hero.name + " performed jump");
            hero.SetState(new IdleState());
        }
    }

    internal class Hero
    {
        public string name;
        private IHeroState _state = new IdleState();

        public Hero(string name)
        {
            this.name = name;
        }

        internal void SetState(IHeroState state)
        {
            _state = state;
        }

        public IHeroState GetState()
        {
             return _state;
        }

        public void HandleInput(string key)
        {
            _state.HandleInput(this, key);
            _state.HandleInput(this, "");
        }
    }
}
