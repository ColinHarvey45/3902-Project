using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Sprites;

namespace Rooms
{
    // A search for the middle of the spot nearest to middle where something size big lies wholly on the floor, clear
    // of the walls and every solid block (water, statues, fires and closed doors too), so that whatever an enemy
    // drops can be picked up even when it died over a block, as Keese often do. Each search is a new object: Run
    // keeps the nearest spot so far in its fields, so one object is run only once
    internal sealed class ClearSpotSearch(Vector2 middle, Point size, IReadOnlyList<Rectangle> walls, IEnumerable<IBlock> blocks)
    {
        // The spots tried are a sheet pixel apart, out to as far as the whole width of the room, which reaches the
        // floor from anywhere
        private const int Step = (int)Sprite.Scale; // pixels
        private const int MostRings = RoomLayout.RoomColumns * RoomLayout.TileSize / Step;

        private Vector2 nearest;
        private float nearestDistance = float.MaxValue;

        // middle itself if that is clear
        public Vector2 Run()
        {
            nearest = middle;
            if (IsClear(middle))
                return middle;

            // The spots tried line up with the floor's tiles, so that something a tile tall can still fit exactly
            // between a wall and a row of blocks. They start from the one closest to middle
            Vector2 firstOnFloor = RoomLayout.FloorOrigin + size.ToVector2() / 2f;
            Vector2 closest = firstOnFloor + Vector2.Round((middle - firstOnFloor) / Step) * Step;

            // Square rings of spots round that one, a step further out each time, until a ring is further away than
            // the nearest clear spot found so far. Every spot on a ring is more than ring - 1 steps from middle,
            // because the first spot is at most half a step off it
            for (int ring = 0; (ring - 1) * Step < nearestDistance && ring <= MostRings; ring++)
            {
                foreach (Vector2 spot in SpotsAround(closest, ring))
                    TakeIfCloser(spot);
            }

            return nearest;
        }

        private void TakeIfCloser(Vector2 spot)
        {
            float distance = Vector2.Distance(spot, middle);
            if (distance < nearestDistance && IsClear(spot))
            {
                nearest = spot;
                nearestDistance = distance;
            }
        }

        // The spots ring steps out from centre, along the four sides of a square round it (centre itself for ring 0)
        private static IEnumerable<Vector2> SpotsAround(Vector2 centre, int ring)
        {
            if (ring == 0)
                yield return centre;

            for (int along = -ring; along < ring; along++)
            {
                yield return centre + new Vector2(along, -ring) * Step;
                yield return centre + new Vector2(ring, along) * Step;
                yield return centre + new Vector2(-along, ring) * Step;
                yield return centre + new Vector2(-ring, -along) * Step;
            }
        }

        private bool IsClear(Vector2 spot)
        {
            Rectangle box = new((int)(spot.X - size.X / 2f), (int)(spot.Y - size.Y / 2f), size.X, size.Y);

            return RoomLayout.FloorBounds.Contains(box)
                && !walls.Any(wall => wall.Intersects(box))
                && !blocks.Any(block => block.IsSolid && block.Collider.GetCollider().Intersects(box));
        }
    }
}
