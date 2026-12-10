using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.States
{
    // Space stops everything where it is, with PAUSED over the room, until Space is pressed again
    public sealed class PausedSpecs
    {
        private const int TwoSeconds = 120; // frames
        private const int OneSecond = 60; // frames
        private const int HeldFrames = 10;
        private const int GameStartHearts = 3;

        // Five Stalfos who never stand still for long
        private const string StalfosRoom = "Room03_StalfosEast";

        [Fact]
        public void SpacePausesTheGame()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.Space);

            Assert.Equal(Paused, game.State);
        }

        [Fact]
        public void SpaceAgainCarriesOnPlaying()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.Space).Press(Keys.Space);

            Assert.Equal(Playing, game.State);
        }

        [Fact]
        public void HoldingSpacePausesOnceRatherThanFlickering()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.Space).Step(HeldFrames);

            Assert.Equal(Paused, game.State);
        }

        // Space still down from the press that carried on doesn't pause the game again straight away
        [Fact]
        public void SpaceStillHeldAfterCarryingOnDoesNotPauseAgain()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.Space).Hold(Keys.Space).Step(HeldFrames);

            Assert.Equal(Playing, game.State);
        }

        [Fact]
        public void NothingInTheRoomMovesWhilePaused()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(StalfosRoom).WaitForRoomToAppear().Press(Keys.Space);
            string before = game.Scene();

            game.Step(TwoSeconds);

            Assert.Equal(before, game.Scene());
        }

        // The other side of the spec above: without the pause the Stalfos do move in that time
        [Fact]
        public void TheSameRoomMovesWhenNotPaused()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(StalfosRoom).WaitForRoomToAppear();
            string before = game.Scene();

            game.Step(TwoSeconds);

            Assert.NotEqual(before, game.Scene());
        }

        [Fact]
        public void LinksKeysDoNothingWhilePaused()
        {
            using TestGame game = TestGame.Start();
            game.Press(Keys.Space);
            Vector2 start = game.Link.Position;
            int mark = game.Sounds.Mark();

            game.Hold(Keys.Right).Step(HeldFrames).ReleaseAll().Press(Keys.Z).Press(Keys.E);

            Assert.Equal(start, game.Link.Position);
            Assert.Equal("Standing", game.LinkState);
            Assert.False(game.Sounds.PlayedSince(mark, Sound.SwordSlash));
            Assert.Equal(GameStartHearts, game.Link.Health);
        }

        [Fact]
        public void TheRoomKeysAndTheInventoryKeyDoNothingWhilePaused()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.Space).Press(Keys.P).Press(Keys.O).Press(Keys.F);

            Assert.Equal(Paused, game.State);
            Assert.Equal(Entrance, game.Room.Name);
        }

        // Link's flashing after a hit is timed in game time, which stands still while paused
        [Fact]
        public void TheFlashAfterAHitWaitsWhilePaused()
        {
            using TestGame game = TestGame.Start();
            game.Press(Keys.E).Press(Keys.Space).Step(TwoSeconds).Press(Keys.Space);

            Assert.Equal("Damaged", Labels.Of(game.LinkBody.HealthState));

            game.Step(OneSecond);
            Assert.Equal("Healthy", Labels.Of(game.LinkBody.HealthState));
        }
    }
}
