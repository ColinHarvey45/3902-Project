using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Player;
using Rooms;

namespace Enemies.Wanderers
{
    // Where a Wallmaster comes out of the wall beside Link, and the way it creeps along the wall past him
    internal static class WallmasterRoute
    {
        // It comes out this many tiles along the wall from Link, and creeps this many tiles along it, past him
        private const int TilesAhead = 2;
        private const int TilesAlong = 4;

        // Link is by a wall when he is less than half a tile from it
        private const int NearWall = RoomLayout.TileSize / 2;

        // The wall Link is walking along, if he is close enough to one
        public static Direction? WallBeside(Rectangle link)
        {
            if (link.IsEmpty)
                return null;

            Rectangle floor = RoomLayout.FloorBounds;
            if (link.Top - floor.Top < NearWall) return Direction.Up;
            if (floor.Bottom - link.Bottom < NearWall) return Direction.Down;
            if (link.Left - floor.Left < NearWall) return Direction.Left;
            if (floor.Right - link.Right < NearWall) return Direction.Right;
            return null;
        }

        // Where it starts, in the wall, then the way it goes: out, along the wall, and back in
        public static Vector2[] Plan(Rectangle link, Direction wall)
        {
            (float start, float end) = StretchAlong(link, wall is Direction.Up or Direction.Down);
            Vector2 outwards = wall.ToVector() * RoomLayout.TileSize;
            Vector2 from = OnFloor(wall, start);
            Vector2 to = OnFloor(wall, end);

            return [from + outwards, from, to, to + outwards];
        }

        // Where along the wall it comes out, a little ahead of Link on whichever side of him there is room (or
        // either, at random), and where it creeps to, past him
        private static (float Start, float End) StretchAlong(Rectangle link, bool alongX)
        {
            Rectangle floor = RoomLayout.FloorBounds;
            float lowest = alongX ? floor.Left : floor.Top;
            float highest = (alongX ? floor.Right : floor.Bottom) - RoomLayout.TileSize;
            float linkAt = (alongX ? link.Center.X : link.Center.Y) - RoomLayout.TileSize / 2f;

            int way = GameRandom.Next(2) == 0 ? 1 : -1;
            float ahead = linkAt + way * TilesAhead * RoomLayout.TileSize;
            if (ahead < lowest || ahead > highest)
                way = -way;

            float start = MathHelper.Clamp(linkAt + way * TilesAhead * RoomLayout.TileSize, lowest, highest);
            float end = MathHelper.Clamp(start - way * TilesAlong * RoomLayout.TileSize, lowest, highest);
            return (start, end);
        }

        // The floor tile just inside wall, at a point along it
        private static Vector2 OnFloor(Direction wall, float along)
        {
            Rectangle floor = RoomLayout.FloorBounds;
            float edge = wall switch
            {
                Direction.Up => floor.Top,
                Direction.Down => floor.Bottom - RoomLayout.TileSize,
                Direction.Left => floor.Left,
                _ => floor.Right - RoomLayout.TileSize
            };

            return wall is Direction.Up or Direction.Down ? new Vector2(along, edge) : new Vector2(edge, along);
        }
    }
}
