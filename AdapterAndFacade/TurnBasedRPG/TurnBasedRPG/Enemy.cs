namespace TurnBasedRPG
{
    internal interface IEnemy
    {
        string Attack();
    }

    internal class SpecialEnemy
    {
        public string CastSpell()
        {
            return "Cast Spell";
        }
    }

    internal class EnemyAdapter : IEnemy
    {
        private SpecialEnemy _enemy;

        public EnemyAdapter(SpecialEnemy specialEnemy)
        {
            _enemy = specialEnemy;
        }

        public string Attack()
        {
            return _enemy.CastSpell();
        }
    }
}
