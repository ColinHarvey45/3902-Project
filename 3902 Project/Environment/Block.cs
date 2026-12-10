using Colliders;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Rooms;

namespace Environment
{
    // A piece of the room; only a pushable block ever moves, though a sprite may animate (e.g. fire).
    // size is how wide and tall it is in pixels: one tile, or two for the door pieces that fill a gap in a wall
    internal abstract class Block(Vector2 position, ISprite sprite, int size = RoomLayout.TileSize) : IBlock
    {
        // Covering the block where it is drawn; only a pushable block ever moves it
        public ICollider Collider { get; } = new BoxCollider(new Rectangle((int)position.X, (int)position.Y, size, size));

        protected Vector2 Position { get; set; } = position;

        // What it looks like; a door that opens changes it
        protected ISprite Sprite { get; set; } = sprite;

        // Blocks are solid unless a kind of block says otherwise
        public virtual bool IsSolid => true;

        // Only ladders can be climbed
        public virtual bool IsClimbable => false;

        public virtual void Update(GameTime gameTime)
        {
            Sprite.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Sprite.Draw(spriteBatch, Position);
        }

    }
}
