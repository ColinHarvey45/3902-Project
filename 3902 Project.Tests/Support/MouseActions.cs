using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Tests.Support.Probe;

namespace Tests.Support
{
    // The mouse, as a player uses it: moving it, and clicking (each click takes two frames, the button down for one
    // and up for the next, so two clicks in a row count twice). Clicks only count inside the game window
    internal static class MouseActions
    {
        // The middle of the game window, and a point just off its top-left corner
        public static readonly Point InsideWindow = TestGame.Window.Center;
        public static readonly Point OutsideWindow = new(TestGame.Window.Left - 1, TestGame.Window.Top - 1);

        public static TestGame MoveMouse(this TestGame game, Point at)
        {
            game.Input.MousePosition = at;
            return game;
        }

        // Wherever the mouse is
        public static TestGame ClickLeft(this TestGame game)
        {
            game.Input.LeftButton = ButtonState.Pressed;
            game.Step();
            game.Input.LeftButton = ButtonState.Released;
            return game.Step();
        }

        public static TestGame ClickRight(this TestGame game)
        {
            game.Input.RightButton = ButtonState.Pressed;
            game.Step();
            game.Input.RightButton = ButtonState.Released;
            return game.Step();
        }

        public static TestGame ClickLeftAt(this TestGame game, Point at)
        {
            return game.MoveMouse(at).ClickLeft();
        }

        public static TestGame ClickRightAt(this TestGame game, Point at)
        {
            return game.MoveMouse(at).ClickRight();
        }

        // The QUIT button on the pause and inventory screens, in the middle
        public static TestGame ClickQuitButton(this TestGame game)
        {
            return game.ClickLeftAt(PrivateReads.QuitButtonArea().Center);
        }
    }
}
