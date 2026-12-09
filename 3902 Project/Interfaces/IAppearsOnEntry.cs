namespace Interfaces
{
    // Something that appears in a puff of smoke each time Link comes into its room, and is told when the smoke has
    // cleared: the Old Man, and the fires beside him (see Room.Enter). Every enemy and NPC appears that way, but a
    // block only does if it is one of these. Until the smoke clears it isn't updated or drawn
    internal interface IAppearsOnEntry
    {

        // The smoke has cleared, and it is there again
        public void Appear();

    }
}
