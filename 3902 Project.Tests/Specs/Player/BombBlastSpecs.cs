using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // Link's own bomb hurts him if he is still in the blast when it goes off (the instructor asked for this; in the
    // NES it doesn't), so he has to get clear of it
    public sealed class BombBlastSpecs
    {
        private const float LinkColumn = 5;
        private const float LinkRow = 3;
        private const int StartingHearts = 3;

        // Knocked back the opposite way to how he faces, whatever hurt him
        private const int Knockback = 4; // pixels

        private const int FuseFrames = 60; // (see BombSpecs)
        private const int SmokeFrames = 18;

        [Fact]
        public void LinkStandingByHisBombIsHurtWhenItGoesOff()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            Vector2 start = game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Right).Link.Position;
            int mark = game.Sounds.Mark();

            game.Press(Keys.D3).Step(FuseFrames - 2);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.LinkHurt));
            Assert.Equal(start - Unit(Direction.Right) * Knockback, game.Link.Position);
        }

        // The blast goes on for the 18 frames the smoke lasts, but he is flashing from the first hit by then
        [Fact]
        public void TheBlastOnlyHurtsLinkOnce()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Right);

            game.Press(Keys.D3).Step(FuseFrames + SmokeFrames);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
        }

        // Half a second's walk takes him well clear of it
        [Fact]
        public void LinkWhoWalksAwayFromHisBombIsNotHurt()
        {
            const int WalkFrames = 30;
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Right);

            game.Press(Keys.D3).Hold(Keys.A).Step(WalkFrames).Release(Keys.A).Step(FuseFrames);

            Assert.Equal(StartingHearts, game.Link.Health);
            Assert.Equal("Healthy", game.LinkHealth());
        }

        // A bomb dropped facing a wall lands in the wall, and its blast still reaches him
        [Fact]
        public void ABombDroppedIntoAWallStillHurtsLink()
        {
            const float TopRow = 0;
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, TopRow).Face(Direction.Up);

            game.Press(Keys.D3).Step(FuseFrames - 2);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
        }

        // A tile back from it as it goes off, he is clear; walking into the smoke while it lasts hurts him
        [Fact]
        public void WalkingIntoTheSmokeHurtsLink()
        {
            const float ATileBack = 1;
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Right).Press(Keys.D3);
            game.PutLinkAt(LinkColumn - ATileBack, LinkRow).Step(FuseFrames - 2);
            Assert.Equal(StartingHearts, game.Link.Health);

            game.Hold(Keys.D).Step(SmokeFrames - 1);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
        }
    }
}
