using CSE_3902_Project;
using Interfaces;
using Microsoft.Xna.Framework;

namespace Enemies.States
{
    // Waits unseen in the wall for a random moment, when Link comes into the room and after each time it comes out
    internal sealed class WallmasterHidingState : IEnemyState
    {
        private const float ShortestWait = 1f; // seconds
        private const float LongestWait = 3f; // seconds

        private float waitLeft = ShortestWait + (float)GameRandom.NextDouble() * (LongestWait - ShortestWait);

        public bool IsDoneWaiting => waitLeft <= 0;

        public void Update(GameTime gameTime)
        {
            waitLeft -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        }
    }
}
