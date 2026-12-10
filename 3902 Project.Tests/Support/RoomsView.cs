using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Rooms;
using Tests.Support.Probe;

namespace Tests.Support
{
    // What the room specs read from the rooms beyond what TestGame shows: where each room is on the dungeon map,
    // what fills the gap in each wall and which room is beyond it, the stairs, and where a dropped item would land.
    // Each read goes through the game's own public members, so if the refactor renames them only this file changes
    internal static class RoomsView
    {
        // Shown for a wall with no door piece, or no room, beyond it
        public const string None = "none";

        // Counted from 0 (the room files count from 1); null for a room that isn't on the dungeon map
        public static Point? MapCell(Room room) => room.MapPosition;

        public static bool IsSideView(Room room) => room.IsSideView;

        // The label of the door (or plain wall piece) filling the gap in that wall, or None
        public static string DoorLabel(Room room, Direction side)
        {
            return room.DoorOn(side) is IBlock door ? Labels.Of(door) : None;
        }

        // True if nothing in the gap stops Link: an open door, a door he has unlocked, an open shutter or a hole
        public static bool DoorIsOpen(Room room, Direction side)
        {
            return room.DoorOn(side) is IBlock door && !door.IsSolid;
        }

        // A doorway, which the map shows, rather than a plain wall: any door, or a cracked wall once blown open
        public static bool HasDoorway(Room room, Direction side) => room.HasDoorway(side);

        // The name of the room beyond that wall on the dungeon map, or None
        public static string NeighbourName(TestGame game, Room room, Direction side)
        {
            return game.Rooms.NeighbourOf(room, side)?.Name ?? None;
        }

        // The room's stairs (and ladder tops): the tile that is stepped on, the room it leads to, and where Link lands
        public static IReadOnlyList<(Rectangle Area, string Destination, Vector2 Arrival)> Warps(Room room)
        {
            return [.. room.Warps.Select(warp => (warp.Area, warp.Destination, warp.Arrival))];
        }

        // The middle of the spot nearest to middle where something size big lies wholly on clear floor
        public static Vector2 ClearSpotNear(Room room, Vector2 middle, Point size)
        {
            return room.NearestClearSpot(middle, size);
        }

        // The solid parts of the room's walls, and the strips just outside the room
        public static IReadOnlyList<Rectangle> Walls(Room room) => room.Walls;

        // The edge of the floor on that side, and the side of Link's hitbox facing that way: the two are the same
        // when he is pressed against that wall, or the door in it
        public static int FloorEdge(Direction side) => Edge(RoomLayout.FloorBounds, side);
        public static int LinkEdge(TestGame game, Direction side) => Edge(game.Link.Collider.GetCollider(), side);

        // The side of box facing that way, e.g. its top for Up
        public static int Edge(Rectangle box, Direction side)
        {
            return side switch
            {
                Direction.Up => box.Top,
                Direction.Down => box.Bottom,
                Direction.Left => box.Left,
                _ => box.Right
            };
        }

        // Whether box lies wholly on the floor, clear of the walls and of every solid block (closed doors too)
        public static bool IsOnClearFloor(Room room, Rectangle box)
        {
            return RoomLayout.FloorBounds.Contains(box)
                && !room.Walls.Any(wall => wall.Intersects(box))
                && !room.Blocks.Any(block => block.IsSolid && block.Collider.GetCollider().Intersects(box));
        }
    }
}
