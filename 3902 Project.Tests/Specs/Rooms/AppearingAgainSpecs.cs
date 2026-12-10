using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.Rooms
{
    // The puffs of smoke play every time Link comes into a room where enemies still live, however he comes in, but
    // only once he is in (not while the screen scrolls); a room he has cleared has nothing left to appear
    public sealed class AppearingAgainSpecs
    {
        private const int PuffFrames = 30; // half a second
        private const int FramesPartWay = 10;

        // Far longer than the burst of light a dying enemy leaves
        private const int BurstFrames = 30;

        // Far longer than Link takes to walk out past the edge of the room through an open doorway
        private const int FramesWalkingIntoIt = 60;

        private const string Entrance = "Room01_Entrance";
        private const string KeeseRoom = "Room02_KeeseWest";
        private const string StalfosRoom = "Room03_StalfosEast";

        [Fact]
        public void ComingBackWhileItsEnemiesLiveTheyAppearFromSmokeAgain()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(StalfosRoom).WaitForRoomToAppear().JumpTo(Entrance);

            Assert.Equal(PuffFrames, FramesToAppear(game.JumpTo(StalfosRoom)));
        }

        [Fact]
        public void LeavingBeforeTheSmokeClearsStartsItAgainNextTime()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(StalfosRoom).Step(FramesPartWay).JumpTo(Entrance);

            Assert.Equal(PuffFrames, FramesToAppear(game.JumpTo(StalfosRoom)));
        }

        [Fact]
        public void AClearedRoomHasNothingLeftToAppear()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(KeeseRoom).WaitForRoomToAppear().KillEveryEnemy().Step(BurstFrames).JumpTo(Entrance);

            game.JumpTo(KeeseRoom);

            Assert.False(PrivateReads.IsAppearing(game.Room));
            Assert.True(game.Room.IsCleared);
        }

        [Fact]
        public void WalkingInTheSmokeStartsOnlyOnceTheScreenHasScrolled()
        {
            using TestGame game = TestGame.Start();

            game.PutLinkInDoorway(Direction.Right).Hold(Keys.Right)
                .StepUntil(() => game.State == "RoomTransition", FramesWalkingIntoIt).ReleaseAll();
            Assert.False(PrivateReads.IsAppearing(game.RoomNamed(StalfosRoom)));

            game.StepUntil(() => game.State == "Playing", FramesWalkingIntoIt);
            Assert.Equal(PuffFrames, FramesToAppear(game));
        }

        private static int FramesToAppear(TestGame game)
        {
            int start = game.Frame;
            return game.WaitForRoomToAppear().Frame - start;
        }
    }
}
