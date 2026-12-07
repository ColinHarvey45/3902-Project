using Interfaces;
using Microsoft.Xna.Framework;
using Sprites;

namespace Items
{
    // The magic boomerang, which replaces Link's boomerang once he picks it up (and makes the Goriyas' magic too)
    internal sealed class MagicBoomerangItem(Vector2 position)
        : Item(position, ItemSpriteFactory.Instance.CreateMagicBoomerangSprite())
    {
        public override void OnPickedUp(IPlayer player)
        {
            player.CollectMagicBoomerang();
        }
    }
}
