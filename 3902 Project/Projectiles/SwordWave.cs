using Colliders;
using CSE_3902_Project;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Player;
using Rooms;
using Sprites;

namespace Projectiles
{
    // The wave Link's sword sends out when he lets go of a charged sword (the spin attack). It flies straight the way he
    // was facing until it hits an enemy, a wall or a block, or leaves the room. It hurts an enemy as much as a hit from his
    // sword does, and (as with the sword) an enemy that survives is knocked back away from it
    internal sealed class SwordWave : IProjectile
    {
        private const float Speed = 300f; // pixels per second

        // More than half the wave's size, so the whole wave has left the room before it is removed
        private const int OffscreenMargin = 40;

        // The wave is 16 x 16 on the sheet, and its hitbox is all of it
        private const int ColliderSize = (int)(16 * Sprite.Scale);

        private readonly ISprite sprite;
        private readonly Vector2 velocity;
        private readonly Rectangle flightArea;
        private Vector2 position; // the middle of the wave

        public ICollider Collider { get; set; }
        public bool IsFinished { get; private set; }
        public ProjectileOwner Owner => ProjectileOwner.Link;
        public bool IsBlast => false;

        // startPosition is where the middle of the wave starts
        public SwordWave(Vector2 startPosition, Direction direction)
        {
            position = startPosition;
            velocity = direction.ToVector() * Speed;
            sprite = ProjectileSpriteFactory.Instance.CreateWaveSprite(direction);

            flightArea = RoomLayout.Bounds;
            flightArea.Inflate(OffscreenMargin, OffscreenMargin);

            // position is the wave's middle, so the box starts half its size up and left of it
            Collider = new BoxCollider(new Rectangle(0, 0, ColliderSize, ColliderSize), new Point(-ColliderSize / 2, -ColliderSize / 2));
            Collider.Update(position);
        }

        public void Update(GameTime gameTime)
        {
            position += velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
            Collider.Update(position);

            if (!flightArea.Contains(position))
                IsFinished = true;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            sprite.Draw(spriteBatch, position);
        }

        public void HitEnemy(IDamageable enemy)
        {
            enemy.TakeDamage(GameSettings.SwordDamage, position);
        }

        public void Hit()
        {
            IsFinished = true;
        }
    }
}
