using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Rooms;

namespace Collisions
{
    // The search behind ObstacleGeometry.WayOut, one step out at a time: each step tries every way out of
    // whatever the moves so far still leave box in, keeping the shortest move that gets it clear of everything
    internal sealed class WayOutSearch(Rectangle box, List<Rectangle> obstacles)
    {
        private readonly bool onFloor = RoomLayout.FloorBounds.Contains(box);
        private readonly HashSet<Point> tried = [];

        public Point? Best { get; private set; }

        // The moves that, after this step, still leave box inside something
        public List<Point> Step(List<Point> moves)
        {
            List<Point> stillInside = [];
            foreach (Point move in moves)
            {
                Rectangle moved = ObstacleGeometry.Moved(box, move);
                foreach (Rectangle obstacle in obstacles.Where(obstacle => obstacle.Intersects(moved)))
                    TryWaysOut(move, ObstacleGeometry.WaysOutOf(moved, obstacle), stillInside);
            }

            return stillInside;
        }

        private void TryWaysOut(Point move, Point[] sides, List<Point> stillInside)
        {
            foreach (Point side in sides)
            {
                Point total = move + side;
                Rectangle there = ObstacleGeometry.Moved(box, total);
                if (!tried.Add(total) || (onFloor && !RoomLayout.FloorBounds.Contains(there)))
                    continue;

                if (obstacles.Exists(other => other.Intersects(there)))
                    stillInside.Add(total);
                else if (Best is not Point shortest || total.ToVector2().LengthSquared() < shortest.ToVector2().LengthSquared())
                    Best = total;
            }
        }
    }
}
