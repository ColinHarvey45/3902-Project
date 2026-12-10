using System;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Every wall of every room: what fills the gap in it (a door, a plain wall piece, or nothing in a room without
    // the usual walls), and which room is beyond it on the dungeon map. Rooms are neighbours only through their Map
    // lines, whatever is in the gap; a room off the map has none
    public sealed class RoomSidesSpecs
    {
        private const string None = RoomsView.None;

        // Room, wall, what fills its gap, and the room beyond it
        public static TheoryData<string, string, string, string> Sides { get; } = new()
        {
            { "Room00_Test", "Up", "KeyholeLockedDoor", None },
            { "Room00_Test", "Down", "OpenDoor", None },
            { "Room00_Test", "Left", "BombedWallOpening", None },
            { "Room00_Test", "Right", "DiamondLockedDoor", None },
            { "Room01_Entrance", "Up", "KeyholeLockedDoor", "Room04_StalfosNorth" },
            { "Room01_Entrance", "Down", "OpenDoor", None },
            { "Room01_Entrance", "Left", "OpenDoor", "Room02_KeeseWest" },
            { "Room01_Entrance", "Right", "OpenDoor", "Room03_StalfosEast" },
            { "Room02_KeeseWest", "Up", "Wall", None },
            { "Room02_KeeseWest", "Down", "Wall", None },
            { "Room02_KeeseWest", "Left", "Wall", None },
            { "Room02_KeeseWest", "Right", "OpenDoor", "Room01_Entrance" },
            { "Room03_StalfosEast", "Up", "Wall", None },
            { "Room03_StalfosEast", "Down", "Wall", None },
            { "Room03_StalfosEast", "Left", "OpenDoor", "Room01_Entrance" },
            { "Room03_StalfosEast", "Right", "BombableWall", "Room19_BlueGoriyas" },
            { "Room04_StalfosNorth", "Up", "OpenDoor", "Room05_StalfosKey" },
            { "Room04_StalfosNorth", "Down", "KeyholeLockedDoor", "Room01_Entrance" },
            { "Room04_StalfosNorth", "Left", "Wall", None },
            { "Room04_StalfosNorth", "Right", "Wall", None },
            { "Room05_StalfosKey", "Up", "BombableWall", "Room10_Map" },
            { "Room05_StalfosKey", "Down", "OpenDoor", "Room04_StalfosNorth" },
            { "Room05_StalfosKey", "Left", "OpenDoor", "Room06_KeeseNorthWest" },
            { "Room05_StalfosKey", "Right", "OpenDoor", "Room07_Compass" },
            { "Room06_KeeseNorthWest", "Up", "KeyholeLockedDoor", "Room08_MovableBlock" },
            { "Room06_KeeseNorthWest", "Down", "Wall", None },
            { "Room06_KeeseNorthWest", "Left", "Wall", None },
            { "Room06_KeeseNorthWest", "Right", "DiamondLockedDoor", "Room05_StalfosKey" },
            { "Room07_Compass", "Up", "BombableWall", "Room11_Boomerang" },
            { "Room07_Compass", "Down", "Wall", None },
            { "Room07_Compass", "Left", "OpenDoor", "Room05_StalfosKey" },
            { "Room07_Compass", "Right", "Wall", None },
            { "Room08_MovableBlock", "Up", "Wall", None },
            { "Room08_MovableBlock", "Down", "KeyholeLockedDoor", "Room06_KeeseNorthWest" },
            { "Room08_MovableBlock", "Left", "DiamondLockedDoor", "Room09_OldMan" },
            { "Room08_MovableBlock", "Right", "OpenDoor", "Room10_Map" },
            { "Room09_OldMan", "Up", "Wall", None },
            { "Room09_OldMan", "Down", "Wall", None },
            { "Room09_OldMan", "Left", "Wall", None },
            { "Room09_OldMan", "Right", "OpenDoor", "Room08_MovableBlock" },
            { "Room10_Map", "Up", "OpenDoor", "Room13_WaterMaze" },
            { "Room10_Map", "Down", "BombableWall", "Room05_StalfosKey" },
            { "Room10_Map", "Left", "OpenDoor", "Room08_MovableBlock" },
            { "Room10_Map", "Right", "KeyholeLockedDoor", "Room11_Boomerang" },
            { "Room11_Boomerang", "Up", "Wall", None },
            { "Room11_Boomerang", "Down", "BombableWall", "Room07_Compass" },
            { "Room11_Boomerang", "Left", "KeyholeLockedDoor", "Room10_Map" },
            { "Room11_Boomerang", "Right", "OpenDoor", "Room12_Wallmasters" },
            { "Room12_Wallmasters", "Up", "KeyholeLockedDoor", "Room17_Aquamentus" },
            { "Room12_Wallmasters", "Down", "Wall", None },
            { "Room12_Wallmasters", "Left", "OpenDoor", "Room11_Boomerang" },
            { "Room12_Wallmasters", "Right", "Wall", None },
            { "Room13_WaterMaze", "Up", "KeyholeLockedDoor", "Room14_GoriyaKey" },
            { "Room13_WaterMaze", "Down", "OpenDoor", "Room10_Map" },
            { "Room13_WaterMaze", "Left", "Wall", None },
            { "Room13_WaterMaze", "Right", "Wall", None },
            { "Room14_GoriyaKey", "Up", "Wall", None },
            { "Room14_GoriyaKey", "Down", "KeyholeLockedDoor", "Room13_WaterMaze" },
            { "Room14_GoriyaKey", "Left", "KeyholeLockedDoor", "Room15_BladeTraps" },
            { "Room14_GoriyaKey", "Right", "Wall", None },
            { "Room15_BladeTraps", "Up", "Wall", None },
            { "Room15_BladeTraps", "Down", "Wall", None },
            { "Room15_BladeTraps", "Left", "Wall", None },
            { "Room15_BladeTraps", "Right", "KeyholeLockedDoor", "Room14_GoriyaKey" },
            { "Room16_BowPassage", "Up", None, None },
            { "Room16_BowPassage", "Down", None, None },
            { "Room16_BowPassage", "Left", None, None },
            { "Room16_BowPassage", "Right", None, None },
            { "Room17_Aquamentus", "Up", "Wall", None },
            { "Room17_Aquamentus", "Down", "KeyholeLockedDoor", "Room12_Wallmasters" },
            { "Room17_Aquamentus", "Left", "Wall", None },
            { "Room17_Aquamentus", "Right", "DiamondLockedDoor", "Room18_Triforce" },
            { "Room18_Triforce", "Up", "Wall", None },
            { "Room18_Triforce", "Down", "Wall", None },
            { "Room18_Triforce", "Left", "OpenDoor", "Room17_Aquamentus" },
            { "Room18_Triforce", "Right", "Wall", None },
            { "Room19_BlueGoriyas", "Up", "Wall", None },
            { "Room19_BlueGoriyas", "Down", "Wall", None },
            { "Room19_BlueGoriyas", "Left", "BombableWall", "Room03_StalfosEast" },
            { "Room19_BlueGoriyas", "Right", "Wall", None }
        };

        [Theory]
        [MemberData(nameof(Sides))]
        public void EachWallHasItsDoorAndLeadsToTheRoomBeyondIt(string room, string wall, string door, string beyond)
        {
            using TestGame game = TestGame.Start();
            Room loaded = game.RoomNamed(room);
            Direction side = Enum.Parse<Direction>(wall);

            Assert.Equal(door, RoomsView.DoorLabel(loaded, side));
            Assert.Equal(beyond, RoomsView.NeighbourName(game, loaded, side));
        }

        // Any door but a plain or cracked wall is a doorway (which the map shows) from the start, wherever it leads
        [Fact]
        public void EveryDoorButAPlainOrCrackedWallIsADoorwayFromTheStart()
        {
            using TestGame game = TestGame.Start();

            foreach (Room room in game.Rooms.AllRooms)
            {
                foreach (Direction side in Enum.GetValues<Direction>())
                {
                    bool doorway = RoomsView.DoorLabel(room, side) is not (None or "Wall" or "BombableWall");
                    Assert.True(doorway == RoomsView.HasDoorway(room, side), $"{room.Name} {side}");
                }
            }
        }
    }
}
