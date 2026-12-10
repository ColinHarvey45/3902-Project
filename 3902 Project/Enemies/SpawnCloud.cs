using Microsoft.Xna.Framework;
using Sprites;

namespace Enemies
{
    // The puff of smoke an enemy (or the Old Man, or one of his fires) appears from as Link comes into the room,
    // as in the NES (see Room.Enter). middle is the middle of whatever is appearing
    internal sealed class SpawnCloud(Vector2 middle)
        : Puff(middle, EnemySpriteFactory.Instance.CreateSpawnCloudSprite());
}
