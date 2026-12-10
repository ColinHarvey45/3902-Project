using System;
using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Player;

namespace UI
{
    // Which of the items on the inventory screen is highlighted, and putting it in Link's B slot. As in the NES,
    // only the items he has found are there to choose
    internal sealed class InventorySelection(IPlayer link)
    {
        // In the order the arrow keys go through them, which is left to right on the screen
        private static readonly SecondaryItem[] Order = [SecondaryItem.Boomerang, SecondaryItem.Bomb, SecondaryItem.Arrow];

        private int highlighted;

        public IReadOnlyList<SecondaryItem> Choices => [.. Order.Where(link.Inventory.HasFound)];

        // Null while he has found nothing, when there is nothing to highlight
        public SecondaryItem? Highlighted => Choices.Count == 0 ? null : Choices[highlighted];

        // Called when the screen opens: the highlight starts on the item Link has equipped. If the B slot is empty,
        // or what is in it isn't one of the choices, the highlight starts on the first
        public void Open()
        {
            int equipped = link.EquippedItem is SecondaryItem item ? Choices.ToList().IndexOf(item) : -1;
            highlighted = Math.Max(0, equipped);
        }

        // Left and up go to the item before the highlighted one, right and down to the one after it;
        // going past either end wraps around
        public void Move(Direction direction)
        {
            int count = Choices.Count;
            if (count == 0) return;

            int step = direction is Direction.Left or Direction.Up ? -1 : 1;
            highlighted = (highlighted + step + count) % count;
        }

        // With nothing found, the B slot is left as it is
        public void EquipHighlighted()
        {
            if (Highlighted is SecondaryItem item)
                link.EquippedItem = item;
        }
    }
}
