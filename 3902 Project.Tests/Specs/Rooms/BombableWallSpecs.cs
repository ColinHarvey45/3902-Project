using System;
using Audio;
using CSE_3902_Project;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Cracked walls: solid, and not a doorway, until a bomb goes off against one; then it is a hole on both sides,
    // with the secret sound, and Link can walk through into the room beyond
    public sealed class BombableWallSpecs
    {
        // Far longer than Link takes to walk out past the edge of the room through an open doorway
        private const int FramesWalkingIntoIt = 60;

        // Far longer than the bomb's one-second fuse
        private const int MostFramesToBlowOpen = 120;

        private const string StalfosKeyRoom = "Room05_StalfosKey";

        // Every cracked wall in the dungeon, from both sides: the room, the wall, and the room beyond
        public static TheoryData<string, string, string> CrackedWalls { get; } = new()
        {
            { "Room05_StalfosKey", "Up", "Room10_Map" }, { "Room10_Map", "Down", "Room05_StalfosKey" },
            { "Room07_Compass", "Up", "Room11_Boomerang" }, { "Room11_Boomerang", "Down", "Room07_Compass" },
            { "Room03_StalfosEast", "Right", "Room19_BlueGoriyas" }, { "Room19_BlueGoriyas", "Left", "Room03_StalfosEast" }
        };

        [Theory]
        [MemberData(nameof(CrackedWalls))]
        public void ACrackedWallStopsLinkAndIsNoDoorway(string room, string wall, string beyond)
        {
            using TestGame game = TestGame.Start();
            Direction side = Enum.Parse<Direction>(wall);

            game.JumpTo(room).WalkInto(side, FramesWalkingIntoIt);

            Assert.Equal(room, game.Room.Name);
            Assert.Equal(RoomsView.Edge(RoomLayout.FloorBounds, side), RoomsView.Edge(game.Link.Collider.GetCollider(), side));
            Assert.False(RoomsView.DoorIsOpen(game.Room, side));
            Assert.False(RoomsView.HasDoorway(game.Room, side));
            Assert.False(RoomsView.HasDoorway(game.RoomNamed(beyond), side.Opposite()));
        }

        [Theory]
        [MemberData(nameof(CrackedWalls))]
        public void ABombAgainstACrackedWallBlowsItOpenOnBothSides(string room, string wall, string beyond)
        {
            using TestGame game = TestGame.Start();
            Direction side = Enum.Parse<Direction>(wall);

            BombTheWall(game.JumpTo(room), side);

            Assert.True(RoomsView.HasDoorway(game.Room, side));
            Assert.True(RoomsView.DoorIsOpen(game.RoomNamed(beyond), side.Opposite()));
            Assert.True(RoomsView.HasDoorway(game.RoomNamed(beyond), side.Opposite()));
            Assert.Contains(game.Sounds.InFrame(game.Frame), request => request.IsPlay(Sound.Secret));
            Assert.Equal("BombableWall", RoomsView.DoorLabel(game.Room, side));
        }

        [Theory]
        [MemberData(nameof(CrackedWalls))]
        public void LinkWalksThroughTheHoleIntoTheRoomBeyond(string room, string wall, string beyond)
        {
            using TestGame game = TestGame.Start();
            Direction side = Enum.Parse<Direction>(wall);

            BombTheWall(game.JumpTo(room), side).WalkOutThrough(side);

            Assert.Equal(beyond, game.Room.Name);
        }

        // The blast is two tiles square, so a bomb in the middle of the floor is nowhere near the walls
        [Fact]
        public void ABombAwayFromTheWallLeavesItCracked()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(StalfosKeyRoom).SetHearts(GameSettings.MostHearts).GiveBombs(1)
                .PutLinkJustInside(Direction.Down).Face(Direction.Up).Press(Keys.D3).Step(MostFramesToBlowOpen);

            Assert.True(game.Sounds.Played(Sound.BombBlow));
            Assert.False(RoomsView.DoorIsOpen(game.Room, Direction.Up));
        }

        // Link drops a bomb on the floor tile in front of him, just inside the wall, and waits for it to go off.
        // He is given all his hearts, as the blast and the room's enemies may hurt him
        private static TestGame BombTheWall(TestGame game, Direction side)
        {
            return game.SetHearts(GameSettings.MostHearts).GiveBombs(1).PutLinkJustInside(side).Press(Keys.D3)
                .StepUntil(() => RoomsView.DoorIsOpen(game.Room, side), MostFramesToBlowOpen);
        }
    }
}
