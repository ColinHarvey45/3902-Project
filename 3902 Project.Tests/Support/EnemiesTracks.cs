using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;

namespace Tests.Support
{
    // Watching an enemy move, frame by frame: where it was after each frame, how far it went in each, and the runs of
    // frames it spent moving and keeping still (a Gel's hops and rests, say)
    internal static class EnemiesTracks
    {
        // Where enemy is now, then after each of the next frames
        public static Vector2[] Track(this TestGame game, IEnemy enemy, int frames)
        {
            return game.Record(frames, () => EnemiesProbe.PositionOf(enemy));
        }

        // What read says now, then after each of the next frames
        public static T[] Record<T>(this TestGame game, int frames, System.Func<T> read)
        {
            List<T> readings = [read()];
            for (int i = 0; i < frames; i++)
            {
                game.Step();
                readings.Add(read());
            }

            return [.. readings];
        }

        // How far it went in each frame of a track
        public static Vector2[] Moves(Vector2[] track)
        {
            return track.Zip(track.Skip(1), (before, after) => after - before).ToArray();
        }

        // The runs of frames spent moving and keeping still, in order: how many frames each lasted, and whether it was
        // moving. The first and last runs may have started before the track did, or go on after it
        public static (bool Moving, int Frames)[] Runs(Vector2[] track)
        {
            List<(bool Moving, int Frames)> runs = [];
            foreach (Vector2 move in Moves(track))
            {
                bool moving = move != Vector2.Zero;
                if (runs.Count > 0 && runs[^1].Moving == moving)
                    runs[^1] = (moving, runs[^1].Frames + 1);
                else
                    runs.Add((moving, 1));
            }

            return [.. runs];
        }

        // The runs that are known to be whole: all but the first and the last
        public static (bool Moving, int Frames)[] WholeRuns(Vector2[] track)
        {
            (bool Moving, int Frames)[] runs = Runs(track);
            return runs.Length < 2 ? [] : runs[1..^1];
        }

        // The straight stretches of a path: each step taken, and how many times in a row
        public static (Vector2 Step, int Times)[] Legs(Vector2[] moves)
        {
            List<(Vector2 Step, int Times)> legs = [];
            foreach (Vector2 move in moves)
            {
                if (legs.Count > 0 && legs[^1].Step == move)
                    legs[^1] = (move, legs[^1].Times + 1);
                else
                    legs.Add((move, 1));
            }

            return [.. legs];
        }

        // How many frames go by until it first moves (none if it moves in the first one); -1 if it never does
        public static int FramesUntilItMoves(Vector2[] track)
        {
            return System.Array.FindIndex(Moves(track), move => move != Vector2.Zero);
        }
    }
}
