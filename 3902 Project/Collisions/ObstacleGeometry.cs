using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Rooms;

namespace Collisions
{
    // The sums behind moving about (see MovementCollisions): how far to move a box to get it out of, or past, the
    // walls and blocks in its way
    internal static class ObstacleGeometry
    {
        // Link steps round a corner if stepping aside half a tile or less gets him past it
        private const int SidestepLimit = RoomLayout.TileSize / 2;

        // How many things in a row an enemy can be pushed out of in one go, e.g. a block and then the one beside it
        private const int MostStepsOut = 3;

        // How far box would have to step sideways (along side) before it could move forward without touching
        // anything, or null if that is further than SidestepLimit or something is in the way of the sidestep
        public static int? SidestepToGetPast(Rectangle box, Point forward, Point side, List<Rectangle> obstacles)
        {
            int distance = 0;
            while (distance <= SidestepLimit)
            {
                Rectangle moved = box;
                moved.Offset(forward.X + side.X * distance, forward.Y + side.Y * distance);

                int blocking = obstacles.FindIndex(obstacle => obstacle.Intersects(moved));
                if (blocking < 0)
                {
                    Rectangle sidestep = Rectangle.Union(box, Moved(box, new Point(side.X * distance, side.Y * distance)));
                    return obstacles.Exists(obstacle => obstacle.Intersects(sidestep)) ? null : distance;
                }

                distance += DistanceToClear(moved, obstacles[blocking], side);
            }

            return null;
        }

        // How much further box has to go along side to clear the far side of obstacle
        private static int DistanceToClear(Rectangle box, Rectangle obstacle, Point side)
        {
            if (side.X > 0)
                return obstacle.Right - box.Left;
            if (side.X < 0)
                return box.Right - obstacle.Left;
            if (side.Y > 0)
                return obstacle.Bottom - box.Top;
            return box.Bottom - obstacle.Top;
        }

        // An enemy's hitbox, grown about its middle to a whole tile if it is smaller than that
        public static Rectangle FloorTakenUp(Rectangle hitbox)
        {
            int width = Math.Max(hitbox.Width, RoomLayout.TileSize);
            int height = Math.Max(hitbox.Height, RoomLayout.TileSize);
            return new Rectangle(hitbox.Center.X - width / 2, hitbox.Center.Y - height / 2, width, height);
        }

        // The shortest move that takes box clear of every obstacle: out across a side of one it overlaps, then, if
        // that lands it in another, out of that one too, and so on (an enemy knocked into the corner where two
        // blocks meet has to come out of both). A box on the floor is never moved off it, out into a doorway.
        // Zero if box is clear already
        public static Vector2 WayOut(Rectangle box, List<Rectangle> obstacles)
        {
            if (!obstacles.Exists(obstacle => obstacle.Intersects(box)))
                return Vector2.Zero;

            WayOutSearch search = new(box, obstacles);
            List<Point> moves = [Point.Zero];
            for (int step = 0; step < MostStepsOut && moves.Count > 0; step++)
                moves = search.Step(moves);

            // Boxed in on every side (which no room does): straight out of the first thing it is in, as before
            return search.Best?.ToVector2() ?? PushOut(box, obstacles.Find(obstacle => obstacle.Intersects(box)));
        }

        // How far to move box to take it out of obstacle across each of its four sides. Up and down come first, so
        // that of two ways out as short as each other it goes up or down, as PushOut does
        public static Point[] WaysOutOf(Rectangle box, Rectangle obstacle)
        {
            return
            [
                new Point(0, obstacle.Top - box.Bottom),
                new Point(0, obstacle.Bottom - box.Top),
                new Point(obstacle.Left - box.Right, 0),
                new Point(obstacle.Right - box.Left, 0)
            ];
        }

        public static Rectangle Moved(Rectangle box, Point move)
        {
            box.Offset(move);
            return box;
        }

        // How far to move a box so it no longer overlaps an obstacle: straight out across whichever side of the
        // obstacle is nearest, as in Caden's original block collision. All the way out, even for a box that is deep
        // inside it. Zero if they don't overlap
        public static Vector2 PushOut(Rectangle box, Rectangle obstacle)
        {
            if (!box.Intersects(obstacle))
                return Vector2.Zero;

            int left = obstacle.Left - box.Right;
            int right = obstacle.Right - box.Left;
            int up = obstacle.Top - box.Bottom;
            int down = obstacle.Bottom - box.Top;

            int across = -left < right ? left : right;
            int upOrDown = -up < down ? up : down;

            return Math.Abs(across) < Math.Abs(upOrDown) ? new Vector2(across, 0) : new Vector2(0, upOrDown);
        }
    }
}
