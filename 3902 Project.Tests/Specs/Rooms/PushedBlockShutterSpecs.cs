using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Room 8, as in the NES: its shutter to the Old Man stays shut once the Gels are dead, and opens only when the
    // block in the middle has been pushed, which it can't be while the Gels live
    public sealed class PushedBlockShutterSpecs
    {
        // Far longer than Link takes to walk out past the edge of the room through an open doorway
        private const int FramesWalkingIntoIt = 60;

        // Far longer than half a second of pushing and the second the block takes to slide a tile
        private const int MostFramesToPush = 200;

        private const string BlockRoom = "Room08_MovableBlock";
        private const string OldMansRoom = "Room09_OldMan";

        // The floor tile beside room 8's block (P), from which Link pushes it left
        private const float BesideTheBlockColumn = 6;
        private const float BlockRow = 3;

        [Fact]
        public void ComingInFromTheOldMansRoomTheShutterShutsBehindLink()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(OldMansRoom).WalkOutThrough(Direction.Right);

            Assert.Equal(BlockRoom, game.Room.Name);
            Assert.False(RoomsView.DoorIsOpen(game.Room, Direction.Left));
        }

        [Fact]
        public void ClearingTheRoomLeavesTheShutterShutUntilTheBlockIsPushed()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(BlockRoom).WaitForRoomToAppear().KillEveryEnemy().Step(FramesWalkingIntoIt);

            Assert.True(game.Room.IsCleared);
            Assert.False(RoomsView.DoorIsOpen(game.Room, Direction.Left));
        }

        [Fact]
        public void PushingTheBlockOnceTheGelsAreDeadOpensTheShutter()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(BlockRoom).WaitForRoomToAppear().KillEveryEnemy();

            PushTheBlockLeft(game).StepUntil(() => RoomsView.DoorIsOpen(game.Room, Direction.Left), MostFramesToPush);

            Assert.True(game.Room.Blocks.OfType<IPushableBlock>().Single().HasMoved);
            Assert.True(game.Sounds.Played(Sound.Secret));
            Assert.Contains(game.Sounds.InFrame(game.Frame), request => request.IsPlay(Sound.DoorUnlock));
        }

        [Fact]
        public void TheBlockWontMoveWhileTheGelsLive()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(BlockRoom).WaitForRoomToAppear();

            PushTheBlockLeft(game).Step(MostFramesToPush);

            Assert.False(game.Room.Blocks.OfType<IPushableBlock>().Single().HasMoved);
            Assert.False(RoomsView.DoorIsOpen(game.Room, Direction.Left));
        }

        [Fact]
        public void OnceTheBlockIsPushedLinkGoesToTheOldManAndBackThroughTheOpenShutter()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(BlockRoom).WaitForRoomToAppear().KillEveryEnemy();
            PushTheBlockLeft(game).StepUntil(() => RoomsView.DoorIsOpen(game.Room, Direction.Left), MostFramesToPush);

            game.ReleaseAll().WalkOutThrough(Direction.Left);
            Assert.Equal(OldMansRoom, game.Room.Name);

            game.WalkOutThrough(Direction.Right);
            Assert.True(RoomsView.DoorIsOpen(game.Room, Direction.Left));
        }

        private static TestGame PushTheBlockLeft(TestGame game)
        {
            return game.PutLinkAt(BesideTheBlockColumn, BlockRow).Face(Direction.Left).Hold(Keys.Left);
        }
    }
}
