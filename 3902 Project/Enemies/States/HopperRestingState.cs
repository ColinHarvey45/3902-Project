using CSE_3902_Project;
using Interfaces;
using Microsoft.Xna.Framework;
using Enemies.Hoppers;

namespace Enemies.States
{
    // Sits still for a random moment, then hops again
    internal sealed class HopperRestingState : IEnemyState
    {
        private readonly HoppingEnemy enemy;
        private readonly float restTime;
        private float timer;

        public HopperRestingState(HoppingEnemy enemy)
        {
            this.enemy = enemy;
            HopStyle hops = enemy.Hops;
            restTime = hops.ShortestRest + (hops.LongestRest - hops.ShortestRest) * (float)GameRandom.NextDouble();
        }

        public void Update(GameTime gameTime)
        {
            enemy.Rest();
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (timer >= restTime)
                enemy.ChangeState(new HopperHoppingState(enemy));
        }
    }
}
