using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Xunit;
using static System.FormattableString;

namespace Tests.Specs.Rooms
{
    // Where a dropped item or a reward lands: the nearest spot where it lies wholly on the floor, clear of the walls
    // and every solid block, so it can always be picked up. Checked in every room from the middle and every corner
    // of every floor tile, for something the size of an item
    public sealed class ClearSpotSpecs
    {
        private const float HalfATile = 0.5f; // tiles

        // Every item is 8 x 16 on the sheet
        private static readonly Point ItemSize = new(32, 64);

        public static TheoryData<string> EveryRoom { get; } = new()
        {
            "Room00_Test", "Room01_Entrance", "Room02_KeeseWest", "Room03_StalfosEast", "Room04_StalfosNorth",
            "Room05_StalfosKey", "Room06_KeeseNorthWest", "Room07_Compass", "Room08_MovableBlock", "Room09_OldMan",
            "Room10_Map", "Room11_Boomerang", "Room12_Wallmasters", "Room13_WaterMaze", "Room14_GoriyaKey",
            "Room15_BladeTraps", "Room16_BowPassage", "Room17_Aquamentus", "Room18_Triforce", "Room19_BlueGoriyas"
        };

        [Theory]
        [MemberData(nameof(EveryRoom))]
        public void FromAnywhereOnTheFloorTheSpotFoundIsClearFloor(string room)
        {
            using TestGame game = TestGame.Start();
            Room loaded = game.RoomNamed(room);

            foreach (Vector2 from in PointsOnTheFloor())
            {
                Vector2 spot = RoomsView.ClearSpotNear(loaded, from, ItemSize);
                Assert.True(RoomsView.IsOnClearFloor(loaded, ItemAround(spot)), Invariant($"from {from} to {spot}"));
            }
        }

        [Theory]
        [MemberData(nameof(EveryRoom))]
        public void ASpotThatIsClearAlreadyIsKept(string room)
        {
            using TestGame game = TestGame.Start();
            Room loaded = game.RoomNamed(room);

            foreach (Vector2 from in PointsOnTheFloor())
            {
                if (RoomsView.IsOnClearFloor(loaded, ItemAround(from)))
                    Assert.Equal(from, RoomsView.ClearSpotNear(loaded, from, ItemSize));
            }
        }

        // Every corner of every floor tile, and the middle of every floor tile
        private static IEnumerable<Vector2> PointsOnTheFloor()
        {
            return Grid(RoomLayout.FloorColumns + 1, RoomLayout.FloorRows + 1, 0)
                .Concat(Grid(RoomLayout.FloorColumns, RoomLayout.FloorRows, HalfATile));
        }

        // The top-left corners of columns x rows floor tiles, moved offset tiles down and right
        private static IEnumerable<Vector2> Grid(int columns, int rows, float offset)
        {
            return Enumerable.Range(0, columns).SelectMany(column => Enumerable.Range(0, rows)
                .Select(row => RoomLayout.TilePosition(column + offset, row + offset)));
        }

        // An item lying with its middle at middle, as the game places one
        private static Rectangle ItemAround(Vector2 middle)
        {
            Point corner = new((int)(middle.X - ItemSize.X / 2f), (int)(middle.Y - ItemSize.Y / 2f));
            return new Rectangle(corner, ItemSize);
        }
    }
}
