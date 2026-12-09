using Audio;
using Interfaces;

namespace Commands
{
    // Cheat: fills all of Link's hearts, with the NES 'secret found' sound
    internal sealed class RefillHeartsCommand(IPlayer link) : ICommand
    {
        public void Execute()
        {
            link.HealFully();
            AudioManager.Instance.Play(Sound.Secret);
        }
    }
}