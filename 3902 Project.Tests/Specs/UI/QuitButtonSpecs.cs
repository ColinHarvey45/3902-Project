using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.UI
{
    // The QUIT button in the top-right corner of the pause and inventory screens: a left click on it quits, and
    // nothing else about the mouse does
    public sealed class QuitButtonSpecs
    {
        private const int HeldFrames = 10;

        // Where it is (see QuitButtonAreaSpecs)
        private static readonly Point ButtonMiddle = PrivateReads.QuitButtonArea().Center;

        public static TheoryData<string> Menus { get; } = new() { Paused, ItemSelection };

        public static TheoryData<string> ScreensWithoutTheButton { get; } = new() { Playing, GameOver, Win };

        [Theory]
        [MemberData(nameof(Menus))]
        public void ALeftClickOnTheButtonQuits(string menu)
        {
            using TestGame game = TestGame.Start();

            game.IntoState(menu).ClickQuitButton();

            Assert.Equal(1, game.QuitRequests);
            Assert.Equal(menu, game.State);
        }

        [Theory]
        [MemberData(nameof(Menus))]
        public void TheMouseOverTheButtonDoesNotQuit(string menu)
        {
            using TestGame game = TestGame.Start();

            game.IntoState(menu).MoveMouse(ButtonMiddle).Step(HeldFrames);

            Assert.Equal(0, game.QuitRequests);
        }

        [Fact]
        public void ARightClickOnTheButtonDoesNotQuit()
        {
            using TestGame game = TestGame.Start();

            game.IntoState(Paused).ClickRightAt(ButtonMiddle);

            Assert.Equal(0, game.QuitRequests);
        }

        [Fact]
        public void ALeftClickElsewhereDoesNothing()
        {
            using TestGame game = TestGame.Start();

            game.IntoState(Paused).ClickLeftAt(MouseActions.InsideWindow);

            Assert.Equal(0, game.QuitRequests);
            Assert.Equal(Paused, game.State);
            Assert.Equal(Entrance, game.Room.Name);
        }

        // It quits as the button goes down, wherever the mouse is when it comes up
        [Fact]
        public void HoldingTheButtonDownOnItQuitsOnce()
        {
            using TestGame game = TestGame.Start();
            game.IntoState(Paused).MoveMouse(ButtonMiddle);

            game.Input.LeftButton = ButtonState.Pressed;
            game.Step(HeldFrames).MoveMouse(MouseActions.InsideWindow).Step();

            Assert.Equal(1, game.QuitRequests);
        }

        // Pressed elsewhere and dragged onto the button: not a click on it
        [Fact]
        public void DraggingOntoTheButtonDoesNotQuit()
        {
            using TestGame game = TestGame.Start();
            game.IntoState(Paused).MoveMouse(MouseActions.InsideWindow);

            game.Input.LeftButton = ButtonState.Pressed;
            game.Step().MoveMouse(ButtonMiddle).Step(HeldFrames);

            Assert.Equal(0, game.QuitRequests);
        }

        // The button only goes up as the menu opens; let go and clicked again, it counts
        [Fact]
        public void AClickAlreadyHeldWhenTheMenuOpensDoesNotCount()
        {
            using TestGame game = TestGame.Start();
            game.MoveMouse(ButtonMiddle);
            game.Input.LeftButton = ButtonState.Pressed;
            game.Step();

            game.Press(Keys.Space).Step(HeldFrames);
            Assert.Equal(0, game.QuitRequests);

            game.Input.LeftButton = ButtonState.Released;
            game.Step().ClickLeft();
            Assert.Equal(1, game.QuitRequests);
        }

        // Playing, a left click there goes to the previous room instead (see MouseSpecs)
        [Theory]
        [MemberData(nameof(ScreensWithoutTheButton))]
        public void ThereIsNoButtonToClickOnTheOtherScreens(string screen)
        {
            using TestGame game = TestGame.Start();

            game.IntoState(screen).ClickQuitButton();

            Assert.Equal(0, game.QuitRequests);
        }
    }
}
