using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Sprites;

namespace Items
{
    // Link's boomerang: he can throw it once he has picked it up
    internal sealed class BoomerangItem(Vector2 position)
        : Item(position, ItemSpriteFactory.Instance.CreateBoomerangSprite())
    {
        public override void OnPickedUp(IPlayer player)
        {
            player.Inventory.Find(SecondaryItem.Boomerang);
        }
    }
}
