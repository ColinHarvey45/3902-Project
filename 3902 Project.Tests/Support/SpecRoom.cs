using System.Collections.Generic;

namespace Tests.Support
{
    // A room a spec writes for itself, in the room-file format (see the top of Rooms/RoomLoader.cs), to be loaded
    // into a TestGame along with the dungeon's own rooms. Name is its file name, and has to start with "Spec"
    internal sealed record SpecRoom(string Name, IReadOnlyList<string> Lines)
    {
        // The name TestGame.InRoom gives its room
        public const string DefaultName = "SpecRoom";
    }
}
