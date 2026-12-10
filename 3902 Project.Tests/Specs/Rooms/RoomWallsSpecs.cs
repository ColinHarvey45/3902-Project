using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // The solid walls of a room: a ring two tiles thick, solid everywhere but the gap in the middle of each wall
    // (which a door or a wall piece fills), and strips just outside the room all round so nothing leaves the screen
    public sealed class RoomWallsSpecs
    {
        // The left and right door gaps are half a tile off the tiles, so the walls are checked in half tiles
        private const int Square = RoomLayout.TileSize / 2; // pixels

        // One strip beyond each wall
        private const int OutsideStrips = 4;

        private const string UsualRoom = "Room01_Entrance";
        private const string WithoutUsualWalls = "Room16_BowPassage";

        [Fact]
        public void TheWallsAreSolidEverywhereButTheFourDoorGaps()
        {
            using TestGame game = TestGame.Start();
            IReadOnlyList<Rectangle> walls = RoomsView.Walls(game.RoomNamed(UsualRoom));
            Rectangle[] gaps = [.. Enum.GetValues<Direction>().Select(Gap)];

            foreach (Rectangle square in SquaresOf(RoomLayout.Bounds))
            {
                bool open = RoomLayout.FloorBounds.Contains(square) || gaps.Any(gap => gap.Contains(square));
                bool solid = walls.Any(wall => wall.Contains(square));
                bool touched = walls.Any(wall => wall.Intersects(square));

                Assert.True(solid == !open && touched == solid, $"{square}");
            }
        }

        [Fact]
        public void EveryRoomIsFencedInByStripsJustOutsideIt()
        {
            using TestGame game = TestGame.Start();
            Rectangle[] strips = [.. RoomsView.Walls(game.RoomNamed(WithoutUsualWalls))];
            Rectangle grown = RoomLayout.Bounds;
            grown.Inflate(RoomLayout.TileSize, RoomLayout.TileSize);

            Assert.Equal(OutsideStrips, strips.Length);
            Assert.All(strips, strip => Assert.False(strip.Intersects(RoomLayout.Bounds)));
            Assert.All(SquaresOf(grown).Where(IsBesideTheRoom),
                square => Assert.True(strips.Any(strip => strip.Contains(square)), $"{square}"));
        }

        [Fact]
        public void AUsualRoomHasTheStripsOutsideItAsWellAsItsWalls()
        {
            using TestGame game = TestGame.Start();
            IReadOnlyList<Rectangle> walls = RoomsView.Walls(game.RoomNamed(UsualRoom));

            Assert.All(RoomsView.Walls(game.RoomNamed(WithoutUsualWalls)), strip => Assert.Contains(strip, walls));
        }

        private static IEnumerable<Rectangle> SquaresOf(Rectangle area)
        {
            for (int x = area.Left; x < area.Right; x += Square)
            {
                for (int y = area.Top; y < area.Bottom; y += Square)
                    yield return new Rectangle(x, y, Square, Square);
            }
        }

        // Just outside the room, straight across from one of its walls (the corners outside it aren't fenced)
        private static bool IsBesideTheRoom(Rectangle square)
        {
            Rectangle room = RoomLayout.Bounds;
            bool across = square.Left >= room.Left && square.Right <= room.Right;
            bool upOrDown = square.Top >= room.Top && square.Bottom <= room.Bottom;

            return !room.Intersects(square) && (across || upOrDown);
        }

        private static Rectangle Gap(Direction side)
        {
            Point corner = RoomLayout.DoorPosition(side).ToPoint();
            return new Rectangle(corner.X, corner.Y, RoomLayout.DoorSize, RoomLayout.DoorSize);
        }
    }
}
