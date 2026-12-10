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
            (bool Moving, int Frames)[] rests = [.. EnemiesTracks.WholeRuns(Watch(TestGame.DefaultSeed)).Where(run => !run.Moving)];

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

        // Blocks change nothing: with the same random numbers it flies exactly the same way over them as over an
        // empty floor
        [Fact]
        public void AKeeseFliesOverBlocksAsIfTheyWerentThere()
        {
            string[] floorOfBlocks = [.. Enumerable.Repeat("Floor," + new string('Q', RoomLayout.FloorColumns), RoomLayout.FloorRows)];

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

        // Which way a move went, to the nearest thousandth
        private static Vector2 Heading(Vector2 move)
        {
            Vector2 unit = Vector2.Normalize(move);
            return new Vector2(MathF.Round(unit.X, 3), MathF.Round(unit.Y, 3));
        }
    }
}
