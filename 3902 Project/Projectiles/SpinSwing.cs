using Interfaces;
using Microsoft.Xna.Framework;
using Sprites;
using System;

namespace Projectiles
{
    // Link's sword while he spins: like a swing (see SwordStroke), but with a hitbox all the way round him, and it
    // hurts enemies more. The hitbox follows him, so it stays round him if he is knocked back mid-spin
    internal sealed class SpinSwing : SwordStroke
    {
        private const int SpinDamage = 2;

        // The hitbox is a square, 40 x 40 sheet pixels, centred on Link: a little more than a tile out on every side
        private const int HitboxSize = (int)(40 * Sprite.Scale);

        private readonly Func<Vector2> linkMiddle;

        // linkMiddle reads where Link's middle is now
        public SpinSwing(Func<Vector2> linkMiddle, float duration)
            : base(AllRound(linkMiddle()), linkMiddle(), duration, SpinDamage)
        {
            this.linkMiddle = linkMiddle;
        }

        // Moved onto Link every frame before the collisions, and enemies it hits are knocked back from where he is now
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            LinkMiddle = linkMiddle();
            Collider.Update(LinkMiddle);
        }

        private static ICollider AllRound(Vector2 linkMiddle)
        {
            return SquareAt(linkMiddle, HitboxSize, new Point(-HitboxSize / 2, -HitboxSize / 2));
        }
    }
}
