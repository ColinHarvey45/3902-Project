using Interfaces;
using Microsoft.Xna.Framework;
using Enemies.Hoppers;

namespace Enemies.States
{
    // Hops in a random direction for a moment, then rests
    internal sealed class HopperHoppingState : IEnemyState
    {
        private readonly HoppingEnemy enemy;
        private float timer;

        public HopperHoppingState(HoppingEnemy enemy)
        {
            this.enemy = enemy;
            enemy.StartHop();
        }

        public void Update(GameTime gameTime)
        {
            enemy.HopForward();
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timer >= enemy.Hops.HopTime)
                enemy.ChangeState(new HopperRestingState(enemy));
        }
    }
}
