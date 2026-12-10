using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // A pushable block slides one tile once Link has pushed it for half a second without stopping, at a pixel a frame,
    // with the secret sound when it stops; Link walks along behind it while he keeps pushing. It moves only once
    public sealed class PushableBlockSpecs
    {
        // Counted from the frame before Link starts pushing: it starts sliding on the 30th frame of pushing, and moves
        // its first pixel on the next, so it has slid its whole tile (64 pixels) on the 94th
        private const int FramesToPush = 30;
        private const int SlideFrames = 64;
        private const int TileSize = 64; // pixels
        private const int LongPush = 150; // frames: far more than it takes

        private const int Column = 5;
        private const int Row = 3;

        // A pushable block in the middle of the floor
        private static readonly string[] OneBlock = [.. CollisionsRooms.WalledIn, .. RoomBuilder.FloorWith('P', Column, Row)];

        [Fact]
        public void ItSlidesAPixelAFrameOnceLinkHasPushedForHalfASecond()
        {
            using TestGame game = TestGame.InRoom(OneBlock);
            Rectangle start = game.ReadyToPush(Direction.Right).PushableBlockBox();
            int before = game.Frame;

            game.Hold(Keys.Right).Step(FramesToPush);
            Assert.Equal(start, game.PushableBlockBox());

            game.Step();
            Assert.Equal(start.X + 1, game.PushableBlockBox().X);

            game.Step(SlideFrames - 1);
            Assert.Equal(start.X + TileSize, game.PushableBlockBox().X);
            Assert.Contains(Sound.Secret, game.SoundsInFrame(before + FramesToPush + SlideFrames));
            Assert.EndsWith("moved=True", game.PushableBlockLine());
        }

        [Fact]
        public void LinkWalksAlongBehindItWhileHeKeepsPushing()
        {
            using TestGame game = TestGame.InRoom(OneBlock);
            Rectangle link = game.ReadyToPush(Direction.Right).LinkHitbox();

            game.Hold(Keys.Right).Step(FramesToPush + SlideFrames);

            Assert.Equal(game.PushableBlockBox().Left, game.LinkHitbox().Right);
            Assert.Equal(link.X + TileSize, game.LinkHitbox().X);
        }

        // Once it has started, it slides the whole tile whether Link keeps pushing or not
        [Fact]
        public void ItKeepsSlidingIfLinkLetsGo()
        {
            // He lets go part way through the slide
            const int PushingFrames = FramesToPush + SlideFrames / 2;
            using TestGame game = TestGame.InRoom(OneBlock);
            Rectangle start = game.ReadyToPush(Direction.Right).PushableBlockBox();

            game.Hold(Keys.Right).Step(PushingFrames).Release(Keys.Right);
            float linkStoppedAt = game.Link.Position.X;
            game.Step(SlideFrames);

            Assert.Equal(start.X + TileSize, game.PushableBlockBox().X);
            Assert.Equal(linkStoppedAt, game.Link.Position.X);
        }

        [Fact]
        public void ItOnlyMovesOnce()
        {
            using TestGame game = TestGame.InRoom(OneBlock);
            Rectangle start = game.ReadyToPush(Direction.Right).PushableBlockBox();
            game.Hold(Keys.Right).Step(FramesToPush + SlideFrames);
            Rectangle moved = game.PushableBlockBox();

            game.Step(LongPush);

            Assert.Equal(start.X + TileSize, moved.X);
            Assert.Equal(moved, game.PushableBlockBox());
            Assert.Equal(1, game.Sounds.CountPlayed(Sound.Secret));
        }

        // A frame without a push starts the half second again
        [Fact]
        public void LinkHasToPushWithoutStopping()
        {
            using TestGame game = TestGame.InRoom(OneBlock);
            Rectangle start = game.ReadyToPush(Direction.Right).PushableBlockBox();

            game.Hold(Keys.Right).Step(FramesToPush - 1).Release(Keys.Right).Step();
            game.Hold(Keys.Right).Step(FramesToPush);
            Assert.Equal(start, game.PushableBlockBox());

            game.Step();
            Assert.Equal(start.X + 1, game.PushableBlockBox().X);
        }
    }
}
