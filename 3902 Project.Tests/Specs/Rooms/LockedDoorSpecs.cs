using System;
using Audio;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Keyhole doors: closed to Link without a key; walking into one with a key opens it on both sides, uses the key
    // up, and he walks on through. It stays open after that
    public sealed class LockedDoorSpecs
    {
        // Far longer than Link takes to walk out past the edge of the room through an open doorway
        private const int FramesWalkingIntoIt = 60;

        private const int SeveralKeys = 3;

        private const string Entrance = "Room01_Entrance";
        private const string StalfosNorth = "Room04_StalfosNorth";
        private const string TestRoom = "Room00_Test";

        // Every keyhole door in the dungeon, from both sides: the room, the wall, and the room beyond
        public static TheoryData<string, string, string> KeyholeDoors { get; } = new()
        {
            { "Room01_Entrance", "Up", "Room04_StalfosNorth" },
            { "Room04_StalfosNorth", "Down", "Room01_Entrance" },
            { "Room06_KeeseNorthWest", "Up", "Room08_MovableBlock" },
            { "Room08_MovableBlock", "Down", "Room06_KeeseNorthWest" },
            { "Room10_Map", "Right", "Room11_Boomerang" },
            { "Room11_Boomerang", "Left", "Room10_Map" },
            { "Room12_Wallmasters", "Up", "Room17_Aquamentus" },
            { "Room17_Aquamentus", "Down", "Room12_Wallmasters" },
            { "Room13_WaterMaze", "Up", "Room14_GoriyaKey" },
            { "Room14_GoriyaKey", "Down", "Room13_WaterMaze" },
            { "Room14_GoriyaKey", "Left", "Room15_BladeTraps" },
            { "Room15_BladeTraps", "Right", "Room14_GoriyaKey" }
        };

        [Theory]
        [MemberData(nameof(KeyholeDoors))]
        public void WithoutAKeyALockedDoorStopsLink(string room, string wall, string beyond)
        {
            using TestGame game = TestGame.Start();
            Direction side = Enum.Parse<Direction>(wall);

            game.JumpTo(room).WalkInto(side, FramesWalkingIntoIt);

            Assert.Equal(room, game.Room.Name);
            Assert.Equal(RoomsView.FloorEdge(side), RoomsView.LinkEdge(game, side));
            Assert.False(RoomsView.DoorIsOpen(game.Room, side));
            Assert.False(RoomsView.DoorIsOpen(game.RoomNamed(beyond), side.Opposite()));
            Assert.False(game.Sounds.Played(Sound.DoorUnlock));
        }

        [Theory]
        [MemberData(nameof(KeyholeDoors))]
        public void AKeyOpensALockedDoorOnBothSidesAndLinkWalksOnThrough(string room, string wall, string beyond)
        {
            using TestGame game = TestGame.Start();
            Direction side = Enum.Parse<Direction>(wall);
            int mark = game.JumpTo(room).GiveKeys(1).Sounds.Mark();

            game.WalkOutThrough(side);

            Assert.Equal(beyond, game.Room.Name);
            Assert.Equal(0, game.Link.Inventory.Keys);
            Assert.True(RoomsView.DoorIsOpen(game.RoomNamed(room), side));
            Assert.True(RoomsView.DoorIsOpen(game.Room, side.Opposite()));
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.DoorUnlock));
        }

        [Fact]
        public void OnceUnlockedADoorStaysOpenAndLinkGoesBackWithoutAKey()
        {
            using TestGame game = TestGame.Start();

            game.GiveKeys(1).WalkOutThrough(Direction.Up).WalkOutThrough(Direction.Down);

            Assert.Equal(Entrance, game.Room.Name);
            Assert.True(RoomsView.DoorIsOpen(game.Room, Direction.Up));
            Assert.True(RoomsView.DoorIsOpen(game.RoomNamed(StalfosNorth), Direction.Down));
        }

        [Fact]
        public void ALockedDoorUsesUpOneKeyOfSeveral()
        {
            using TestGame game = TestGame.Start();

            game.GiveKeys(SeveralKeys).WalkOutThrough(Direction.Up);

            Assert.Equal(SeveralKeys - 1, game.Link.Inventory.Keys);
        }

        // The test room's keyhole door has no room beyond it: it opens, but Link stops at the edge of the room
        [Fact]
        public void ALockedDoorWithNoRoomBeyondItOpensButLeadsNowhere()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(TestRoom).GiveKeys(1).WalkInto(Direction.Up, FramesWalkingIntoIt);

            Assert.Equal(TestRoom, game.Room.Name);
            Assert.True(RoomsView.DoorIsOpen(game.Room, Direction.Up));
            Assert.Equal(0, game.Link.Inventory.Keys);
            Assert.Equal(RoomLayout.Bounds.Top, game.Link.Collider.GetCollider().Top);
        }

        // Once open it stays a keyhole door, open; only its look changes
        [Fact]
        public void AnUnlockedDoorIsStillAKeyholeDoor()
        {
            using TestGame game = TestGame.Start();

            game.GiveKeys(1).WalkOutThrough(Direction.Up);

            Assert.Equal("KeyholeLockedDoor", RoomsView.DoorLabel(game.Room, Direction.Down));
            Assert.Equal("KeyholeLockedDoor", RoomsView.DoorLabel(game.RoomNamed(Entrance), Direction.Up));
        }
    }
}
