using System;
using Microsoft.Xna.Framework;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Where things go on screen. Every position here is in screen pixels: the HUD is the top 224 of the window, and
    // the room (16 x 11 tiles of 64 pixels, the outer two of them wall) is the 1024 x 704 under it
    public sealed class RoomLayoutSpecs
    {
        private const int TilePixels = 64;
        private const int FloorColumns = 12;
        private const int FloorRows = 7;
        private const int RoomColumns = 16;
        private const int RoomRows = 11;
        private const int DoorPixels = 128;

        private static readonly Rectangle Room = new(0, 224, 1024, 704);
        private static readonly Rectangle Floor = new(128, 352, 768, 448);

        // A floor tile (column, row; halves, and tiles past the floor, allowed) and its top-left corner
        public static TheoryData<float, float, float, float> FloorTiles { get; } = new()
        {
            { 0, 0, 128, 352 }, { 11, 6, 832, 736 }, { 5.5f, 3, 480, 544 }, { -1, -1, 64, 288 },
            { 0.25f, 6.5f, 144, 768 }, { 12, 7, 896, 800 }
        };

        // A tile counted from the room's own corner, walls included, as Tiles lines count them
        public static TheoryData<float, float, float, float> RoomTiles { get; } = new()
        {
            { 0, 0, 0, 224 }, { 15, 10, 960, 864 }, { 2, 2, 128, 352 }, { 1, -2, 64, 96 }
        };

        // The top-left corner of the gap in each wall, which the door (or wall piece) fills
        public static TheoryData<string, int, int> Gaps { get; } = new()
        {
            { "Up", 448, 224 }, { "Down", 448, 800 }, { "Left", 0, 512 }, { "Right", 896, 512 }
        };

        // Where Link stands coming into a room through the doorway in each wall: on the floor tile just inside it
        public static TheoryData<string, int, int> Entries { get; } = new()
        {
            { "Up", 480, 352 }, { "Down", 480, 736 }, { "Left", 128, 544 }, { "Right", 832, 544 }
        };

        // How far away the room beyond each wall is drawn while the screen scrolls: one room's width or height
        public static TheoryData<string, int, int> NextRooms { get; } = new()
        {
            { "Up", 0, -704 }, { "Down", 0, 704 }, { "Left", -1024, 0 }, { "Right", 1024, 0 }
        };

        // A box (left, top, width, height) and the edge of the room it has gone past, if any: only going past an
        // edge counts, not touching it, and the top and bottom are checked before the sides
        public static TheoryData<int, int, int, int, string> Boxes { get; } = new()
        {
            { 488, 552, 48, 48, RoomsView.None }, { 488, 224, 48, 48, RoomsView.None }, { 488, 223, 48, 48, "Up" },
            { 488, 880, 48, 48, RoomsView.None }, { 488, 881, 48, 48, "Down" }, { 0, 552, 48, 48, RoomsView.None },
            { -1, 552, 48, 48, "Left" }, { 976, 552, 48, 48, RoomsView.None }, { 977, 552, 48, 48, "Right" },
            { -1, 223, 48, 48, "Up" }, { 977, 881, 48, 48, "Down" }
        };

        [Fact]
        public void TheRoomIsSixteenByElevenTilesWithAFloorOfTwelveBySeven()
        {
            Assert.Equal(TilePixels, RoomLayout.TileSize);
            Assert.Equal((FloorColumns, FloorRows), (RoomLayout.FloorColumns, RoomLayout.FloorRows));
            Assert.Equal((RoomColumns, RoomRows), (RoomLayout.RoomColumns, RoomLayout.RoomRows));
            Assert.Equal(DoorPixels, RoomLayout.DoorSize);
        }

        [Fact]
        public void TheRoomSitsUnderTheHudAndTheFloorTwoTilesInsideIt()
        {
            Assert.Equal(Room, RoomLayout.Bounds);
            Assert.Equal(Floor, RoomLayout.FloorBounds);
            Assert.Equal(Room.Location.ToVector2(), RoomLayout.Origin);
            Assert.Equal(Floor.Location.ToVector2(), RoomLayout.FloorOrigin);
        }

        [Theory]
        [MemberData(nameof(FloorTiles))]
        public void AFloorTileIsCountedFromTheFloorsTopLeftCorner(float column, float row, float x, float y)
        {
            Assert.Equal(new Vector2(x, y), RoomLayout.TilePosition(column, row));
        }

        [Theory]
        [MemberData(nameof(RoomTiles))]
        public void ARoomTileIsCountedFromTheRoomsTopLeftCorner(float column, float row, float x, float y)
        {
            Assert.Equal(new Vector2(x, y), RoomLayout.RoomTilePosition(column, row));
        }

        [Theory]
        [MemberData(nameof(Gaps))]
        public void EachWallHasAGapInItsMiddle(string wall, int x, int y)
        {
            Assert.Equal(new Vector2(x, y), RoomLayout.DoorPosition(Enum.Parse<Direction>(wall)));
        }

        [Theory]
        [MemberData(nameof(Entries))]
        public void LinkComesInOnTheFloorTileJustInsideTheDoorway(string wall, int x, int y)
        {
            Assert.Equal(new Vector2(x, y), RoomLayout.EntryPosition(Enum.Parse<Direction>(wall)));
        }

        [Theory]
        [MemberData(nameof(NextRooms))]
        public void TheRoomBeyondAWallIsOneRoomAwayOnScreen(string wall, int x, int y)
        {
            Assert.Equal(new Vector2(x, y), RoomLayout.NextRoomOffset(Enum.Parse<Direction>(wall)));
        }

        [Theory]
        [MemberData(nameof(Boxes))]
        public void ABoxHasCrossedAnEdgeOnlyOnceItIsPastIt(int left, int top, int width, int height, string edge)
        {
            Direction? crossed = RoomLayout.EdgeCrossed(new Rectangle(left, top, width, height));

            Assert.Equal(edge, crossed?.ToString() ?? RoomsView.None);
        }
    }
}
