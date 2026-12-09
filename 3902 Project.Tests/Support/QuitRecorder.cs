using Interfaces;

namespace Tests.Support
{
    // Stands in for Game1's QuitCommand, which would close the window: it only counts how often the game asked to quit
    internal sealed class QuitRecorder : ICommand
    {
        public int Times { get; private set; }

        public void Execute()
        {
            Times++;
        }
    }
}
