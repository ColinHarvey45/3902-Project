using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Player
{
    // The boomerang comes back to wherever Link has got to; the magic one flies right across the room before it does
    public sealed class BoomerangReturnSpecs
    {
        private const float LeftEnd = 0;
        private const float MiddleRow = 3;
        private const float SecondRow = 1;

        private const int FramesOut = 90; // (see BoomerangSpecs)
        private const int AFewSeconds = 600; // frames

        // It is caught once its middle is within 8 pixels of his; the frame before, it was up to a step further away
        private const float CatchDistance = 8; // pixels
        private const float BoomerangStep = 250 / 60f; // pixels a frame (250 a second)

        [Fact]
        public void TheBoomerangFliesBackToWhereLinkHasWalkedTo()
        {
            const int WalkFrames = 90;
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LeftEnd, SecondRow).Face(Direction.Right).Press(Keys.D2);
            Vector2 thrownFrom = game.Link.Position;

            game.Hold(Keys.S).Step(WalkFrames).Release(Keys.S);
            Vector2 lastSeen = LastSeenBeforeItIsCaught(game);

            Vector2 linksMiddle = game.Link.Position + new Vector2(RoomLayout.TileSize / 2);
            Assert.True(Vector2.Distance(lastSeen, linksMiddle) < CatchDistance + BoomerangStep);
            Assert.True(game.Link.Position.Y - thrownFrom.Y > RoomLayout.TileSize);
        }

        // The magic boomerang is still flying out after the plain one would have turned back
        [Fact]
        public void TheMagicBoomerangFliesOnPastASecondAndAHalf()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.GiveMagicBoomerang().PutLinkAt(LeftEnd, MiddleRow).Face(Direction.Right);

            game.Press(Keys.D2).Step(FramesOut - 2);
            int furthestForAPlainOne = game.BoxOf("Boomerang").X;

            Assert.True(game.Step().BoxOf("Boomerang").X > furthestForAPlainOne);
        }

        // ...right across to the far wall, a few pixels into which it turns back, in its 174th frame
        [Fact]
        public void TheMagicBoomerangFliesRightAcrossTheRoomToTheFarWall()
        {
            const int FramesToTheWall = 174;
            const int IntoTheWall = 5; // pixels
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.GiveMagicBoomerang().PutLinkAt(LeftEnd, MiddleRow).Face(Direction.Right);

            game.Press(Keys.D2).Step(FramesToTheWall - 2);
            int atTheWall = game.BoxOf("Boomerang").Right;

            Assert.Equal(RoomLayout.FloorBounds.Right + IntoTheWall, atTheWall);
            Assert.True(game.Step().BoxOf("Boomerang").Right < atTheWall);
        }

        [Fact]
        public void TheMagicBoomerangSoundsLikeThePlainOne()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            int mark = game.GiveMagicBoomerang().Sounds.Mark();

            game.Press(Keys.D2);

            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.ArrowBoomerang));
            Assert.Equal(1, game.CountFlying("Boomerang"));
        }

        // The middle of the boomerang in the last frame before Link caught it
        private static Vector2 LastSeenBeforeItIsCaught(TestGame game)
        {
            Vector2 lastSeen = Vector2.Zero;
            for (int frames = 0; game.CountFlying("Boomerang") > 0 && frames < AFewSeconds; frames++)
            {
                lastSeen = game.BoxOf("Boomerang").Center.ToVector2();
                game.Step();
            }

            Assert.Equal(0, game.CountFlying("Boomerang"));
            return lastSeen;
        }
    }
}
