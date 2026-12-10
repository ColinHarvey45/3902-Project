using Interfaces;
using UI;

namespace Commands
{
    // Makes the highlighted item on the inventory screen the one Link uses
    internal sealed class InventoryEquipItemCommand(InventorySelection selection) : ICommand
    {

        public void Execute()
        {
            selection.EquipHighlighted();
        }

    }
}
