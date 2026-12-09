using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Smoke
{
    // Examples of playing the game with the mouse (MouseActions)
    public sealed class MouseExamples
    {
        [Fact]
        public void ARightClickInsideTheWindowGoesToTheNextRoom()
        {
            using TestGame game = TestGame.Start();

            game.ClickRightAt(MouseActions.InsideWindow);

            Assert.Equal("Room02_KeeseWest", game.Room.Name);
        }

        [Fact]
        public void AClickOutsideTheWindowDoesNothing()
        {
            using TestGame game = TestGame.Start();

            game.ClickRightAt(MouseActions.OutsideWindow).ClickLeft();

            Assert.Equal("Room01_Entrance", game.Room.Name);
        }

        [Fact]
        public void ClickingQuitOnThePauseScreenAsksTheGameToQuit()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.Space).ClickQuitButton();

            Assert.Equal("Paused", game.State);
            Assert.Equal(1, game.QuitRequests);
        }
    }
}
