using System;
using Tests.Support.Probe;

namespace Tests.Support
{
    // Getting a TestGame to the moment a spec is about: into a room, past the puffs of smoke its enemies appear
    // from, or on until something has happened
    internal static class Navigation
    {
        // Far longer than the half second the smoke lasts, so a room that never appears fails the spec
        private const int MostFramesToAppear = 120;

        // Straight into the room with that file name, as the room keys (O and P) do but without passing through the
        // rooms between, which would mark them visited. Link stays where he is, and the room's enemies start appearing
        public static TestGame JumpTo(this TestGame game, string roomName)
        {
            game.Rooms.EnterRoom(game.RoomNamed(roomName));
            return game;
        }

        // Runs frames until the smoke has cleared and the room's enemies, the Old Man and his fires are there (until
        // then Room.Enemies and Room.Npcs are empty, and nothing can touch them). None at all if nothing is appearing
        public static TestGame WaitForRoomToAppear(this TestGame game)
        {
            return game.StepUntil(() => !PrivateReads.IsAppearing(game.Room), MostFramesToAppear);
        }

        // Runs frames until condition is true (it is checked before each one, so none run if it already is). Throws if
        // it still isn't after mostFrames
        public static TestGame StepUntil(this TestGame game, Func<bool> condition, int mostFrames)
        {
            for (int frames = 0; !condition(); frames++)
            {
                if (frames == mostFrames)
                    throw new InvalidOperationException($"Still waiting after {mostFrames} frames");

                game.Step();
            }

            return game;
        }
    }
}
