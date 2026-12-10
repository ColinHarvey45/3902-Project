using Audio;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.Audio
{
    // M mutes the music and M again brings it back, whatever the game is doing. Sound effects still play
    public sealed class MuteSpecs
    {
        private const string ToggleMute = nameof(AudioManager.ToggleMute);
        private const int HeldFrames = 10;

        public static TheoryData<string> States { get; } = new(AllStates);

        [Fact]
        public void MMutesTheMusic()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.M);

            Assert.True(AudioManager.Instance.IsMuted);
            Assert.Equal(1, game.Sounds.CountRequests(ToggleMute));
        }

        [Fact]
        public void MAgainBringsTheMusicBack()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.M).Press(Keys.M);

            Assert.False(AudioManager.Instance.IsMuted);
        }

        [Fact]
        public void HoldingMMutesOnce()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.M).Step(HeldFrames);

            Assert.Equal(1, game.Sounds.CountRequests(ToggleMute));
        }

        // Without changing the state
        [Theory]
        [MemberData(nameof(States))]
        public void MWorksInEveryState(string state)
        {
            using TestGame game = TestGame.Start();
            game.IntoState(state);

            game.Hold(Keys.M).Step();

            Assert.True(AudioManager.Instance.IsMuted);
            Assert.Equal(state, game.State);
        }

        // The sword's sound is still asked for, and nothing more is muted or stopped
        [Fact]
        public void SoundEffectsStillPlayWhileMuted()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.M).Press(Keys.Z);

            Assert.True(game.Sounds.Played(Sound.SwordSlash));
            Assert.Equal(0, game.Sounds.CountRequests(nameof(AudioManager.StopMusic)));
        }

        // Starting the level again leaves the music muted
        [Fact]
        public void TheMusicStaysMutedAfterR()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.M).Press(Keys.R);

            Assert.True(AudioManager.Instance.IsMuted);
            Assert.Equal(1, game.Sounds.CountRequests(ToggleMute));
        }
    }
}
