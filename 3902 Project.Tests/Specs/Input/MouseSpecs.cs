using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.Input
{
    // While playing, a right click goes to the next room and a left click to the previous one, once per click, and
    // only inside the game window
    public sealed class MouseSpecs
    {
        private const int HeldFrames = 10;
        private const string TestRoom = "Room00_Test";
        private const string ThirdRoomAfterEntrance = "Room04_StalfosNorth";

        // Points just inside and just outside the window's bottom-right corner (its top-left one is in MouseActions)
        private static readonly Point InsideBottomRight = new(TestGame.Window.Right - 1, TestGame.Window.Bottom - 1);
        private static readonly Point PastRightEdge = new(TestGame.Window.Right, TestGame.Window.Bottom - 1);
        private static readonly Point PastBottomEdge = new(TestGame.Window.Right - 1, TestGame.Window.Bottom);

        public static TheoryData<string> OtherScreens { get; } = new() { Paused, ItemSelection, GameOver, Win };

        [Fact]
        public void ALeftClickGoesToThePreviousRoom()
        {
            using TestGame game = TestGame.Start();

            game.ClickLeftAt(MouseActions.InsideWindow);

            Assert.Equal(TestRoom, game.Room.Name);
        }

        [Fact]
        public void EveryClickCounts()
        {
            using TestGame game = TestGame.Start();

            game.MoveMouse(MouseActions.InsideWindow).ClickRight().ClickRight().ClickRight();

            Assert.Equal(ThirdRoomAfterEntrance, game.Room.Name);
        }

        [Fact]
        public void HoldingAButtonDownChangesTheRoomOnce()
        {
            using TestGame game = TestGame.Start();
            game.MoveMouse(MouseActions.InsideWindow);

            game.Input.LeftButton = ButtonState.Pressed;
            game.Step(HeldFrames);

            Assert.Equal(TestRoom, game.Room.Name);
        }

        [Fact]
        public void AClickInTheWindowsLastPixelCounts()
        {
            using TestGame game = TestGame.Start();

            game.ClickLeftAt(InsideBottomRight);

            Assert.Equal(TestRoom, game.Room.Name);
        }

        [Fact]
        public void AClickJustPastTheWindowsRightOrBottomEdgeDoesNothing()
        {
            using TestGame game = TestGame.Start();

            game.ClickLeftAt(PastRightEdge).ClickLeftAt(PastBottomEdge);

            Assert.Equal(Entrance, game.Room.Name);
        }

        // Pressed outside the window and brought in still pressed: not a click
        [Fact]
        public void AButtonPressedOutsideTheWindowDoesNotClickWhenItComesIn()
        {
            using TestGame game = TestGame.Start();
            game.MoveMouse(MouseActions.OutsideWindow);

            game.Input.LeftButton = ButtonState.Pressed;
            game.Step().MoveMouse(MouseActions.InsideWindow).Step(HeldFrames);

            Assert.Equal(Entrance, game.Room.Name);
        }

        // Held down through the pause, the button doesn't click as playing starts again
        [Fact]
        public void AButtonAlreadyHeldWhenPlayingStartsAgainDoesNotClick()
        {
            using TestGame game = TestGame.Start();
            game.Press(Keys.Space).MoveMouse(MouseActions.InsideWindow);

            game.Input.RightButton = ButtonState.Pressed;
            game.Step().Press(Keys.Space).Step(HeldFrames);

            Assert.Equal(Playing, game.State);
            Assert.Equal(Entrance, game.Room.Name);
        }

        [Theory]
        [MemberData(nameof(OtherScreens))]
        public void ClicksOnlyChangeTheRoomWhilePlaying(string screen)
        {
            using TestGame game = TestGame.Start();
            game.IntoState(screen);
            string room = game.Room.Name;

            game.MoveMouse(MouseActions.InsideWindow).ClickRight().ClickLeft().ClickLeft();

            Assert.Equal(room, game.Room.Name);
            Assert.Equal(screen, game.State);
        }
    }
}
