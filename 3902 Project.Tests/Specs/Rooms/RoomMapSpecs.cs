using System.Linq;
using Microsoft.Xna.Framework;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Where each room file puts its room on the dungeon map, the order the rooms load in, and the one room seen from
    // the side
    public sealed class RoomMapSpecs
    {
        // A room with no Map line
        private const int OffTheMap = -1;

        private const string BowPassage = "Room16_BowPassage";

        // Every room file, in the order the game loads them: file-name order
        private static readonly string[] RoomFiles =
        [
            "Room00_Test", "Room01_Entrance", "Room02_KeeseWest", "Room03_StalfosEast", "Room04_StalfosNorth",
            "Room05_StalfosKey", "Room06_KeeseNorthWest", "Room07_Compass", "Room08_MovableBlock", "Room09_OldMan",
            "Room10_Map", "Room11_Boomerang", "Room12_Wallmasters", "Room13_WaterMaze", "Room14_GoriyaKey",
            "Room15_BladeTraps", "Room16_BowPassage", "Room17_Aquamentus", "Room18_Triforce", "Room19_BlueGoriyas"
        ];

        // Each room's place on the dungeon map (column, row), counted from 0 here though the files count from 1
        public static TheoryData<string, int, int> MapCells { get; } = new()
        {
            { "Room00_Test", OffTheMap, OffTheMap }, { "Room01_Entrance", 2, 5 }, { "Room02_KeeseWest", 1, 5 },
            { "Room03_StalfosEast", 3, 5 }, { "Room04_StalfosNorth", 2, 4 }, { "Room05_StalfosKey", 2, 3 },
            { "Room06_KeeseNorthWest", 1, 3 }, { "Room07_Compass", 3, 3 }, { "Room08_MovableBlock", 1, 2 },
            { "Room09_OldMan", 0, 2 }, { "Room10_Map", 2, 2 }, { "Room11_Boomerang", 3, 2 },
            { "Room12_Wallmasters", 4, 2 }, { "Room13_WaterMaze", 2, 1 }, { "Room14_GoriyaKey", 2, 0 },
            { "Room15_BladeTraps", 1, 0 }, { "Room16_BowPassage", OffTheMap, OffTheMap },
            { "Room17_Aquamentus", 4, 1 }, { "Room18_Triforce", 5, 1 }, { "Room19_BlueGoriyas", 4, 5 }
        };

        // A Map line as written in a file, and the cell it puts the room in
        public static TheoryData<string, int, int> MapLines { get; } = new()
        {
            { "Map,1,1", 0, 0 }, { "Map,8,8", 7, 7 }, { "Map,3,6", 2, 5 }, { "Map, 4 , 2 ", 3, 1 }
        };

        [Theory]
        [MemberData(nameof(MapCells))]
        public void EachRoomIsWhereItsFilePutsItOnTheDungeonMap(string room, int column, int row)
        {
            using TestGame game = TestGame.Start();

            Point? expected = column == OffTheMap ? null : new Point(column, row);
            Assert.Equal(expected, RoomsView.MapCell(game.RoomNamed(room)));
        }

        [Fact]
        public void TheRoomsLoadInFileNameOrder()
        {
            using TestGame game = TestGame.Start();

            Assert.Equal(RoomFiles, game.Rooms.AllRooms.Select(room => room.Name));
        }

        [Fact]
        public void OnlyTheUndergroundPassageIsSeenFromTheSide()
        {
            using TestGame game = TestGame.Start();

            string[] sideView = [.. game.Rooms.AllRooms.Where(RoomsView.IsSideView).Select(room => room.Name)];
            Assert.Equal([BowPassage], sideView);
        }

        [Theory]
        [MemberData(nameof(MapLines))]
        public void AMapLineCountsFromOneButTheRoomCountsFromZero(string line, int column, int row)
        {
            Assert.Equal(new Point(column, row), RoomsView.MapCell(RoomBuilder.Load(line)));
        }

        [Fact]
        public void ARoomWithNoMapLineIsOffTheMap()
        {
            Assert.Null(RoomsView.MapCell(RoomBuilder.Load("Door,Up,OpenDoor")));
        }

        [Fact]
        public void ASideViewLineMakesARoomSeenFromTheSide()
        {
            Assert.True(RoomsView.IsSideView(RoomBuilder.Load("SideView")));
            Assert.False(RoomsView.IsSideView(RoomBuilder.Load("Door,Up,OpenDoor")));
        }
    }
}
