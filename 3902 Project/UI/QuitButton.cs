using Input;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Rooms;

namespace UI
{
    // A QUIT button in the top-right corner of the screen, for the menus (paused and inventory): clicking it with the
    // left mouse button runs the quit command. It lights up while the mouse is over it
    internal sealed class QuitButton(TextRenderer text, ICommand quit)
    {
        private const string Label = "QUIT";
        private const int Padding = TextRenderer.CharacterSize / 4; // between the border and the letters
        private const int BorderThickness = 4;
        private const int MarginRight = 16;
        private const int MarginTop = 8;

        private static readonly Color RestingColor = Color.White;
        private static readonly Color HoverColor = Color.Yellow;

        private static readonly Rectangle Area = new(
            RoomLayout.Bounds.Right - MarginRight - (TextRenderer.Width(Label) + 2 * Padding),
            MarginTop,
            TextRenderer.Width(Label) + 2 * Padding,
            TextRenderer.CharacterSize + 2 * Padding);

        private MouseState currentMouseState;
        private MouseState previousMouseState;

        // Reads the mouse without running anything, so a click that was already down when the menu opened doesn't count
        public void IgnoreHeldInput()
        {
            currentMouseState = InputSource.ReadMouse();
            previousMouseState = currentMouseState;
        }

        public void Update()
        {
            previousMouseState = currentMouseState;
            currentMouseState = InputSource.ReadMouse();

            bool clicked = currentMouseState.LeftButton == ButtonState.Pressed
                && previousMouseState.LeftButton == ButtonState.Released;

            if (clicked && Area.Contains(currentMouseState.Position))
                quit.Execute();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Color color = Area.Contains(currentMouseState.Position) ? HoverColor : RestingColor;

            // A border round a black box, so it can be read over whatever the menu has behind it
            Solid.Fill(spriteBatch, Area, color);
            Solid.Fill(spriteBatch, new Rectangle(Area.X + BorderThickness, Area.Y + BorderThickness,
                Area.Width - 2 * BorderThickness, Area.Height - 2 * BorderThickness), Color.Black);

            text.Draw(spriteBatch, Label, new Vector2(Area.X + Padding, Area.Y + Padding), color);
        }
    }
}