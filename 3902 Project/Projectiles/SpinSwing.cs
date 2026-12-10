using Interfaces;
using Microsoft.Xna.Framework;
using Sprites;

namespace Projectiles
{
    // Link's sword while he spins: like a swing (see SwordStroke), but with a hitbox all the way round him, and it
    // hurts enemies more
    internal sealed class SpinSwing(Vector2 linkMiddle, float duration)
        : SwordStroke(AllRound(linkMiddle), linkMiddle, duration, SpinDamage)
    {
        private const int SpinDamage = 2;

        // The hitbox is a square, 40 x 40 sheet pixels, centred on Link: a little more than a tile out on every side
        private const int HitboxSize = (int)(40 * Sprite.Scale);

        private static ICollider AllRound(Vector2 linkMiddle)
        {
            return SquareAt(linkMiddle, HitboxSize, new Point(-HitboxSize / 2, -HitboxSize / 2));
        }
    }
}
