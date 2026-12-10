using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Sprites;

namespace Items
{
    // The bow, which lets Link fire arrows. It comes with them, as there is no shop to buy them in, but each arrow
    // costs a rupee as in the NES
    internal sealed class Bow(Vector2 position)
        : Item(position, ItemSpriteFactory.Instance.CreateBowSprite())
    {
        public override void OnPickedUp(IPlayer player)
        {
            player.Inventory.Find(SecondaryItem.Arrow);
        }
    }
}
