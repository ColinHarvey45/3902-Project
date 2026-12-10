using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Player;
using Sprites;
using System;
using System.Collections.Generic;

namespace UI
{
    // The pictures of the items Link can use, for the HUD's B slot and the inventory screen's boxes. The boomerang
    // is the blue magic one once Link has found it
    internal sealed class ItemIcons
    {
        private readonly Dictionary<SecondaryItem, ISprite> icons = [];
        private readonly ISprite magicBoomerang = ItemSpriteFactory.Instance.CreateMagicBoomerangSprite();

        public ItemIcons()
        {
            foreach (SecondaryItem item in Enum.GetValues<SecondaryItem>())
                icons[item] = ItemSpriteFactory.Instance.CreateInventorySprite(item);
        }

        public ISprite For(SecondaryItem item, PlayerInventory inventory)
        {
            return item == SecondaryItem.Boomerang && inventory.HasMagicBoomerang ? magicBoomerang : icons[item];
        }

        // Draws the item in a slot, at on screen; an empty slot (null) stays empty
        public void Draw(SpriteBatch spriteBatch, SecondaryItem? item, PlayerInventory inventory, Vector2 at)
        {
            if (item is SecondaryItem shown)
                For(shown, inventory).Draw(spriteBatch, at);
        }
    }
}
