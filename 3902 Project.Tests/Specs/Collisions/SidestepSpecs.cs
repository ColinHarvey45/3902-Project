using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // Walking into the corner of a block he only just catches (by half a tile or less), Link steps sideways round it
    // at his walking speed, as in the NES, and then walks on past it. Caught any more squarely, he stays stopped
    public sealed class SidestepSpecs
    {
        private const float WalkSpeed = 3; // pixels per frame
        private const int WalkFrames = 60;

        // A block in the middle of the floor, and Link two tiles away from it, walking towards it
        private const int BlockColumn = 5;
        private const int BlockRow = 3;
        private const float TilesAway = 2;

        // Link starts 40 pixels to one side of the block's row (or column), so his 48-pixel hitbox still overlaps
        // its corner by 16: that is how far he steps sideways, which takes six of his frames (three pixels at a time,
        // then the last one), with no progress forward
        private const float OffToTheSide = 40f / 64; // tiles
        private const int Overlap = 16; // pixels
        private const int FramesSteppingAside = 6;

        // His hitbox has to step aside no more than half a tile (32 pixels) to get past
        private const int MostSidestep = 32; // pixels

        // The way Link walks, and which side of the block he is off to (-1 up or left, 1 down or right)
        public static TheoryData<string, int> Approaches { get; } = new()
        {
            { "Right", -1 }, { "Right", 1 }, { "Left", -1 }, { "Left", 1 },
            { "Up", -1 }, { "Up", 1 }, { "Down", -1 }, { "Down", 1 }
        };

        // How far his hitbox would have to step aside, and whether he does
        public static TheoryData<int, bool> HowFarAside { get; } = new() { { MostSidestep, true }, { MostSidestep + 1, false } };

        [Theory]
        [MemberData(nameof(Approaches))]
        public void LinkStepsRoundACornerHeOnlyJustCatches(string way, int side)
        {
            Direction direction = Enum.Parse<Direction>(way);
            Vector2 forward = direction.ToVector();
            Vector2 sideways = new Vector2(Math.Abs(forward.Y), Math.Abs(forward.X)) * side;
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, .. RoomBuilder.FloorWith('Q', BlockColumn, BlockRow)]);
            Vector2 tile = new Vector2(BlockColumn, BlockRow) - forward * TilesAway + sideways * OffToTheSide;
            Vector2 start = game.PutLinkAt(tile.X, tile.Y).Link.Position;

            game.Hold(CollisionsSetup.KeyFor(direction)).Step(WalkFrames);

            Vector2 expected = sideways * Overlap + forward * WalkSpeed * (WalkFrames - FramesSteppingAside);
            Assert.Equal(start + expected, game.Link.Position);
        }

        [Theory]
        [MemberData(nameof(HowFarAside))]
        public void LinkOnlyStepsAsideHalfATileAtMost(int aside, bool stepsRound)
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, .. RoomBuilder.FloorWith('Q', BlockColumn, BlockRow)]);
            Rectangle block = CollisionsProbe.Tile(BlockColumn, BlockRow);
            game.PutLinkHitboxAt(new Point(block.Left - 2 * block.Width, block.Bottom - aside));

            game.Hold(Keys.Right).Step(WalkFrames);

            if (stepsRound)
                Assert.Equal(block.Bottom, game.LinkHitbox().Top);
            else
                Assert.Equal(block.Left, game.LinkHitbox().Right);
        }

        // Square on, stepping either way round would take more than half a tile, so he stays where he is stopped
        [Fact]
        public void LinkWalkingSquareOnIntoABlockStaysStopped()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, .. RoomBuilder.FloorWith('Q', BlockColumn, BlockRow)]);
            Rectangle block = CollisionsProbe.Tile(BlockColumn, BlockRow);
            game.PutLinkAt(BlockColumn - TilesAway, BlockRow);

            game.Hold(Keys.Right).Step(WalkFrames);

            Assert.Equal(block.Left, game.LinkHitbox().Right);
            Assert.Equal(block.Center.Y, game.LinkHitbox().Center.Y);
        }
    }
}
