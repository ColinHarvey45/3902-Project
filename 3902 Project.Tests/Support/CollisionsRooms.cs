using Microsoft.Xna.Framework;
using Player;
using Rooms;

namespace Tests.Support
{
    // Room-file lines (see the top of Rooms/RoomLoader.cs) the specs about projectiles and collisions build their
    // rooms from, and where the walls they are stopped by are
    internal static class CollisionsRooms
    {
        // A plain wall in every door gap, so a room's walls go all the way round with no way out
        public static readonly string[] WalledIn = ["Door,Up,Wall", "Door,Down,Wall", "Door,Left,Wall", "Door,Right,Wall"];

        // An open door in every gap, so things can go out through the middle of each wall
        public static readonly string[] OpenDoors =
            ["Door,Up,OpenDoor", "Door,Down,OpenDoor", "Door,Left,OpenDoor", "Door,Right,OpenDoor"];

        // The lines that put one of something on a floor tile: a floor symbol (one character, e.g. "Q", which
        // takes the Floor lines) or a kind of block (a class name, e.g. "FireBlock")
        public static string[] OneBlock(string symbolOrKind, int column, int row)
        {
            return symbolOrKind.Length == 1
                ? RoomBuilder.FloorWith(symbolOrKind[0], column, row)
                : [RoomBuilder.Line("Block", symbolOrKind, column, row)];
        }

        // How far the leading edge of box (going that way) is short of line, a wall's edge across its way: e.g. going
        // Up, how far its top is below line. Negative once it has gone past
        public static int GapBefore(Rectangle box, Direction way, int line)
        {
            return way switch
            {
                Direction.Up => box.Top - line,
                Direction.Down => line - box.Bottom,
                Direction.Left => box.Left - line,
                _ => line - box.Right
            };
        }

        // The edge of the room's floor on that side, where the walls start
        public static int FloorEdge(Direction side)
        {
            return EdgeOf(RoomLayout.FloorBounds, side);
        }

        // The edge of the whole room on that side, walls included, past which is outside
        public static int RoomEdge(Direction side)
        {
            return EdgeOf(RoomLayout.Bounds, side);
        }

        public static int EdgeOf(Rectangle box, Direction side)
        {
            return side switch
            {
                Direction.Up => box.Top,
                Direction.Down => box.Bottom,
                Direction.Left => box.Left,
                _ => box.Right
            };
        }
    }
}
