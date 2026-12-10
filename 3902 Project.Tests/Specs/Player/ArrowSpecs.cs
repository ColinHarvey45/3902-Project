using Audio;
using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // 1 fires an arrow from Link's middle the way he faces, at 200 pixels a second, until it hits a wall, a block or
    // an enemy; another can only be fired half a second later. Link has picked up the bow (see PlayerKit)
    public sealed class ArrowSpecs
    {
        private const float LinkColumn = 5;
        private const float LinkRow = 3;

        // Half a second: the next arrow can be fired in the 30th frame after the one the last was fired in
        private const int CooldownFrames = 30;

        private const int FlightFrames = 30;

        // 16 x 5 sheet pixels, lying the way it flies
        private const int ArrowLength = 64; // pixels
        private const int ArrowThickness = 20; // pixels

        // Where the arrow's hitbox is from Link's top-left corner 30 frames after it was fired: its middle is 100 pixels
        // from his, give or take a hair of rounding, and its corner is rounded towards zero, so 99 to 101
        public static TheoryData<string, int, int> ArrowAfterHalfASecond { get; } = new()
        {
            { "Up", 22, -100 }, { "Down", 22, 99 }, { "Left", -101, 22 }, { "Right", 99, 22 }
        };

        [Theory]
        [MemberData(nameof(ArrowAfterHalfASecond))]
        public void TheArrowFliesStraightFromLinksMiddleTheWayHeFaces(string facing, int fromLinkX, int fromLinkY)
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Way(facing));

            game.Press(Keys.D1).Step(FlightFrames - 2);

            Point corner = game.Link.Position.ToPoint() + new Point(fromLinkX, fromLinkY);
            Assert.Equal(new Rectangle(corner, ArrowSize(Way(facing))), game.BoxOf("Arrow"));
        }

        // Pressed again 29 frames after the first, nothing happens, not even later
        [Fact]
        public void AnArrowCanNotBeFiredAFrameBeforeHalfASecondHasPassed()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);
            int mark = game.Sounds.Mark();

            game.Press(Keys.D1).Step(CooldownFrames - 3).Press(Keys.D1);
            Assert.Equal(1, game.CountFlying("Arrow"));

            game.Step(CooldownFrames);
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.ArrowBoomerang));
        }

        [Fact]
        public void AnotherArrowCanBeFiredHalfASecondAfterTheLast()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);
            int mark = game.Sounds.Mark();

            game.Press(Keys.D1).Step(CooldownFrames - 2).Press(Keys.D1);

            Assert.Equal(2, game.CountFlying("Arrow"));
            Assert.Equal(2, game.Sounds.CountPlayedSince(mark, Sound.ArrowBoomerang));
        }

        // The wait is Link's, whichever key fires the arrow
        [Fact]
        public void TheBKeyWaitsForTheSameHalfSecond()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Equip(SecondaryItem.Arrow);

            game.Press(Keys.D1).Press(Keys.B).Press(Keys.X);

            Assert.Equal(1, game.CountFlying("Arrow"));
        }

        // Fired up from the second row, its hitbox reaches the wall in the 20th frame, and it is gone
        [Fact]
        public void TheArrowIsUsedUpWhenItHitsTheWall()
        {
            const float SecondRow = 1;
            const int FramesToTheWall = 20;
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, SecondRow).Face(Direction.Up);

            game.Press(Keys.D1).Step(FramesToTheWall - 3);
            Assert.Equal(1, game.CountFlying("Arrow"));

            game.Step();
            Assert.Equal(0, game.CountFlying("Arrow"));
        }

        [Fact]
        public void LinkKeepsWalkingWhileHeFiresAnArrow()
        {
            const int WalkFrames = 6;
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            Vector2 start = game.PutLinkAt(LinkColumn, LinkRow).Link.Position;

            game.Hold(Keys.D).Step(WalkFrames - 1).Hold(Keys.D1).Step();

            Assert.Equal("Walking", game.LinkState);
            Assert.Equal(1, game.CountFlying("Arrow"));
            Assert.Equal(start + Unit(Direction.Right) * GameSettings.LinkWalkSpeed * WalkFrames, game.Link.Position);
        }

        // The item key's command runs before the move key's, so the arrow goes the way he faced before he turned
        [Fact]
        public void AnArrowFiredAsLinkTurnsFliesTheWayHeFacedBefore()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Down);

            game.Hold(Keys.D, Keys.D1).Step();

            Assert.Equal(Direction.Right, game.Facing);
            Assert.Equal(ArrowSize(Direction.Down), game.BoxOf("Arrow").Size);
            Assert.True(game.BoxOf("Arrow").Center.Y > game.LinkBox().Center.Y);
        }

        // Standing against the wall, the arrow starts in it; it still makes its sound
        [Fact]
        public void AnArrowFiredIntoTheWallLinkIsAgainstIsGoneAtOnce()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            int mark = game.Sounds.Mark();

            game.Face(Direction.Down).Hold(Keys.D1).Step();

            Assert.Equal(0, game.CountFlying("Arrow"));
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.ArrowBoomerang));
        }

        // In a corridor of blocks, so the Stalfos can't wander out of the way
        [Fact]
        public void AnArrowKillsTheFirstStalfosInItsWayAndIsUsedUp()
        {
            const int FlightTime = 90; // frames
            const float CorridorStart = 1;
            using TestGame game = PlayerKit.InClosedRoomWithKit(
                [.. PlayerKit.Corridor, "Enemy,Stalfos,5,3", "Enemy,Stalfos,9,3"]);
            game.PutLinkAt(CorridorStart, LinkRow).Face(Direction.Right);

            game.Press(Keys.D1).Step(FlightTime);

            Assert.Equal(["Stalfos"], game.EnemiesLeft());
            Assert.Equal(0, game.CountFlying("Arrow"));
        }

        private static Point ArrowSize(Direction flying) => flying is Direction.Up or Direction.Down
            ? new Point(ArrowThickness, ArrowLength)
            : new Point(ArrowLength, ArrowThickness);
    }
}
