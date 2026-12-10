using System;
using System.Linq;
using Microsoft.Xna.Framework.Input;
using Tests.Support.Probe;

namespace Tests.Support
{
    // Getting a TestGame into each of the game's states the way a player would, by the state's label (see
    // Probe/Labels), for the specs about the states, the keys and the sound. None of it is a shortcut: each one
    // presses the keys, walks Link or picks up what the player would
    internal static class StatesSetup
    {
        public const string Playing = "Playing";
        public const string Paused = "Paused";
        public const string ItemSelection = "ItemSelection";
        public const string RoomTransition = "RoomTransition";
        public const string GameOver = "GameOver";
        public const string Win = "Win";

        public const string Entrance = "Room01_Entrance";

        // The room through the entrance's left doorway, and the room the triforce is in
        public const string WestOfEntrance = "Room02_KeeseWest";
        public const string TriforceRoom = "Room18_Triforce";

        // The floor tile just inside the entrance's left doorway, and the triforce's tile in its room
        private const float LeftDoorwayColumn = 0;
        private const float LeftDoorwayRow = 3;
        private const float TriforceColumn = 5.75f;
        private const float TriforceRow = 3.5f;

        // Link walks out of the doorway well within a second
        private const int MostFramesToWalkOut = 60;

        // Every state's label, for theories that try something in each of them
        public static readonly string[] AllStates = [Playing, Paused, ItemSelection, RoomTransition, GameOver, Win];

        public static TestGame IntoState(this TestGame game, string state)
        {
            return state switch
            {
                Playing => game,
                Paused => game.Press(Keys.Space),
                ItemSelection => game.Press(Keys.F),
                RoomTransition => game.StartScrollingWest(),
                GameOver => game.LoseLastHeart(),
                Win => game.PickUpTriforce(),
                _ => throw new ArgumentException($"There is no state called {state}", nameof(state))
            };
        }

        // From just inside the entrance's left doorway Link walks out of it, and the walk key is let go as soon as
        // the screen starts scrolling to the room beyond (it has about a second still to go)
        public static TestGame StartScrollingWest(this TestGame game)
        {
            game.PutLinkAt(LeftDoorwayColumn, LeftDoorwayRow).Hold(Keys.Left);
            game.StepUntil(() => game.State == RoomTransition, MostFramesToWalkOut);
            return game.Release(Keys.Left);
        }

        // Down to one heart, then the testing key (E) takes it
        public static TestGame LoseLastHeart(this TestGame game)
        {
            return game.SetHearts(1).Press(Keys.E);
        }

        // Straight into the triforce's room and onto the triforce, which wins the game in that frame
        public static TestGame PickUpTriforce(this TestGame game)
        {
            return game.JumpTo(TriforceRoom).WaitForRoomToAppear().PutLinkAt(TriforceColumn, TriforceRow).Step();
        }

        // Runs frames until the game is playing again, e.g. once a scroll between rooms is over
        public static TestGame StepUntilPlaying(this TestGame game)
        {
            return game.StepUntil(() => game.State == Playing, MostFramesToWalkOut * 2);
        }

        // What a still picture of the game shows: everything in a snapshot (see Probe/Snapshot) except the frame
        // count, the state and the sounds asked for this frame. Equal scenes mean nothing has moved or changed
        public static string Scene(this TestGame game)
        {
            return string.Join('\n', Snapshot.Of(game).Split('\n').Skip(1)
                .Where(line => !line.StartsWith("sound ", StringComparison.Ordinal)));
        }
    }
}
