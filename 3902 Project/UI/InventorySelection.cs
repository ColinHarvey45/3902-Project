using System;
using System.Collections.Generic;
using Interfaces;
using Player;

namespace UI
{
    // Which of the items on the inventory screen is highlighted, and putting it in Link's B slot
    internal sealed class InventorySelection(IPlayer link)
    {
        // In the order the arrow keys go through them, which is left to right on the screen
        private static readonly SecondaryItem[] Order = [SecondaryItem.Boomerang, SecondaryItem.Bomb, SecondaryItem.Arrow];

        private int highlighted;

        public static IReadOnlyList<SecondaryItem> Choices => Order;

        public SecondaryItem Highlighted => Order[highlighted];

        // Called when the screen opens: the highlight starts on the item Link has equipped. IndexOf gives -1 if
        // that isn't one of the choices, and the highlight then starts on the first
        public void Open()
        {
            highlighted = Math.Max(0, Array.IndexOf(Order, link.EquippedItem));
        }

        // Left and up go to the item before the highlighted one, right and down to the one after it;
        // going past either end wraps around
        public void Move(Direction direction)
        {
            int step = direction is Direction.Left or Direction.Up ? -1 : 1;
            highlighted = (highlighted + step + Order.Length) % Order.Length;
        }

        public void EquipHighlighted()
        {
            link.EquippedItem = Highlighted;
        }
    }
}
