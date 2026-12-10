using Colliders;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Sprites;

namespace Projectiles
{
    // Flies out in a straight line, then turns back and flies to whoever threw it until they catch it.
    // The magic boomerang (Link's once he has found it, and then every Goriya's) is the same, except that it flies
    // out until it hits something, which is the far side of the screen, and it hurts the enemies it hits
    internal sealed class Boomerang : IProjectile
    {
        private const float Speed = 250f; // pixels per second
        // How long it flies out before turning back; it also turns back when it hits something
        private const float TravelTime = 1.5f;

        // The magic boomerang's is far longer than it takes to cross the screen (about 4 seconds), so that it only
        // turns back when it hits the wall on the far side
        private const float MagicTravelTime = 10f;
        // How close it has to come back to its thrower to count as caught
        private const float CatchDistance = 8f;
        private const int ColliderWidth = (int)(8 * Sprite.Scale);
        private const int ColliderHeight = (int)(8 * Sprite.Scale);

        // position is the boomerang's middle, so the box starts half its size up and left of it
        private static readonly Point ColliderOffset = new(-ColliderWidth / 2, -ColliderHeight / 2);

        private readonly ISprite sprite;
        private Vector2 position; // the middle of the boomerang
        private readonly Vector2 velocity;
        private readonly IBoomerangThrower thrower;
        private readonly bool isMagic;
        private readonly float travelTime;

        private float timeFlyingOut;
        private bool isReturning;
        public ICollider Collider { get; set; }

        public bool IsFinished { get; private set; }
        public ProjectileOwner Owner { get; }
        public bool IsBlast => false;

        public Boomerang(ISprite sprite, Vector2 spawnPosition, Vector2 direction, IBoomerangThrower thrower, ProjectileOwner owner,
            bool isMagic = false)
        {
            this.sprite = sprite;
            this.position = spawnPosition;
            this.velocity = direction * Speed;
            this.thrower = thrower;
            Owner = owner;
            this.isMagic = isMagic;
            travelTime = isMagic ? MagicTravelTime : TravelTime;

            Collider = new BoxCollider(new Rectangle(0, 0, ColliderWidth, ColliderHeight), ColliderOffset);
            Collider.Update(position);
        }

        public void Update(GameTime gameTime)
        {
            if (IsFinished) return;

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (!isReturning)
            {
                position += velocity * deltaTime;
                timeFlyingOut += deltaTime;

                if (timeFlyingOut >= travelTime)
                    isReturning = true;
            }
            else
            {
                Vector2 returnDirection = thrower.Center - position;

                if (returnDirection.Length() < CatchDistance)
                {
                    IsFinished = true;
                    return;
                }

                returnDirection.Normalize();
                position += returnDirection * Speed * deltaTime;
            }

            Collider.Update(position);
            sprite.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            sprite.Draw(spriteBatch, position);
        }

        // Link's boomerang doesn't hurt: it stuns (see IBoomerangTarget.Stun). The magic one also hurts the tougher
        // enemies (see IBoomerangTarget.HitByMagicBoomerang). It just bounces off the boss
        public void HitEnemy(IDamageable enemy)
        {
            if (enemy is not IBoomerangTarget target)
                return;

            if (isMagic)
                target.HitByMagicBoomerang(position);
            else
                target.Stun();
        }

        // Turns back when it hits something
        public void Hit()
        {
            isReturning = true;
        }
    }
}