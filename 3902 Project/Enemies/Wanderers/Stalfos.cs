using Microsoft.Xna.Framework;
using Sprites;
using Enemies;

namespace Enemies.Wanderers
{
    internal sealed class Stalfos : WanderingEnemy
    {
        // One sword hit kills it, as we found playing the NES (so the magic boomerang kills it outright too)
        private const int StalfosHealth = 1;

        public Stalfos(Vector2 startPosition)
            : base(startPosition)
        {
            Health = new EnemyHealth(StalfosHealth);
            Sprite = EnemySpriteFactory.Instance.CreateStalfosSprite();
        }

        protected override bool HurtByMagicBoomerang => true;
    }
}
