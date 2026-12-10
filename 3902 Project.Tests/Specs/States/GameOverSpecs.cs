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
    // Link running out of hearts ends the game: the music stops, Link's death sound plays, and only Enter (or the
    // keys that work everywhere) does anything, starting the level again from the beginning
    public sealed class GameOverSpecs
    {
        private const int TenSeconds = 600; // frames
        private const int TwoSeconds = 120; // frames
        private const int HeldFrames = 10;
        private const int GameStartHearts = 3;
        private const string StalfosRoom = "Room03_StalfosEast";

        // The game is over by the end of the frame his last heart goes
        [Fact]
        public void LosingTheLastHeartEndsTheGameAtOnce()
        {
            using TestGame game = TestGame.Start();

            game.SetHearts(1).Hold(Keys.E).Step();

            Assert.Equal(GameOver, game.State);
            Assert.Equal(0, game.Link.Health);
        }

        [Fact]
        public void LosingAHeartWithMoreLeftDoesNotEndTheGame()
        {
            using TestGame game = TestGame.Start();

            game.SetHearts(2).Press(Keys.E);

            Assert.Equal(Playing, game.State);
        }

        [Fact]
        public void TheMusicStopsAndLinksDeathSoundPlays()
        {
            using TestGame game = TestGame.Start();

            game.LoseLastHeart();

            Assert.Equal(1, game.Sounds.CountRequests(nameof(AudioManager.StopMusic)));
            Assert.Equal(1, game.Sounds.CountPlayed(Sound.LinkDie));
        }

        [Fact]
        public void TheGameStaysOverUntilEnterIsPressed()
        {
            using TestGame game = TestGame.Start();

            game.LoseLastHeart().Step(TenSeconds);

            Assert.Equal(GameOver, game.State);
        }

        [Fact]
        public void EnterStartsTheLevelAgainFromTheEntrance()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(StalfosRoom).WaitForRoomToAppear().LoseLastHeart();

            game.Press(Keys.Enter);

            Assert.Equal(Playing, game.State);
            Assert.Equal(Entrance, game.Room.Name);
            Assert.Equal(RoomLayout.EntryPosition(Direction.Down), game.Link.Position);
            Assert.Equal(GameStartHearts, game.Link.Health);
        }

        // Enter already down as Link dies doesn't start the level again until it is let go and pressed
        [Fact]
        public void EnterAlreadyHeldWhenLinkDiesDoesNotRestart()
        {
            using TestGame game = TestGame.Start();

            game.SetHearts(1).Hold(Keys.Enter, Keys.E).Step(HeldFrames);
            Assert.Equal(GameOver, game.State);

            game.ReleaseAll().Step().Press(Keys.Enter);
            Assert.Equal(Playing, game.State);
        }

        [Fact]
        public void LinksKeysPauseAndTheInventoryDoNothingWhenTheGameIsOver()
        {
            using TestGame game = TestGame.Start();
            game.LoseLastHeart();
            Vector2 start = game.Link.Position;
            int mark = game.Sounds.Mark();

            game.Press(Keys.Z).Press(Keys.Space).Press(Keys.F).Press(Keys.P).Hold(Keys.Up).Step(HeldFrames);

            Assert.Equal(GameOver, game.State);
            Assert.Equal(Entrance, game.Room.Name);
            Assert.Equal(start, game.Link.Position);
            Assert.False(game.Sounds.PlayedSince(mark, Sound.SwordSlash));
        }

        [Fact]
        public void NothingInTheRoomMovesWhenTheGameIsOver()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(StalfosRoom).WaitForRoomToAppear().LoseLastHeart();
            string before = game.Scene();

            game.Step(TwoSeconds);

            Assert.Equal(before, game.Scene());
        }
    }
}
