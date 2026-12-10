using Interfaces;
using Microsoft.Xna.Framework;
using Sprites;

namespace Enemies
{
    // The burst of light left for a moment where an enemy died. drop is the item it left behind, if any, which
    // appears once the burst has gone (see RoomDrops)
    internal sealed class DeathPuff(Vector2 middle, IItem drop)
        : Puff(middle, EnemySpriteFactory.Instance.CreateDeathPuffSprite())
    {
        public IItem Drop => drop;
    }
}
