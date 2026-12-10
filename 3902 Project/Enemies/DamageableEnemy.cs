using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Movement;
using Rooms;
using System;

namespace Enemies
{
    // An enemy Link can fight: it has health and flashes when hurt, is knocked back by a blow it survives, and is
    // stunned by the boomerang. It stays on the room's floor
    internal abstract class DamageableEnemy : Enemy, IBoomerangTarget
    {
        protected const float DefaultDirectionChangeTime = 2f; // seconds

        // Most enemies are a tile big, with a hitbox 12 x 12 sheet pixels, 2 in from the sprite's edges
        private const int DefaultColliderSize = (int)(12 * Sprites.Sprite.Scale);
        private const int DefaultColliderInset = (int)(2 * Sprites.Sprite.Scale);
        protected static readonly Rectangle DefaultHitbox =
            new(DefaultColliderInset, DefaultColliderInset, DefaultColliderSize, DefaultColliderSize);

        private const float WalkSpeed = 1f; // pixels per frame

        // Where it can go: the floor. RandomMovement keeps the top-left a tile short of the far edges of what it is
        // given and never quite reaches them, so it gets this one pixel more on the right and at the bottom; then an
        // enemy can stand right against the right and bottom walls, as against the others, and fit into a one-tile
        // gap between them and a block
        private const int ReachFarWalls = 1; // pixels
        private static readonly Rectangle WhereItCanGo = new(RoomLayout.FloorBounds.X, RoomLayout.FloorBounds.Y,
            RoomLayout.FloorBounds.Width + ReachFarWalls, RoomLayout.FloorBounds.Height + ReachFarWalls);

        // How long the boomerang stops an enemy for
        private const float StunTime = 2f; // seconds

        // A blow an enemy survives knocks it back a tile, quickly, unless it hits a wall or a block first
        private const float KnockbackDistance = RoomLayout.TileSize;
        private const float KnockbackSpeed = 8f; // pixels per frame

        // Every enemy starts with 1 health; a subclass that should be tougher sets Health to a new EnemyHealth(n)
        protected EnemyHealth Health { get; set; } = new();

        private float stunTimeLeft;
        private Vector2 knockbackDirection;
        private float knockbackLeft;

        // How it walks about, and where it is allowed to be (the floor)
        protected RandomMovement Movement { get; }
        protected ISprite Sprite { get; set; }

        public bool IsInvincible => Health.IsInvincible;
        public bool IsDead => Health.IsDead;

        protected DamageableEnemy(Vector2 startPosition, Vector2[] directions, float directionChangeTime, Rectangle hitbox)
            : base(startPosition, hitbox)
        {
            Movement = new RandomMovement(directions, WalkSpeed, directionChangeTime, WhereItCanGo);
        }

        public virtual void TakeDamage(int damage, Vector2 hitFrom)
        {
            if (IsDead || IsInvincible)
                return;

            Health.TakeDamage(damage);

            if (!IsDead)
                KnockBackFrom(hitFrom);
        }

        // The smallest enemies (Gel and Keese) are killed by the boomerang; the rest are only stunned
        protected virtual bool KilledByBoomerang => false;

        public void Stun()
        {
            if (KilledByBoomerang)
                TakeDamage(Health.HitPoints, Position);
            else
                stunTimeLeft = StunTime;
        }

        // The enemies the magic boomerang hurts (Goriya and Stalfos); it stuns or kills the rest as the boomerang does
        protected virtual bool HurtByMagicBoomerang => false;

        // Each hit takes off half the enemy's full health, rounded up, so two hits kill it
        public void HitByMagicBoomerang(Vector2 hitFrom)
        {
            if (HurtByMagicBoomerang)
                TakeDamage((Health.MaxHitPoints + 1) / 2, hitFrom);
            else
                Stun();
        }

        // Straight back along whichever way the blow mostly came from
        private void KnockBackFrom(Vector2 hitFrom)
        {
            Vector2 away = Collider.GetCollider().Center.ToVector2() - hitFrom;
            if (away == Vector2.Zero)
                return;

            knockbackDirection = Math.Abs(away.X) >= Math.Abs(away.Y)
                ? new Vector2(Math.Sign(away.X), 0)
                : new Vector2(0, Math.Sign(away.Y));
            knockbackLeft = KnockbackDistance;
        }

        // The hurt flash is always updated here, so each kind of enemy only overrides UpdateBehavior.
        // While it is being knocked back, or is stunned, it does nothing else
        public sealed override void Update(GameTime gameTime)
        {
            if (IsDead)
                return;

            Health.Update(gameTime);

            if (knockbackLeft > 0)
            {
                KnockBack();
                return;
            }

            if (stunTimeLeft > 0)
            {
                stunTimeLeft -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                return;
            }

            UpdateBehavior(gameTime);
        }

        // It stops at the edge of the floor, as at a wall, so it is never knocked out into a doorway
        private void KnockBack()
        {
            float step = Math.Min(KnockbackSpeed, knockbackLeft);
            Vector2 next = Position + knockbackDirection * step;
            if (Movement.Allows(next))
            {
                knockbackLeft -= step;
                Position = next;
                UpdateCollider();
            }
            else
            {
                knockbackLeft = 0;
            }
        }

        protected abstract void UpdateBehavior(GameTime gameTime);

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (IsDead)
                return;

            Sprite.Draw(spriteBatch, Position + DrawOffset, Health.Tint);
        }

        // How far from Position its picture is drawn this frame, e.g. as it shakes; its hitbox doesn't move with it
        protected virtual Vector2 DrawOffset => Vector2.Zero;

        // Knocked back into a wall or a block, it stops there
        public override void OnBlocked(Vector2 push)
        {
            base.OnBlocked(push);
            knockbackLeft = 0;
        }
    }
}
