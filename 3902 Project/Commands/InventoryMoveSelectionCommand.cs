using Interfaces;
using Player;
using UI;

namespace Commands
{
    // Moves the highlight on the inventory screen's items
    internal sealed class InventoryMoveSelectionCommand(InventorySelection selection, Direction direction) : ICommand
    {

        public void Execute()
        {
            selection.Move(direction);
        }

    }
}
