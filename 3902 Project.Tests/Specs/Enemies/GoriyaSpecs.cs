using System;
using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // A Goriya sometimes (on 40% of its turns) throws a boomerang the way it has just turned, from just in front of
    // it, and stands still until it comes back. The boomerang flies out for a second and a half (the magic one, once
    // Link has found his, until it hits something), and hurts Link
    public sealed class GoriyaSpecs
    {
        private const float Column = 6;
        private const float Row = 3;

        // A minute of watching, at 60 frames a second
        private const int WatchFrames = 3600;

        // Its boomerang starts 24 pixels out from its middle, and flies 250 pixels a second (4 1/6 a frame): so at
        // the end of the frame it is thrown in, its middle is 28 or 29 whole pixels out
        private const int NearestThrow = 28; // pixels
        private const int FurthestThrow = 29; // pixels

        // Recorded (seed 1, alone in an empty room): its first boomerang is thrown up on frame 193 of the watch, and
        // flies out for 1.5 seconds before turning back to it. With Link's magic boomerang found, the same throw
        // flies on up and out through the gap in the top wall until it is stopped
        private const int FirstThrow = 193; // frames into the watch
        private const int FramesOut = 184;
        private const int MagicFramesOut = 246;

        // Recorded too: in its first minute it turns 19 times and throws its boomerang on 9 of those turns
        private const int TurnsInAMinute = 19;
        private const int ThrowsInAMinute = 9;

        // Where Link stands to be in the way of that first boomerang: up the Goriya's column
        private const float InTheWayRow = 1;

        [Fact]
        public void AGoriyaStandsStillWhileItsBoomerangIsOutAndWalksOnOnceItIsBack()
        {
            (Vector2 At, int Out)[] frames = WatchTheGoriya(magic: false);

            for (int frame = 1; frame < frames.Length; frame++)
                Assert.Equal(frames[frame - 1].Out > 0, frames[frame].At == frames[frame - 1].At);
        }

        [Fact]
        public void AGoriyaThrowsItsBoomerangFromJustInFrontOfItTheWayItHasTurned()
        {
            using TestGame game = EnemiesArena.Alone("Goriya", Column, Row).PutLinkOutOfReach();
            IEnemy goriya = game.TheEnemy();

            (Vector2 At, Rectangle Thrown)[] frames = game.Record(FirstThrow,
                () => (EnemiesProbe.PositionOf(goriya),
                    game.EnemyProjectiles().Select(EnemiesProbe.HitboxOf).SingleOrDefault()));

            Vector2 turnedTo = frames[^1].At - frames[^2].At;
            Vector2 fromGoriya = frames[^1].Thrown.Center.ToVector2() - EnemiesProbe.HitboxOf(goriya).Center.ToVector2();
            Assert.Equal(turnedTo, Vector2.Normalize(fromGoriya));
            Assert.InRange(fromGoriya.Length(), NearestThrow, FurthestThrow);
        }

        [Theory]
        [InlineData(false, FramesOut)]
        [InlineData(true, MagicFramesOut)]
        public void AGoriyasFirstBoomerangIsOutForAsLongAsRecorded(bool magic, int framesOut)
        {
            (Vector2 At, int Out)[] frames = WatchTheGoriya(magic);

            Assert.Equal(FirstThrow, Array.FindIndex(frames, frame => frame.Out > 0));
            Assert.Equal(framesOut, frames.Skip(FirstThrow).TakeWhile(frame => frame.Out > 0).Count());
        }

        [Fact]
        public void AGoriyaTurnsAndThrowsAsOftenAsRecorded()
        {
            (Vector2 At, int Out)[] frames = WatchTheGoriya(magic: false);
            Vector2[] moves = EnemiesTracks.Moves([.. frames.Select(frame => frame.At)]);
            Vector2[] walking = [.. moves.Where(move => move != Vector2.Zero)];

            int turns = Enumerable.Range(1, walking.Length - 1).Count(step => walking[step] != walking[step - 1]);
            int throws = Enumerable.Range(1, frames.Length - 1).Count(frame => frames[frame].Out > frames[frame - 1].Out);

            Assert.Equal(TurnsInAMinute, turns);
            Assert.Equal(ThrowsInAMinute, throws);
        }

        [Fact]
        public void AGoriyasBoomerangHurtsLinkAndTurnsBackEarly()
        {
            using TestGame game = EnemiesArena.Alone("Goriya", Column, Row).PutLinkAt(Column, InTheWayRow);
            int hearts = game.Link.Health;

            int[] boomerangsOut = game.Record(FirstThrow + FramesOut, () => game.EnemyProjectiles().Length);

            Assert.Equal(hearts - 1, game.Link.Health);
            Assert.True(game.Sounds.Played(Sound.LinkHurt));
            Assert.True(boomerangsOut.Skip(FirstThrow).TakeWhile(count => count > 0).Count() < FramesOut);
        }

        // Where the Goriya is, and how many boomerangs are out, after each frame of a minute alone
        private static (Vector2 At, int Out)[] WatchTheGoriya(bool magic)
        {
            using TestGame game = EnemiesArena.Alone("Goriya", Column, Row).PutLinkOutOfReach();
            if (magic)
                game.GiveMagicBoomerang();

            IEnemy goriya = game.TheEnemy();
            return game.Record(WatchFrames, () => (EnemiesProbe.PositionOf(goriya), game.EnemyProjectiles().Length));
        }
    }
}
