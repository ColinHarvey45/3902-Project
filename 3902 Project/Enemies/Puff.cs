using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Rooms;

namespace Enemies
{
    // A one-tile animation that plays once, centred on middle, and is then finished (see SpawnCloud and DeathPuff)
    internal abstract class Puff(Vector2 middle, ISprite sprite)
    {
        private static readonly Vector2 HalfTile = new(RoomLayout.TileSize / 2f);

        public bool IsFinished => sprite.IsFinished;

        public void Update(GameTime gameTime)
        {
            sprite.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            sprite.Draw(spriteBatch, middle - HalfTile);
        }
    }
}
