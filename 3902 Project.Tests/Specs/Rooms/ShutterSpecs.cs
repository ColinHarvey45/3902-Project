using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Shutters (diamond doors): one Link comes in by opens to let him through and shuts behind him, with the door
    // sound, while the room's enemies live; the room opens its shutters, with the same sound, once it is cleared.
    // Blade Traps don't count. Room 8's shutter, which its block opens, is in PushedBlockShutterSpecs
    public sealed class ShutterSpecs
    {
        // Far longer than Link takes to walk out past the edge of the room through an open doorway
        private const int FramesWalkingIntoIt = 60;

        private const string StalfosKeyRoom = "Room05_StalfosKey";
        private const string KeeseRoom = "Room06_KeeseNorthWest";
        private const string BossRoom = "Room17_Aquamentus";
        private const string TriforceRoom = "Room18_Triforce";

        private static readonly string[] ShutterAndBladeTrap = ["Door,Up,DiamondLockedDoor", "Enemy,BladeTrap,0,0"];

        [Fact]
        public void RoomSixsShutterOpensForLinkAsTheScreenScrollsIn()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(StalfosKeyRoom).PutLinkInDoorway(Direction.Left).Hold(Keys.Left)
                .StepUntil(() => game.State == "RoomTransition", FramesWalkingIntoIt);

            Assert.True(RoomsView.DoorIsOpen(game.RoomNamed(KeeseRoom), Direction.Right));
        }

        [Fact]
        public void RoomSixsShutterShutsBehindLinkWithTheDoorSoundOnceHeIsIn()
        {
            using TestGame game = TestGame.Start();
            int mark = game.JumpTo(StalfosKeyRoom).Sounds.Mark();

            game.WalkOutThrough(Direction.Left);

            Assert.Equal(KeeseRoom, game.Room.Name);
            Assert.False(RoomsView.DoorIsOpen(game.Room, Direction.Right));
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.DoorUnlock));
            Assert.Contains(game.Sounds.InFrame(game.Frame), request => request.IsPlay(Sound.DoorUnlock));
        }

        [Fact]
        public void LinkCantLeaveRoomSixWhileTheKeeseLive()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(StalfosKeyRoom).WalkOutThrough(Direction.Left).WalkInto(Direction.Right, FramesWalkingIntoIt);

            Assert.Equal(KeeseRoom, game.Room.Name);
        }

        // The Keese are gone from the room the frame after they die, and the shutter opens on the frame after that
        [Fact]
        public void KillingTheLastKeeseOpensRoomSixsShutterWithTheDoorSound()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(StalfosKeyRoom).WalkOutThrough(Direction.Left).WaitForRoomToAppear().KillEveryEnemy();
            Assert.False(RoomsView.DoorIsOpen(game.Room, Direction.Right));

            game.Step();

            Assert.True(RoomsView.DoorIsOpen(game.Room, Direction.Right));
            Assert.Contains(game.Sounds.InFrame(game.Frame), request => request.IsPlay(Sound.DoorUnlock));
        }

        [Fact]
        public void ComingBackIntoRoomSixOnceItIsClearedTheShutterStaysOpen()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(StalfosKeyRoom).WalkOutThrough(Direction.Left).WaitForRoomToAppear().KillEveryEnemy().Step();
            game.WalkOutThrough(Direction.Right);
            int mark = game.Sounds.Mark();

            game.WalkOutThrough(Direction.Left);

            Assert.True(RoomsView.DoorIsOpen(game.Room, Direction.Right));
            Assert.False(game.Sounds.PlayedSince(mark, Sound.DoorUnlock));
        }

        [Fact]
        public void ComingInFromTheTriforceRoomTheBossRoomsShutterShutsBehindLink()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(TriforceRoom).WalkOutThrough(Direction.Left);

            Assert.Equal(BossRoom, game.Room.Name);
            Assert.False(RoomsView.DoorIsOpen(game.Room, Direction.Right));
        }

        [Fact]
        public void KillingAquamentusOpensTheShutterToTheTriforce()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(BossRoom).WaitForRoomToAppear().KillEveryEnemy().Step().WalkOutThrough(Direction.Right);

            Assert.Equal(TriforceRoom, game.Room.Name);
        }

        [Fact]
        public void AShutterInARoomWithNoEnemiesOpensOnTheFirstFrame()
        {
            using TestGame game = TestGame.InRoom("Door,Up,DiamondLockedDoor");
            Assert.False(RoomsView.DoorIsOpen(game.Room, Direction.Up));

            game.Step();

            Assert.True(RoomsView.DoorIsOpen(game.Room, Direction.Up));
            Assert.Contains(game.Sounds.InFrame(game.Frame), request => request.IsPlay(Sound.DoorUnlock));
        }

        // Blade Traps can't be killed, so they don't keep a room's shutters shut, even while they appear
        [Fact]
        public void BladeTrapsDontKeepAShutterShut()
        {
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed,
                new SpecRoom(SpecRoom.DefaultName, ShutterAndBladeTrap));

            game.JumpTo(SpecRoom.DefaultName).Step();

            Assert.True(PrivateReads.IsAppearing(game.Room));
            Assert.True(RoomsView.DoorIsOpen(game.Room, Direction.Up));
        }
    }
}
