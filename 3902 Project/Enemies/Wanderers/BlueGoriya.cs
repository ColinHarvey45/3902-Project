using Interfaces;
using Microsoft.Xna.Framework;
using Projectiles;
using Sprites;
using System;

namespace Enemies.Wanderers
{
    // A Goriya in dark blue, with half as much health again as the usual red one
    internal sealed class BlueGoriya(Vector2 startPosition, ProjectileManager projectiles)
        : Goriya(startPosition, projectiles, BlueHealth)
    {
        private const double HealthMultiplier = 1.5;

        // 4.5 rounds up to 5: as damage comes in whole numbers, that is exactly as tough as 4.5 would be
        private static readonly int BlueHealth = (int)Math.Ceiling(NormalHealth * HealthMultiplier);

        protected override ISprite SpriteFacing(Vector2 direction)
        {
            return EnemySpriteFactory.Instance.CreateBlueGoriyaSprite(direction);
        }
    }
}
