using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Player
{
    // What stops an arrow: a wall, even one Link is standing against, or the first enemy in its way, which it hurts
    public sealed class ArrowHitSpecs
    {
        private const float LinkColumn = 5;
        private const float LinkRow = 3;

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
    }
}
