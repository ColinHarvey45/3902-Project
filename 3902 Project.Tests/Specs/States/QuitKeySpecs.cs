using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.States
{
    // Q and Escape quit whatever the game is doing. The tests only count the requests (the window would close)
    public sealed class QuitKeySpecs
    {
        private const int HeldFrames = 10;

        public static TheoryData<string> States { get; } = new(AllStates);

        public static TheoryData<Keys> QuitKeys { get; } = new() { Keys.Q, Keys.Escape };

        [Theory]
        [MemberData(nameof(States))]
        public void QQuitsFromAnyState(string state)
        {
            using TestGame game = TestGame.Start();
            game.IntoState(state);

            game.Hold(Keys.Q).Step();

            Assert.Equal(1, game.QuitRequests);
            Assert.Equal(state, game.State);
        }

        [Theory]
        [MemberData(nameof(QuitKeys))]
        public void EachQuitKeyAsksOnceHoweverLongItIsHeld(Keys key)
        {
            using TestGame game = TestGame.Start();

            game.Hold(key).Step(HeldFrames);

            Assert.Equal(1, game.QuitRequests);
        }

        [Fact]
        public void NothingAsksToQuitUntilAQuitKeyIsPressed()
        {
            using TestGame game = TestGame.Start();

            game.IntoState(Paused).Press(Keys.Space).IntoState(ItemSelection).Press(Keys.F).IntoState(GameOver);

            Assert.Equal(0, game.QuitRequests);
        }
    }
}
