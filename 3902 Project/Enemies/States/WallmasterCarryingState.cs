using Enemies.Wanderers;
using Interfaces;
using Microsoft.Xna.Framework;

namespace Enemies.States
{
    // Dragging Link off in direction (towards the nearest wall) until he is taken away. It drags him as far as
    // the edge of the floor, and no further (not out into a doorway)
    internal sealed class WallmasterCarryingState(Wallmaster wallmaster, IPlayer link, Vector2 direction) : IEnemyState
    {
        private const float CarryTime = 1f; // seconds
        private const float CarrySpeed = 1f; // pixels per frame

        private float timeLeft = CarryTime;
        private IPlayer held = link;

        public bool IsHolding => held != null;
        public bool IsTimeUp => timeLeft <= 0;

        public void Update(GameTime gameTime)
        {
            timeLeft -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            Vector2 next = wallmaster.Position + direction * CarrySpeed;
            wallmaster.MoveTo(wallmaster.CanBeAt(next) ? next : wallmaster.Position, gameTime);
            held.PlaceAt(wallmaster.Position);
        }

        // Killed while dragging him, or he has been taken away
        public void LetGo()
        {
            held?.OnReleased();
            held = null;
        }
    }
}
