using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // A Keese takes off, speeds up over a second to 2 pixels a frame, flutters, slows down over its third second and
    // lands for a second, then takes off again; it flies in all eight directions, turning every 0.4 seconds, and
    // flies over blocks
    public sealed class KeeseSpecs
    {
        private const float Column = 6;
        private const float Row = 3;

        // Fifteen seconds of watching, at 60 frames a second
        private const int WatchFrames = 900;

        private const float TopSpeed = 2; // pixels per frame
        private const int RampFrames = 60; // a second
        private const int FlightFrames = 180; // three seconds

        // It lands on the last frame of its flight, and then rests for a second more
        private const int StillFrames = 61;
        private const int RestFrames = 60;

        // 0.4 seconds of flight
        private const int TurnFrames = 24;

        // The speed it should have each frame, as the game works it out in floating point
        private const float Tolerance = 0.001f; // pixels per frame

        private const int Directions = 8;

        [Fact]
        public void AKeeseSpeedsUpSteadilyOverItsFirstSecondOfFlight()
        {
            float[] speeds = Speeds(Watch(TestGame.DefaultSeed));

            for (int frame = 1; frame <= RampFrames; frame++)
                Assert.Equal(TopSpeed * frame / RampFrames, speeds[frame - 1], Tolerance);
        }

        [Fact]
        public void AKeeseFluttersAtTwoPixelsAFrameThroughItsSecondSecond()
        {
            float[] speeds = Speeds(Watch(TestGame.DefaultSeed));

            for (int frame = RampFrames; frame <= FlightFrames - RampFrames; frame++)
                Assert.Equal(TopSpeed, speeds[frame - 1], Tolerance);
        }

        [Fact]
        public void AKeeseSlowsDownSteadilyToLandAtTheEndOfItsThirdSecond()
        {
            float[] speeds = Speeds(Watch(TestGame.DefaultSeed));

            for (int frame = FlightFrames - RampFrames; frame <= FlightFrames; frame++)
                Assert.Equal(TopSpeed * (FlightFrames - frame) / RampFrames, speeds[frame - 1], Tolerance);
        }

        [Fact]
        public void AKeeseRestsForASecondBetweenFlights()
        {
            (bool Moving, int Frames)[] runs = EnemiesTracks.WholeRuns(Watch(TestGame.DefaultSeed));
            (bool Moving, int Frames)[] rests = [.. runs.Where(run => !run.Moving)];

            Assert.NotEmpty(rests);
            Assert.All(rests, rest => Assert.Equal(StillFrames, rest.Frames));
        }

        [Fact]
        public void AKeeseFliesInAllEightDirections()
        {
            Vector2[] moves = EnemiesTracks.Moves(Watch(TestGame.DefaultSeed));

            Vector2[] headings = [.. moves.Where(move => move != Vector2.Zero).Select(Heading).Distinct()];

            Assert.Equal(Directions, headings.Length);
        }

        // Its turning clock only runs while it flies (each flight is 180 frames, each rest 60), and it turns (perhaps
        // the same way again) on every 24th frame of flight; it also turns when it reaches the edge of the floor
        [Fact]
        public void AKeeseOnlyEverTurnsEveryFourTenthsOfASecondOfFlightOrAtTheEdgeOfTheFloor()
        {
            Vector2[] track = Watch(TestGame.DefaultSeed);
            Vector2[] moves = EnemiesTracks.Moves(track);

            int[] turns = [.. Enumerable.Range(1, moves.Length - 1)
                .Where(frame => moves[frame] != Vector2.Zero && moves[frame - 1] != Vector2.Zero)
                .Where(frame => Heading(moves[frame]) != Heading(moves[frame - 1]))];

            Assert.NotEmpty(turns);
            Assert.All(turns, frame => Assert.True(
                (FramesFlown(frame) + 1) % TurnFrames == 0 || IsNearTheEdge(track[frame]), $"turned on {frame}"));
        }

        // Blocks change nothing: with the same random numbers it flies exactly the same way over them as over an
        // empty floor
        [Fact]
        public void AKeeseFliesOverBlocksAsIfTheyWerentThere()
        {
            string rowOfBlocks = "Floor," + new string('Q', RoomLayout.FloorColumns);
            string[] floorOfBlocks = [.. Enumerable.Repeat(rowOfBlocks, RoomLayout.FloorRows)];

            Assert.Equal(Watch(TestGame.DefaultSeed), Watch(TestGame.DefaultSeed, floorOfBlocks));
        }

        // Where the Keese was when it appeared, then after every frame for fifteen seconds, with Link out of its way
        private static Vector2[] Watch(int seed, params string[] floor)
        {
            using TestGame game = EnemiesArena.InArena(seed, [RoomBuilder.Line("Enemy", "Keese", Column, Row), .. floor])
                .PutLinkOutOfReach();
            return game.Track(game.TheEnemy(), WatchFrames);
        }

        private static float[] Speeds(Vector2[] track) => [.. EnemiesTracks.Moves(track).Select(move => move.Length())];

        // How many frames it had flown before this one (it starts flying on the first)
        private static int FramesFlown(int frame) =>
            frame / (FlightFrames + RestFrames) * FlightFrames + frame % (FlightFrames + RestFrames);

        // Within a step of the furthest its top-left corner goes on the floor
        private static bool IsNearTheEdge(Vector2 at)
        {
            Rectangle floor = RoomLayout.FloorBounds;
            return at.X - floor.Left < TopSpeed || floor.Right - RoomLayout.TileSize - at.X < TopSpeed
                || at.Y - floor.Top < TopSpeed || floor.Bottom - RoomLayout.TileSize - at.Y < TopSpeed;
        }

        // Which way a move went, to the nearest thousandth
        private static Vector2 Heading(Vector2 move)
        {
            Vector2 unit = Vector2.Normalize(move);
            return new Vector2(MathF.Round(unit.X, 3), MathF.Round(unit.Y, 3));
        }
    }
}
