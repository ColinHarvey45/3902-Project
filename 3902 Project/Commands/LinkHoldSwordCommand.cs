using Interfaces;

namespace Commands
{
    // Run every frame the sword key is held down: charges Link's sword (see LinkChargingState)
    internal sealed class LinkHoldSwordCommand(IPlayer player) : ICommand
    {

        public void Execute()
        {
            player.HoldSword();
        }

    }
}