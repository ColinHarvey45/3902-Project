using CSE_3902_Project;
using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Sprites;

namespace Projectiles
{
    // Link's sword while he swings it, hitting what is in front of him (see SwordStroke)
    internal sealed class SwordSwing(Vector2 linkPosition, Vector2 linkMiddle, Direction facing, float duration)
        : SwordStroke(InFront(linkPosition, facing), linkMiddle, duration, GameSettings.SwordDamage)
    {
        // The hitbox is 12 x 12 sheet pixels, one tile (16 sheet pixels) in front of Link
        private const float Reach = 16 * Sprite.Scale;
        private const int HitboxSize = (int)(12 * Sprite.Scale);

        // linkPosition is Link's top-left corner
        private static ICollider InFront(Vector2 linkPosition, Direction facing)
        {
            return SquareAt(linkPosition, HitboxSize, (facing.ToVector() * Reach).ToPoint());
        }
    }
}
