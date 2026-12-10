using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;
using Tests.Support.Probe;

namespace Tests.Support
{
    // Replays: a whole play-through of one room recorded frame by frame (see Probe/RunLog), so that any change in
    // what the game does, however small, changes its digest. A script is a list of moves, each the keys held down
    // (none, to stand still) and for how many frames; every key is let go between one move and the next
    internal static class StatesReplay
    {
        // Into that room straight from the start, as the room keys go, once its enemies have appeared; then setUp
        // (no frames), then the script, recorded from the frame before it starts
        public static string DigestOf(int seed, string room, IEnumerable<(Keys[] Keys, int Frames)> script,
            Action<TestGame> setUp)
        {
            using TestGame game = TestGame.Start(seed);
            game.JumpTo(room).WaitForRoomToAppear();
            setUp(game);

            RunLog log = new(game);
            game.Play(script);
            return log.Digest();
        }

        public static TestGame Play(this TestGame game, IEnumerable<(Keys[] Keys, int Frames)> script)
        {
            foreach ((Keys[] keys, int frames) in script)
                game.ReleaseAll().Hold(keys).Step(frames);

            return game.ReleaseAll();
        }
    }
}
