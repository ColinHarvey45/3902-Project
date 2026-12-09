namespace Interfaces
{
    // A block that appears in a puff of smoke along with the enemies and NPCs each time Link comes into its room,
    // like the fires beside the Old Man (see Room.Enter). Until the smoke clears it isn't updated or drawn
    internal interface IAppearsOnEntry
    {

        // The smoke has cleared, and it is there again
        public void Appear();

    }
}
