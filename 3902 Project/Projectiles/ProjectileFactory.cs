using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Sprites;
using System;

namespace Projectiles
{
    // Makes every projectile, so whoever fires one (Link, Goriya, Aquamentus, the Old Man's fires) only deals with
    // IProjectile and never with a particular kind of projectile
    internal static class ProjectileFactory
    {
        // middle is where the middle of the arrow starts
        public static IProjectile CreateArrow(Vector2 middle, Direction direction)
        {
            return new Arrow(middle, direction);
        }

        // Link's boomerang stuns enemies; middle is where its middle starts, and it comes back to thrower. The magic
        // boomerang is blue and flies right across the screen, and hurts Goriya and Stalfos
        public static IProjectile CreateLinkBoomerang(Vector2 middle, Direction direction, IBoomerangThrower thrower, bool isMagic)
        {
            ISprite sprite = isMagic
                ? ProjectileSpriteFactory.Instance.CreateMagicBoomerangSprite()
                : ProjectileSpriteFactory.Instance.CreateLinkBoomerangSprite();

            return new Boomerang(sprite, middle, direction.ToVector(), thrower, ProjectileOwner.Link, isMagic);
        }

        // A Goriya's boomerang hurts Link; it flies in direction, which may be any way, and comes back to thrower.
        // Once Link has the magic boomerang, theirs are magic too: blue, and flying right across the screen
        public static IProjectile CreateGoriyaBoomerang(Vector2 middle, Vector2 direction, IBoomerangThrower thrower, bool isMagic)
        {
            ISprite sprite = isMagic
                ? ProjectileSpriteFactory.Instance.CreateMagicBoomerangSprite()
                : ProjectileSpriteFactory.Instance.CreateGoriyaBoomerangSprite();

            return new Boomerang(sprite, middle, direction, thrower, ProjectileOwner.Enemy, isMagic);
        }

        // position is the bomb's top-left corner
        public static IProjectile CreateBomb(Vector2 position)
        {
            return new Bomb(position);
        }

        // velocity is in pixels per second
        public static IProjectile CreateFireball(Vector2 position, Vector2 velocity)
        {
            return new Fireball(position, velocity);
        }

        public static IProjectile CreateSwordSwing(Vector2 linkPosition, Vector2 linkMiddle, Direction facing, float duration)
        {
            return new SwordSwing(linkPosition, linkMiddle, facing, duration);
        }

        // The wave Link's sword sends out when the spin attack starts; middle is where the middle of the wave starts
        public static IProjectile CreateSwordWave(Vector2 middle, Direction direction)
        {
            return new SwordWave(middle, direction);
        }

        // The spin attack: hits everything round Link, following his middle as linkMiddle reads it
        public static IProjectile CreateSpinSwing(Func<Vector2> linkMiddle, float duration)
        {
            return new SpinSwing(linkMiddle, duration);
        }
    }
}