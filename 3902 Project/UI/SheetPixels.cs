using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Sprites;

namespace UI
{
    // The HUD and the inventory screen are laid out in sheet pixels, like the pictures they are drawn on, and
    // scaled up when drawn. origin is the screen position (in screen pixels) of their top-left corner
    internal static class SheetPixels
    {
        private const int Scale = (int)Sprite.Scale;

        public static Vector2 ToScreen(Vector2 origin, Point sheetPixels)
        {
            return origin + new Vector2(sheetPixels.X * Scale, sheetPixels.Y * Scale);
        }

        public static Rectangle ToScreen(Vector2 origin, Rectangle area)
        {
            return new Rectangle((int)origin.X + area.X * Scale, (int)origin.Y + area.Y * Scale, area.Width * Scale,
                area.Height * Scale);
        }

        public static void Fill(SpriteBatch spriteBatch, Vector2 origin, Rectangle area, Color color)
        {
            Solid.Fill(spriteBatch, ToScreen(origin, area), color);
        }

        // Where a room's place on a dungeon map is: the map starts at mapAt and each room takes roomSize
        public static Point MapRoomAt(Point mapAt, Point cell, Point roomSize)
        {
            return new Point(mapAt.X + cell.X * roomSize.X, mapAt.Y + cell.Y * roomSize.Y);
        }

        // A coloured marker inside a room's place on a dungeon map; marker is relative to that place
        public static void FillMarker(SpriteBatch spriteBatch, Vector2 origin, Point roomAt, Rectangle marker, Color color)
        {
            Fill(spriteBatch, origin, new Rectangle(roomAt + marker.Location, marker.Size), color);
        }
    }
}
