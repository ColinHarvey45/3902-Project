using System;
using Microsoft.Xna.Framework.Input;

namespace Input
{
    // Where the controllers read the keyboard and the mouse: the real ones, unless the tests put in their own
    internal static class InputSource
    {
        public static Func<KeyboardState> ReadKeyboard { get; set; } = Keyboard.GetState;
        public static Func<MouseState> ReadMouse { get; set; } = Mouse.GetState;
    }
}
