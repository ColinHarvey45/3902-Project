using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // 2 throws the boomerang from Link's middle the way he faces, at 250 pixels a second. It flies out for a second
    // and a half (or until it hits something), then flies back to wherever he is, and he catches it; he can't throw
    // another until then. Link has picked up the boomerang (see PlayerKit)
    public sealed class BoomerangSpecs
    {
        private const float LinkColumn = 5;
        private const float LinkRow = 3;

        // At the left end of the floor's middle row, facing right, with the whole floor to throw across
        private const float LeftEnd = 0;

        private const int FlightFrames = 30;

        // It turns back after a second and a half: it is furthest out in its 90th frame, counting the one it was
        // thrown in
        private const int FramesOut = 90;

        // 8 x 8 sheet pixels, centred on the middle of the boomerang
        private const int BoomerangSize = 32; // pixels

        // Where the boomerang's hitbox is from Link's top-left corner 30 frames after he threw it: its middle is 125
        // pixels from his. Its corner is rounded towards zero, so flying up or left it is a pixel further
        public static TheoryData<string, int, int> BoomerangAfterHalfASecond { get; } = new()
        {
            { "Up", 16, -110 }, { "Down", 16, 141 }, { "Left", -110, 16 }, { "Right", 141, 16 }
        };

        [Theory]
        [MemberData(nameof(BoomerangAfterHalfASecond))]
        public void TheBoomerangFliesOutFromLinksMiddleTheWayHeFaces(string facing, int fromLinkX, int fromLinkY)
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Way(facing));

            game.Press(Keys.D2).Step(FlightFrames - 2);

            Point corner = game.Link.Position.ToPoint() + new Point(fromLinkX, fromLinkY);
            Assert.Equal(new Rectangle(corner, new Point(BoomerangSize)), game.BoxOf("Boomerang"));
        }

        [Fact]
        public void TheBoomerangTurnsBackAfterASecondAndAHalf()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LeftEnd, LinkRow).Face(Direction.Right);

            game.Press(Keys.D2).Step(FramesOut - 3);
            int beforeTheTurn = game.BoxOf("Boomerang").X;
            int furthest = game.Step().BoxOf("Boomerang").X;
            int afterTheTurn = game.Step().BoxOf("Boomerang").X;

            Assert.True(furthest > beforeTheTurn);
            Assert.True(afterTheTurn < furthest);
        }

        // Standing still, he catches it in its 180th frame (three seconds), counting the one it was thrown in
        [Fact]
        public void LinkCatchesTheBoomerangWhenItComesBack()
        {
            const int FramesToCatch = 180;
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LeftEnd, LinkRow).Face(Direction.Right);

            game.Press(Keys.D2).Step(FramesToCatch - 3);
            Assert.Equal(1, game.CountFlying("Boomerang"));

            game.Step();
            Assert.Empty(game.Flying());
        }

        [Fact]
        public void OnlyOneBoomerangCanBeOutAtATime()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);
            int mark = game.Sounds.Mark();

            game.Press(Keys.D2).Press(Keys.D2).Press(Keys.NumPad2);

            Assert.Equal(1, game.CountFlying("Boomerang"));
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.ArrowBoomerang));
        }

        [Fact]
        public void LinkCanThrowTheBoomerangAgainOnceHeHasCaughtIt()
        {
            const int AFewSeconds = 600; // frames
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Press(Keys.D2);

            game.StepUntil(() => game.CountFlying("Boomerang") == 0, AFewSeconds).Press(Keys.D2);

            Assert.Equal(1, game.CountFlying("Boomerang"));
        }

        // Thrown at the wall from a tile away, it bounces off it and is back in his hand in its 40th frame
        [Fact]
        public void TheBoomerangTurnsBackWhenItHitsAWall()
        {
            const float NextToTheRightWall = 10;
            const int FramesToCatch = 40;
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(NextToTheRightWall, LinkRow).Face(Direction.Right);

            game.Press(Keys.D2).Step(FramesToCatch - 3);
            Assert.Equal(1, game.CountFlying("Boomerang"));

            game.Step();
            Assert.Empty(game.Flying());
        }

        // Nothing fired in one room follows Link into the next
        [Fact]
        public void LeavingTheRoomTakesTheBoomerangAwaySoLinkCanThrowAnother()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Press(Keys.D2);

            game.JumpTo("Room01_Entrance");
            Assert.Empty(game.Flying());

            game.Press(Keys.D2);
            Assert.Equal(1, game.CountFlying("Boomerang"));
        }
    }
}
