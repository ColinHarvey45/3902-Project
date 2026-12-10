using Audio;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.Audio
{
    // The background music starts with the game, stops for the game over and win screens, and is asked for again
    // whenever the level starts again (it only starts from the beginning if it had stopped)
    public sealed class MusicSpecs
    {
        private const string PlayMusic = nameof(AudioManager.PlayMusic);
        private const string StopMusic = nameof(AudioManager.StopMusic);
        private const int TenSeconds = 600; // frames

        public static TheoryData<string> PlayingScreens { get; } = new() { Playing, Paused, ItemSelection, RoomTransition };

        // Asked for as the game is set up, before the first frame
        [Fact]
        public void TheMusicStartsWithTheGame()
        {
            using TestGame game = TestGame.Start();

            Assert.Equal(1, game.Sounds.CountRequests(PlayMusic));
            Assert.All(game.Sounds.Requests, request => Assert.Equal(0, request.Frame));
        }

        // The music isn't asked for again or stopped while the game is being played, paused or scrolled
        [Theory]
        [MemberData(nameof(PlayingScreens))]
        public void TheMusicCarriesOnThroughTheOtherScreens(string screen)
        {
            using TestGame game = TestGame.Start();

            game.IntoState(screen).Step(TenSeconds);

            Assert.Equal(1, game.Sounds.CountRequests(PlayMusic));
            Assert.Equal(0, game.Sounds.CountRequests(StopMusic));
        }

        [Fact]
        public void RAsksForTheMusicAgain()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.R);

            Assert.Equal(2, game.Sounds.CountRequests(PlayMusic));
        }

        [Fact]
        public void PlayingAgainAfterTheGameIsOverStartsTheMusicAgain()
        {
            using TestGame game = TestGame.Start();

            game.LoseLastHeart().Press(Keys.Enter);

            Assert.Equal(2, game.Sounds.CountRequests(PlayMusic));
            Assert.Equal(1, game.Sounds.CountRequests(StopMusic));
        }

        [Fact]
        public void PlayingAgainAfterWinningStartsTheMusicAgain()
        {
            using TestGame game = TestGame.Start();

            game.PickUpTriforce().Press(Keys.Enter);

            Assert.Equal(2, game.Sounds.CountRequests(PlayMusic));
            Assert.Equal(1, game.Sounds.CountRequests(StopMusic));
        }
    }
}
