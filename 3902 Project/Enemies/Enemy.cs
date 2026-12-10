using Colliders;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Enemies
{
    // What every enemy has: a position and a hitbox that follows it
    internal abstract class Enemy : IEnemy
    {
        public Vector2 Position { get; protected set; }
        public ICollider Collider { get; set; }

        // hitbox is where the hitbox sits: its Location is how far in from the top-left, its Size how big it is
        protected Enemy(Vector2 startPosition, Rectangle hitbox)
        {
            Position = startPosition;
            Collider = new BoxCollider(
                new Rectangle((int)startPosition.X, (int)startPosition.Y, hitbox.Width, hitbox.Height),
                hitbox.Location);

            // Where the hitbox really is, offset and all, before the enemy has first moved
            UpdateCollider();
        }

        // An enemy out of sight (a Wallmaster in the wall) has no hitbox to move
        public void UpdateCollider()
        {
            Collider?.Update(Position);
        }

        // Walked into a wall or a solid block: step straight back out
        public virtual void OnBlocked(Vector2 push)
        {
            Position += push;
            UpdateCollider();
        }

        public abstract void Update(GameTime gameTime);
        public abstract void Draw(SpriteBatch spriteBatch);
    }
}
