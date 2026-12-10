using System;
using System.Collections.Generic;
using System.Linq;
using Rooms;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;
using static System.FormattableString;

namespace Tests.Specs.Rooms
{
    // What each room file puts in its room as the game starts, before Link has been in it: its enemies, the
    // items lying about and the NPCs, each in file order, and its blocks, doors and wall pieces counted by kind.
    // Rewards and the items enemies carry aren't in the room yet (see RewardSpecs and DropSpecs)
    public sealed class RoomContentsSpecs
    {
        // Enemies; then items; then NPCs (each list in file order, labels joined by commas)
        public static TheoryData<string, string, string, string> Characters { get; } = new()
        {
            { "Room00_Test", "Stalfos,Zol,Gel,Keese,Goriya,Wallmaster,BladeTrap,Aquamentus",
                "Heart,HeartContainer,Rupee,TriforcePiece,Key,Map,Compass,Bow,BoomerangItem,BombItem,Clock,Fairy",
                "OldMan" },
            { "Room01_Entrance", "", "", "" },
            { "Room02_KeeseWest", "Keese,Keese,Keese", "", "" },
            { "Room03_StalfosEast", "Stalfos,Stalfos,Stalfos,Stalfos,Stalfos", "", "" },
            { "Room04_StalfosNorth", "Stalfos,Stalfos,Stalfos", "", "" },
            { "Room05_StalfosKey", "Stalfos,Stalfos,Stalfos,Stalfos,Stalfos", "", "" },
            { "Room06_KeeseNorthWest", "Keese,Keese,Keese,Keese,Keese,Keese", "", "" },
            { "Room07_Compass", "Keese,Keese,Keese,Keese,Keese,Keese,Keese,Keese", "Compass", "" },
            { "Room08_MovableBlock", "Gel,Gel,Gel", "", "" },
            { "Room09_OldMan", "", "", "OldMan" },
            { "Room10_Map", "Gel,Gel,Gel,Gel,Gel", "Map", "" },
            { "Room11_Boomerang", "Goriya,Goriya,Goriya", "", "" },
            { "Room12_Wallmasters", "Wallmaster,Wallmaster,Wallmaster,Wallmaster,Wallmaster,Wallmaster,Wallmaster,Wallmaster",
                "Key", "" },
            { "Room13_WaterMaze", "Stalfos,Stalfos,Stalfos", "", "" },
            { "Room14_GoriyaKey", "Goriya,Goriya,Goriya", "", "" },
            { "Room15_BladeTraps", "BladeTrap,BladeTrap,BladeTrap,BladeTrap", "", "" },
            { "Room16_BowPassage", "Keese,Keese,Keese,Keese", "Bow", "" },
            { "Room17_Aquamentus", "Aquamentus", "", "" },
            { "Room18_Triforce", "", "TriforcePiece", "" },
            { "Room19_BlueGoriyas", "BlueGoriya,BlueGoriya,BlueGoriya,BlueGoriya", "", "" }
        };

        // Every block in the room (floor symbols, Block lines, and the door or wall piece in each gap), counted by kind
        public static TheoryData<string, string> Blocks { get; } = new()
        {
            { "Room00_Test", "BlackTile:1,BlueGap:1,BombedWallOpening:1,DiamondLockedDoor:1,DragonStatue:1,FireBlock:2,"
                + "FishStatue:1,KeyholeLockedDoor:1,Ladder:1,OpenDoor:1,SandTile:1,SquareBlock:1,Stairs:1,WhiteBrick:1" },
            { "Room01_Entrance", "DragonStatue:6,FishStatue:6,KeyholeLockedDoor:1,OpenDoor:3,SandTile:12" },
            { "Room02_KeeseWest", "OpenDoor:1,Wall:3" },
            { "Room03_StalfosEast", "BombableWall:1,OpenDoor:1,SquareBlock:12,Wall:2" },
            { "Room04_StalfosNorth", "KeyholeLockedDoor:1,OpenDoor:1,SquareBlock:6,Wall:2" },
            { "Room05_StalfosKey", "BombableWall:1,OpenDoor:3,SquareBlock:4" },
            { "Room06_KeeseNorthWest", "DiamondLockedDoor:1,KeyholeLockedDoor:1,SquareBlock:6,Wall:2" },
            { "Room07_Compass", "BombableWall:1,OpenDoor:1,SquareBlock:4,Wall:2" },
            { "Room08_MovableBlock", "DiamondLockedDoor:1,KeyholeLockedDoor:1,OpenDoor:1,PushableBlock:1,Wall:1" },
            { "Room09_OldMan", "BlackTile:84,FireBlock:2,OpenDoor:1,Wall:3" },
            { "Room10_Map", "BombableWall:1,KeyholeLockedDoor:1,OpenDoor:2,SquareBlock:10" },
            { "Room11_Boomerang", "BombableWall:1,KeyholeLockedDoor:1,OpenDoor:1,SquareBlock:4,Wall:1" },
            { "Room12_Wallmasters", "KeyholeLockedDoor:1,OpenDoor:1,SquareBlock:18,Wall:2" },
            { "Room13_WaterMaze", "BlueGap:46,KeyholeLockedDoor:1,OpenDoor:1,Wall:2" },
            { "Room14_GoriyaKey", "BlueGap:24,KeyholeLockedDoor:2,Wall:2" },
            { "Room15_BladeTraps", "KeyholeLockedDoor:1,PushableBlock:1,SquareBlock:7,Stairs:1,Wall:3" },
            { "Room16_BowPassage", "Ladder:11,WhiteBrick:108" },
            { "Room17_Aquamentus", "DiamondLockedDoor:1,KeyholeLockedDoor:1,SquareBlock:20,Wall:2" },
            { "Room18_Triforce", "DragonStatue:2,FishStatue:2,OpenDoor:1,SquareBlock:24,Wall:3" },
            { "Room19_BlueGoriyas", "BombableWall:1,SquareBlock:4,Wall:3" }
        };

        [Theory]
        [MemberData(nameof(Characters))]
        public void EachRoomStartsWithTheEnemiesItemsAndNpcsItsFileLists(
            string room, string enemies, string items, string npcs)
        {
            using TestGame game = TestGame.Start();
            Room loaded = game.RoomNamed(room);

            Assert.Equal(enemies, Listed(loaded.Enemies));
            Assert.Equal(items, Listed(loaded.Items));
            Assert.Equal(npcs, Listed(loaded.Npcs));
        }

        [Theory]
        [MemberData(nameof(Blocks))]
        public void EachRoomHasTheBlocksDoorsAndWallPiecesItsFileLists(string room, string blocks)
        {
            using TestGame game = TestGame.Start();

            IEnumerable<string> counted = game.RoomNamed(room).Blocks.GroupBy(Labels.Of)
                .OrderBy(kind => kind.Key, StringComparer.Ordinal)
                .Select(kind => Invariant($"{kind.Key}:{kind.Count()}"));
            Assert.Equal(blocks, string.Join(',', counted));
        }

        private static string Listed<T>(IEnumerable<T> things)
        {
            return string.Join(',', things.Select(thing => Labels.Of(thing)));
        }
    }
}
