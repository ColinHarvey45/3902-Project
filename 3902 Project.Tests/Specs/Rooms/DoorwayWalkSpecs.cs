using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Walking out through a doorway: the screen scrolls for a second, and Link comes into the room beyond it just
    // inside the doorway facing the one he left by. A doorway with no room beyond it on the map leads nowhere.
    // Locked doors, shutters and cracked walls have specs of their own
    public sealed class DoorwayWalkSpecs
    {
        private const int ScrollFrames = 60; // one second
        private const int HalfTheScroll = ScrollFrames / 2;

        // Far longer than Link takes to walk from just inside a doorway out past the edge of the room
        private const int FramesWalkingIntoTheEdge = 60;

        // How near the middle of his slide Link is halfway through the scroll
        private const float SlideTolerance = 0.01f; // pixels

        private const string Entrance = "Room01_Entrance";
        private const string StalfosRoom = "Room03_StalfosEast";
        private const string SpecBelow = "SpecBelow";

        // A spec room below the entrance on the map, with its own doorway at the top
        private static readonly string[] RoomBelowTheEntrance = ["Map,3,7", "Door,Up,OpenDoor"];

        // Every doorway in the dungeon that is open from the start, both ways, and the three shutters as Link comes
        // in by them (each opens to let him through): the room, the wall, and the room beyond
        public static TheoryData<string, string, string> OpenDoorways { get; } = new()
        {
            { "Room01_Entrance", "Left", "Room02_KeeseWest" },
            { "Room02_KeeseWest", "Right", "Room01_Entrance" },
            { "Room01_Entrance", "Right", "Room03_StalfosEast" },
            { "Room03_StalfosEast", "Left", "Room01_Entrance" },
            { "Room04_StalfosNorth", "Up", "Room05_StalfosKey" },
            { "Room05_StalfosKey", "Down", "Room04_StalfosNorth" },
            { "Room05_StalfosKey", "Right", "Room07_Compass" },
            { "Room07_Compass", "Left", "Room05_StalfosKey" },
            { "Room08_MovableBlock", "Right", "Room10_Map" },
            { "Room10_Map", "Left", "Room08_MovableBlock" },
            { "Room10_Map", "Up", "Room13_WaterMaze" },
            { "Room13_WaterMaze", "Down", "Room10_Map" },
            { "Room11_Boomerang", "Right", "Room12_Wallmasters" },
            { "Room12_Wallmasters", "Left", "Room11_Boomerang" },
            { "Room05_StalfosKey", "Left", "Room06_KeeseNorthWest" },
            { "Room09_OldMan", "Right", "Room08_MovableBlock" },
            { "Room18_Triforce", "Left", "Room17_Aquamentus" }
        };

        [Theory]
        [MemberData(nameof(OpenDoorways))]
        public void WalkingOutThroughADoorwayBringsLinkJustInsideTheRoomBeyond(string room, string wall, string beyond)
        {
            using TestGame game = TestGame.Start();
            Direction side = Enum.Parse<Direction>(wall);

            game.JumpTo(room).WalkOutThrough(side);

            Assert.Equal(beyond, game.Room.Name);
            Assert.Equal(RoomLayout.EntryPosition(side.Opposite()), game.Link.Position);
            Assert.Equal("Playing", game.State);
        }

        [Fact]
        public void TheScreenScrollsForOneSecondWhileLinkSlidesAcrossToTheFarDoorway()
        {
            using TestGame game = TestGame.Start();
            game.PutLinkInDoorway(Direction.Right).Hold(Keys.Right)
                .StepUntil(() => game.State == "RoomTransition", FramesWalkingIntoTheEdge).ReleaseAll();
            Vector2 halfway = Vector2.Lerp(game.Link.Position, RoomLayout.EntryPosition(Direction.Left), 0.5f);

            game.Step(HalfTheScroll);
            Assert.True(Vector2.Distance(halfway, game.Link.Position) < SlideTolerance, $"{game.Link.Position}");

            game.Step(HalfTheScroll - 1);
            Assert.Equal(("RoomTransition", Entrance), (game.State, game.Room.Name));

            game.Step();
            Assert.Equal(("Playing", StalfosRoom), (game.State, game.Room.Name));
        }

        [Fact]
        public void TheEntrancesBottomDoorwayLeadsNowhereSoLinkStopsAtTheEdge()
        {
            using TestGame game = TestGame.Start();

            game.WalkInto(Direction.Down, FramesWalkingIntoTheEdge);

            Assert.Equal(("Playing", Entrance), (game.State, game.Room.Name));
            Assert.Equal(RoomLayout.Bounds.Bottom, game.Link.Collider.GetCollider().Bottom);
        }

        [Fact]
        public void ARoomPutBelowTheEntranceOnTheMapIsWhereItsBottomDoorwayLeads()
        {
            using TestGame game =
                TestGame.WithRooms(TestGame.DefaultSeed, new SpecRoom(SpecBelow, RoomBelowTheEntrance));

            game.WalkOutThrough(Direction.Down);

            Assert.Equal(SpecBelow, game.Room.Name);
            Assert.Equal(RoomLayout.EntryPosition(Direction.Up), game.Link.Position);
        }

        [Fact]
        public void TheTestRoomIsOffTheMapSoItsDoorwaysLeadNowhere()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo("Room00_Test").WalkInto(Direction.Down, FramesWalkingIntoTheEdge);

            Assert.Equal("Room00_Test", game.Room.Name);
            Assert.Equal(RoomLayout.Bounds.Bottom, game.Link.Collider.GetCollider().Bottom);
        }

        // A bomb dropped just before Link walks out is still there while the screen scrolls, but not in the new room
        [Fact]
        public void WhateverIsFlyingIsLeftBehindInTheOldRoom()
        {
            using TestGame game = TestGame.Start();
            game.GiveBombs(1).Face(Direction.Left).Press(Keys.D3);

            game.PutLinkInDoorway(Direction.Right).Hold(Keys.Right)
                .StepUntil(() => game.State == "RoomTransition", FramesWalkingIntoTheEdge).ReleaseAll();
            Assert.Single(game.Projectiles);

            game.StepUntil(() => game.State == "Playing", ScrollFrames);
            Assert.Empty(game.Projectiles);
        }
    }
}
