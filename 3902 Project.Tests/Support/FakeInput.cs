using System.Collections.Generic;
using Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Tests.Support
{
    // The keyboard and mouse the game reads while a TestGame runs (through Input.InputSource): the keys the spec is
    // holding down, where the mouse is, and which of its buttons are down. Nothing changes until the spec says so
    internal sealed class FakeInput
    {
        // The wheel is never turned
        private const int ScrollWheel = 0;

        private readonly HashSet<Keys> held = [];

        public IReadOnlyCollection<Keys> Held => held;

        // In window pixels; (0, 0), the window's top-left corner, to start with
        public Point MousePosition { get; set; }
        public ButtonState LeftButton { get; set; }
        public ButtonState RightButton { get; set; }

        // From now on the game reads this keyboard and mouse instead of the real ones
        public void Install()
        {
            InputSource.ReadKeyboard = () => new KeyboardState([.. held]);
            InputSource.ReadMouse = ReadMouse;
        }

        // Back to the real keyboard and mouse
        public static void Uninstall()
        {
            InputSource.ReadKeyboard = Keyboard.GetState;
            InputSource.ReadMouse = Mouse.GetState;
        }

        public void Hold(IEnumerable<Keys> keys)
        {
            held.UnionWith(keys);
        }

        public void Release(IEnumerable<Keys> keys)
        {
            held.ExceptWith(keys);
        }

        public void ReleaseAll()
        {
            held.Clear();
        }

        private MouseState ReadMouse()
        {
            return new MouseState(MousePosition.X, MousePosition.Y, ScrollWheel, LeftButton,
                ButtonState.Released, RightButton, ButtonState.Released, ButtonState.Released);
        }
    }
}
