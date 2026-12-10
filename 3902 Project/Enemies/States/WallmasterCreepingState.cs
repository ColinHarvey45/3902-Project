using System.Collections.Generic;
using Enemies.Wanderers;
using Interfaces;
using Microsoft.Xna.Framework;

namespace Enemies.States
{
    // Out of the wall, creeping along path (out, along the wall, and back in), then hiding in the wall again
    internal sealed class WallmasterCreepingState(Wallmaster wallmaster, IReadOnlyList<Vector2> path) : IEnemyState
    {
        private const float CreepSpeed = 2f; // pixels per frame

        private int nextOnPath;

        public void Update(GameTime gameTime)
        {
            Vector2 toNext = path[nextOnPath] - wallmaster.Position;
            if (toNext.Length() > CreepSpeed)
            {
                wallmaster.MoveTo(wallmaster.Position + Vector2.Normalize(toNext) * CreepSpeed, gameTime);
                return;
            }

            nextOnPath++;
            if (nextOnPath == path.Count)
                wallmaster.GoBackIntoTheWallAt(path[^1]);
            else
                wallmaster.MoveTo(path[nextOnPath - 1], gameTime);
        }
    }
}
