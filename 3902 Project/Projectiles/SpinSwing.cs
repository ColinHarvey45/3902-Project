using Colliders;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Player;
using Sprites;

namespace Projectiles
{
    // Link's sword while he spins: one of his projectiles, lasting as long as the spin, with a hitbox all the way round
    // him. Like a sword swing it hits every enemy it touches (each only once, as a hit enemy can't be hurt again for a
    // moment) and knocks them back away from him, but it hurts them more. It isn't drawn; Link's sprite shows the sword
    internal sealed class SpinSwing : IProjectile
    {
        private const int SpinDamage = 2;

        // The hitbox is a square, 40 x 40 sheet pixels, centred on Link: a little more than a tile out on every side
        private const int HitboxSize = (int)(40 * Sprite.Scale);

        private readonly Vector2 linkMiddle;
        private readonly float duration;
        private float timer;

        // linkMiddle is the middle of Link; duration is how long the spin lasts
        public SpinSwing(Vector2 linkMiddle, float duration)
        {
            this.linkMiddle = linkMiddle;
            this.duration = duration;

            Collider = new BoxCollider(new Rectangle(0, 0, HitboxSize, HitboxSize), new Point(-HitboxSize / 2, -HitboxSize / 2));
            Collider.Update(linkMiddle);
        }

        public ICollider Collider { get; set; }
        public bool IsFinished => timer >= duration;
        public ProjectileOwner Owner => ProjectileOwner.Link;
        public bool IsBlast => false;

        public void HitEnemy(IDamageable enemy)
        {
            enemy.TakeDamage(SpinDamage, linkMiddle);
        }

        // Hitting something doesn't stop the spin
        public void Hit() { }

        public void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        public void Draw(SpriteBatch spriteBatch) { }
    }
}