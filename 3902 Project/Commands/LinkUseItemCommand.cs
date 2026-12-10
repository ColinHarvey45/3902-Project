using Interfaces;
using Player;

namespace Commands
{
    // Uses one particular item (the 1, 2 and 3 keys), whatever is in Link's B slot
    internal sealed class LinkUseItemCommand(IPlayer player, SecondaryItem item) : ICommand
    {
        public void Execute()
        {
            player.UseItem(item);
        }
    }
}
