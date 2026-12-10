using Interfaces;
using Player;

namespace Commands
{
    // Uses the item in Link's B slot, which is chosen on the inventory screen; with the slot empty it does nothing
    internal sealed class LinkUseEquippedItemCommand(IPlayer player) : ICommand
    {

        public void Execute()
        {
            if (player.EquippedItem is SecondaryItem item)
                player.UseItem(item);
        }

    }
}
