using Interfaces;
using Microsoft.Xna.Framework;
using Sprites;

namespace Items
{
    // Hearts can already fill every slot on the HUD, so a heart container fills them all at once
    internal sealed class HeartContainer(Vector2 position)
        : Item(position, ItemSpriteFactory.Instance.CreateHeartContainerSprite())
    {
        public override void OnPickedUp(IPlayer player)
        {
            player.HealFully();
        }
    }
}
