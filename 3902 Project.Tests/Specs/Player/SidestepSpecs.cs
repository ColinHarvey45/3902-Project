using Microsoft.Xna.Framework;
using Player;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // Blocks stop Link, but if he only just catches the corner of one he slides round it, as in the NES, a step's
    // worth (3 pixels) a frame
    public sealed class SidestepSpecs
    {
        // The block he walks into, in the middle of the floor; he starts on the tile before it, maybe a little off line
        private const float BlockColumn = 5;
        private const float BlockRow = 3;
        private const string Block = "Block,SquareBlock,5,3";
        private const string BlockBesideIt = "Block,SquareBlock,6,3";

        private const int WalkFrames = 30;

        // In 30 frames, starting 8 pixels from the block (his hitbox is 8 in from the edge of his tile): two steps up
        // to it, a third that gets 2 pixels in before he is pushed back out and starts sliding, seven more sliding, then
        // 20 past it
        private const int ForwardPastTheBlock = 68; // pixels

        // Half a tile off line, the edge of his hitbox overlaps the block by this much
        private const int SidestepDistance = 24; // pixels

        // Square on, or too far across to slide round, he just stops against it: two steps and 2 pixels
        private const int ForwardToTheBlock = 8; // pixels

        private const float HalfOffLine = 0.5f; // tiles

        // The way he walks, how far off line he is (in tiles, across the way he walks), and the way he slides round
        public static TheoryData<string, float, string> CaughtCorners { get; } = new()
        {
            { "Up", HalfOffLine, "Right" }, { "Up", -HalfOffLine, "Left" },
            { "Down", HalfOffLine, "Right" }, { "Down", -HalfOffLine, "Left" },
            { "Left", HalfOffLine, "Down" }, { "Left", -HalfOffLine, "Up" },
            { "Right", HalfOffLine, "Down" }, { "Right", -HalfOffLine, "Up" }
        };

        public static TheoryData<string, float> BlockedSquarely { get; } = new()
        {
            { "Up", 0 }, { "Down", 0 }, { "Left", 0 }, { "Right", 0 },

            // A quarter of a tile off, he would have to slide 40 pixels round it, more than half a tile
            { "Up", 0.25f }, { "Right", -0.25f }
        };

        [Theory]
        [MemberData(nameof(CaughtCorners))]
        public void CatchingTheCornerOfABlockSlidesLinkRoundIt(string walking, float offLine, string slidesTo)
        {
            using TestGame game = PlayerKit.InClosedRoom(Block);
            Vector2 start = PutLinkBeforeTheBlock(game, Way(walking), offLine);

            game.Hold(MoveKey(Way(walking))).Step(WalkFrames);

            Vector2 forward = Unit(Way(walking)) * ForwardPastTheBlock;
            Vector2 aside = Unit(Way(slidesTo)) * SidestepDistance;
            Assert.Equal(start + forward + aside, game.Link.Position);
        }

        [Theory]
        [MemberData(nameof(BlockedSquarely))]
        public void WalkingSquarelyIntoABlockStopsLinkAgainstIt(string walking, float offLine)
        {
            using TestGame game = PlayerKit.InClosedRoom(Block);
            Vector2 start = PutLinkBeforeTheBlock(game, Way(walking), offLine);

            game.Hold(MoveKey(Way(walking))).Step(WalkFrames);

            Assert.Equal(start + Unit(Way(walking)) * ForwardToTheBlock, game.Link.Position);
            Assert.Equal("Walking", game.LinkState);
        }

        // Half off one block but square on to the pair, there is no corner to slide round
        [Fact]
        public void ABlockBesideTheOneLinkCatchesLeavesNoCornerToSlideRound()
        {
            using TestGame game = PlayerKit.InClosedRoom(Block, BlockBesideIt);
            Vector2 start = PutLinkBeforeTheBlock(game, Direction.Up, HalfOffLine);

            game.Hold(MoveKey(Direction.Up)).Step(WalkFrames);

            Assert.Equal(start + Unit(Direction.Up) * ForwardToTheBlock, game.Link.Position);
        }

        // On the tile before the block, offLine tiles across the way he will walk; returns where he is
        private static Vector2 PutLinkBeforeTheBlock(TestGame game, Direction walking, float offLine)
        {
            Vector2 tile = new Vector2(BlockColumn, BlockRow) - Unit(walking) + Across(walking) * offLine;
            return game.PutLinkAt(tile.X, tile.Y).Link.Position;
        }
    }
}
