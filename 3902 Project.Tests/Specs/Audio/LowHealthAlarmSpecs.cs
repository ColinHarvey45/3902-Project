using System.Linq;
using Audio;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.Audio
{
    // As in the NES, the low-health alarm (faster, higher music and a warning beep) is on while Link is down to his
    // last heart, but only while the game is being played or is scrolling between rooms, not on the other screens.
    // The game asks for it on or off once every frame, after the state has had its update
    public sealed class LowHealthAlarmSpecs
    {
        private const string SetLowHealthAlarm = nameof(AudioManager.SetLowHealthAlarm);
        private const int OneHeart = 1;
        private const int HeldFrames = 10;

        // How many hearts Link has, and whether the alarm is on
        public static TheoryData<int, bool> Hearts { get; } = new()
        {
            { 1, true }, { 2, false }, { 3, false }, { 6, false }
        };

        // With one heart left: each state, and whether the alarm is on in it
        public static TheoryData<string, bool> States { get; } = new()
        {
            { Playing, true }, { RoomTransition, true }, { Paused, false },
            { ItemSelection, false }, { GameOver, false }, { Win, false }
        };

        [Theory]
        [MemberData(nameof(Hearts))]
        public void TheAlarmIsOnOnlyAtOneHeart(int hearts, bool on)
        {
            using TestGame game = TestGame.Start();

            game.SetHearts(hearts).Step();

            Assert.Equal(on, game.Sounds.AlarmOn);
        }

        // Game over comes with no hearts, so its alarm is off whatever the state
        [Theory]
        [MemberData(nameof(States))]
        public void AtOneHeartTheAlarmIsOnOnlyWhilePlayingOrScrolling(string state, bool on)
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart);

            game.IntoState(state).Step();

            Assert.Equal(on, game.Sounds.AlarmOn);
        }

        [Fact]
        public void TheGameAsksAboutTheAlarmEveryFrame()
        {
            using TestGame game = TestGame.Start();

            game.Step(HeldFrames).Press(Keys.Space).Step(HeldFrames);

            int frames = game.Frame;
            Assert.Equal(frames, game.Sounds.CountRequests(SetLowHealthAlarm));
            Assert.All(Enumerable.Range(1, frames), frame => Assert.Single(game.Sounds.InFrame(frame), request => request.IsAlarm));
        }

        // Asked after the state's update, so it goes off in the very frame Space pauses the game
        [Fact]
        public void TheAlarmGoesOffInTheFrameTheGamePauses()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart).Step();

            game.Hold(Keys.Space).Step();

            Assert.False(game.Sounds.AlarmOn);
        }

        [Fact]
        public void TheAlarmComesBackOnWhenPlayingCarriesOn()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart).Press(Keys.Space);

            game.Press(Keys.Space);

            Assert.True(game.Sounds.AlarmOn);
        }

        // The cheat code fills his hearts, and the alarm goes off
        [Fact]
        public void FillingLinksHeartsTurnsTheAlarmOff()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart).Step();

            game.Type(Keys.Up, Keys.Up, Keys.Down, Keys.Down, Keys.Left, Keys.Right, Keys.Left, Keys.Right);

            Assert.False(game.Sounds.AlarmOn);
        }
    }
}
