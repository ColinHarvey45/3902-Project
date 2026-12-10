using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Room 15, as in the NES: the stairs are walled in by a diamond of blocks, and only the leftmost can be pushed,
    // and only up, which opens the way to them. The Blade Traps don't count as enemies, so it can be pushed at once
    public sealed class StairsBlockSpecs
    {
        private const string BladeTrapRoom = "Room15_BladeTraps";
        private const string BowPassage = "Room16_BowPassage";

        // Floor tiles: below the block, and left of it
        private const float BelowTheBlockColumn = 4, BelowTheBlockRow = 4;
        private const float LeftOfTheBlockColumn = 3, LeftOfTheBlockRow = 3;

        // Long enough to push a block for half a second and follow it as it slides, or to walk a few tiles
        private const int MostFramesToPush = 200;
        private const int MostFramesToWalk = 60;

        [Fact]
        public void PushingTheLeftmostBlockUpOpensTheWayToTheStairs()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(BladeTrapRoom).WaitForRoomToAppear().PutLinkAt(BelowTheBlockColumn, BelowTheBlockRow);

            game.Hold(Keys.Up).StepUntil(() => PushableBlock(game).HasMoved, MostFramesToPush).ReleaseAll();
            game.Hold(Keys.Right).StepUntil(() => game.Room.Name == BowPassage, MostFramesToWalk);

            Assert.True(game.Sounds.Played(Sound.Secret));
        }

        [Fact]
        public void TheBlockOnlyGoesUp()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(BladeTrapRoom).WaitForRoomToAppear().PutLinkAt(LeftOfTheBlockColumn, LeftOfTheBlockRow);

            game.Hold(Keys.Right).Step(MostFramesToPush);

            Assert.False(PushableBlock(game).HasMoved);
        }

        private static IPushableBlock PushableBlock(TestGame game)
        {
            return game.Room.Blocks.OfType<IPushableBlock>().Single();
        }
    }
}
