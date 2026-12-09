using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Rooms;
using Sprites;

namespace Enemies
{
    // The puff of smoke an enemy (or the Old Man, or one of his fires) appears from as Link comes into the room,
    // as in the NES (see Room.Enter). middle is the middle of whatever is appearing
    internal sealed class SpawnCloud(Vector2 middle)
    {
        private static readonly Vector2 HalfTile = new(RoomLayout.TileSize / 2f);

        private readonly ISprite sprite = EnemySpriteFactory.Instance.CreateSpawnCloudSprite();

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
