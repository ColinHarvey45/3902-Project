using Colliders;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Projectiles
{
    // Link's sword while he swings or spins it: one of his projectiles, lasting as long as the stroke, so the
    // collisions treat it like his other weapons. It hits every enemy it touches (each only once, as a hit enemy
    // can't be hurt again for a moment) and knocks them back away from Link. It isn't drawn; Link's sprite shows the
    // sword
    internal abstract class SwordStroke : IProjectile
    {
        private readonly float duration;
        private readonly int damage;
        private float timer;

        // duration is how long the stroke lasts, in seconds
        protected SwordStroke(ICollider hitbox, Vector2 linkMiddle, float duration, int damage)
        {
            Collider = hitbox;
            LinkMiddle = linkMiddle;
            this.duration = duration;
            this.damage = damage;
        }

        public ICollider Collider { get; set; }
        public bool IsFinished => timer >= duration;
        public ProjectileOwner Owner => ProjectileOwner.Link;
        public bool IsBlast => false;

        // Where the enemies it hits are knocked back from
        protected Vector2 LinkMiddle { get; set; }

        public void HitEnemy(IDamageable enemy)
        {
            enemy.TakeDamage(damage, LinkMiddle);
        }

        // Hitting something doesn't stop the stroke
        public void Hit() { }

        public virtual void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        }

        public void Draw(SpriteBatch spriteBatch) { }

        // A square hitbox size pixels across, offset from anchor
        protected static ICollider SquareAt(Vector2 anchor, int size, Point offset)
        {
            BoxCollider hitbox = new(new Rectangle(0, 0, size, size), offset);
            hitbox.Update(anchor);
            return hitbox;
        }
    }
}
