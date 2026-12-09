using System.Globalization;
using Interfaces;
using Microsoft.Xna.Framework;
using static System.FormattableString;

namespace Tests.Support.Probe
{
    // How the probe writes numbers and boxes: exactly, and the same on every machine whatever its language settings
    internal static class Exact
    {
        // The shortest text that reads back as exactly the same float, so the smallest drift shows
        public static string Of(float number)
        {
            return number.ToString("R", CultureInfo.InvariantCulture);
        }

        public static string Of(Vector2 point)
        {
            return Of(point.X) + "," + Of(point.Y);
        }

        // Left, top, width, height
        public static string Of(Rectangle box)
        {
            return Invariant($"{box.X},{box.Y},{box.Width},{box.Height}");
        }

        // "none" for something with no hitbox right now: a Wallmaster in the wall, or a bomb before it goes off
        public static string Of(ICollider collider)
        {
            return collider is null ? "none" : Of(collider.GetCollider());
        }
    }
}
