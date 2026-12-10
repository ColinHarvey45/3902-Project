using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.States
{
    // Picking up the triforce wins: the fanfare plays with the music stopped, everything stands still, and Enter
    // plays the level again from the beginning
    public sealed class WinSpecs
    {
        private const int TenSeconds = 600; // frames
        private const int HeldFrames = 10;
        private const int GameStartHearts = 3;

        [Fact]
        public void PickingUpTheTriforceWinsTheGameAtOnce()
        {
            using TestGame game = TestGame.Start();

            game.PickUpTriforce();

            Assert.Equal(Win, game.State);
            Assert.True(game.Link.Inventory.HasTriforce);
        }

        [Fact]
        public void TheFanfarePlaysAndTheMusicStops()
        {
            using TestGame game = TestGame.Start();

            game.PickUpTriforce();

            Assert.Equal(1, game.Sounds.CountPlayed(Sound.Fanfare));
            Assert.Equal(1, game.Sounds.CountRequests(nameof(AudioManager.StopMusic)));
        }

        [Fact]
        public void TheGameStaysWonUntilEnterIsPressed()
        {
            using TestGame game = TestGame.Start();

            game.PickUpTriforce().Step(TenSeconds);

            Assert.Equal(Win, game.State);
        }

        [Fact]
        public void EnterPlaysTheLevelAgainFromTheEntranceWithoutTheTriforce()
        {
            using TestGame game = TestGame.Start();
            game.PickUpTriforce();

            game.Press(Keys.Enter);

            Assert.Equal(Playing, game.State);
            Assert.Equal(Entrance, game.Room.Name);
            Assert.Equal(RoomLayout.EntryPosition(Direction.Down), game.Link.Position);
            Assert.Equal(GameStartHearts, game.Link.Health);
            Assert.False(game.Link.Inventory.HasTriforce);
        }

        // The triforce is still in its room after starting again
        [Fact]
        public void PlayingAgainPutsTheTriforceBack()
        {
            using TestGame game = TestGame.Start();

            game.PickUpTriforce().Press(Keys.Enter);

            Assert.Single(game.RoomNamed(TriforceRoom).Items);
        }

        [Fact]
        public void LinksKeysPauseAndTheInventoryDoNothingOnceWon()
        {
            using TestGame game = TestGame.Start();
            game.PickUpTriforce();
            Vector2 start = game.Link.Position;
            string scene = game.Scene();

            game.Press(Keys.Z).Press(Keys.Space).Press(Keys.F).Press(Keys.O).Hold(Keys.Down).Step(HeldFrames);

            Assert.Equal(Win, game.State);
            Assert.Equal(start, game.Link.Position);
            Assert.Equal(scene, game.Scene());
        }
    }
}
