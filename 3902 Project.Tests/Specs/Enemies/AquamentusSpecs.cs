using System;
using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // Aquamentus paces back and forth, half a pixel a frame, up to three quarters of a tile either side of where he
    // started; he roars as soon as he has appeared and every three seconds after; and two and a half seconds after
    // appearing, then every three and a half, he breathes three fireballs to the left in a fan
    public sealed class AquamentusSpecs
    {
        // Where he is in his own room
        private const float Column = 7.5f;
        private const float Row = 2;

        private const float PaceSpeed = 0.5f; // pixels per frame
        private const float PaceDistance = 48; // pixels either side of where he started

        private const int WatchFrames = 900; // fifteen seconds
        private const int RoarFrames = 180; // three seconds
        private const int FirstBreath = 150; // frames after appearing: two and a half seconds
        private const int BreathFrames = 210; // three and a half seconds
        private const int Fireballs = 3;

        // In a second, each fireball flies 150 pixels: one straight left, the others 0.4 pixels up or down for every
        // pixel left. Their hitboxes are on whole pixels, so allow one either way
        private const int OneSecond = 60; // frames
        private const float FireballSpeed = 150; // pixels per second
        private const float Spread = 0.4f;
        private const float Rounding = 1; // pixels

        // His mouth is half a tile down his left side
        private static readonly Vector2 Mouth = new(0, 32);

        // A tile to his left, in the row his straight fireball flies along
        private const int BlockColumn = 3;
        private const int BlockRow = 2;

        [Fact]
        public void AquamentusPacesHalfAPixelAFrameThreeQuartersOfATileEitherSideOfWhereHeStarted()
        {
            using TestGame game = EnemiesArena.Alone("Aquamentus", Column, Row).PutLinkOutOfReach();
            Vector2 home = RoomLayout.TilePosition(Column, Row);

            Vector2[] track = game.Track(game.TheEnemy(), WatchFrames);

            Assert.All(EnemiesTracks.Moves(track), move => Assert.Equal(PaceSpeed, Math.Abs(move.X)));
            Assert.All(track, at => Assert.Equal(home.Y, at.Y));
            Assert.Equal(home.X - PaceDistance, track.Min(at => at.X));
            Assert.Equal(home.X + PaceDistance, track.Max(at => at.X));
        }

        // A block half a tile to his left: he turns back as soon as he walks into it, a pixel or so in
        [Fact]
        public void HeTurnsBackEarlyWhenHePacesIntoABlock()
        {
            const int NearBlockColumn = 6;
            string[] lines = EnemiesArena.EnemyAndBlock("Aquamentus", Column, Row, NearBlockColumn, BlockRow);
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, lines).PutLinkOutOfReach();
            float blockRight = game.SolidBlockBoxes().Single().Right;

            Vector2[] track = game.Track(game.TheEnemy(), WatchFrames);

            Assert.InRange(track.Min(at => at.X), blockRight - Rounding, blockRight);
            Assert.Equal(RoomLayout.TilePosition(Column, Row).X + PaceDistance, track.Max(at => at.X));
        }

        [Fact]
        public void HeRoarsAsSoonAsHeHasAppearedAndEveryThreeSecondsAfter()
        {
            using TestGame game = EnemiesArena.Alone("Aquamentus", Column, Row).PutLinkOutOfReach();
            int appeared = game.Frame;

            game.Step(WatchFrames);

            int[] roars = [.. game.Sounds.Requests.Where(request => request.IsPlay(Sound.BossScream))
                .Select(request => request.Frame - appeared)];
            Assert.Equal(Enumerable.Range(0, WatchFrames / RoarFrames).Select(roar => 1 + roar * RoarFrames), roars);
        }

        [Fact]
        public void HeBreathesThreeFireballsTwoAndAHalfSecondsAfterAppearingThenEveryThreeAndAHalf()
        {
            using TestGame game = EnemiesArena.Alone("Aquamentus", Column, Row).PutLinkOutOfReach();

            int[] fireballs = game.Record(WatchFrames, () => game.EnemyProjectiles().Length);

            int[] breaths = [.. Enumerable.Range(1, WatchFrames)
                .Where(frame => fireballs[frame] - fireballs[frame - 1] == Fireballs)];
            Assert.Equal(Enumerable.Range(0, breaths.Length).Select(breath => FirstBreath + breath * BreathFrames),
                breaths);
            Assert.Equal((WatchFrames - FirstBreath) / BreathFrames + 1, breaths.Length);
        }

        [Fact]
        public void HisFireballsComeOutOfHisMouthAndFlyLeftInAFanAtOneHundredAndFiftyPixelsASecond()
        {
            using TestGame game = EnemiesArena.Alone("Aquamentus", Column, Row).PutLinkOutOfReach();
            IEnemy boss = game.TheEnemy();
            game.Step(FirstBreath);
            Vector2 mouth = EnemiesProbe.PositionOf(boss) + Mouth;
            Vector2[] start = Corners(game);

            Vector2[] flown = [.. Corners(game.Step(OneSecond)).Zip(start, (end, begin) => end - begin)];

            float firstFrame = FireballSpeed / OneSecond;
            Assert.All(start, corner => Assert.True(Vector2.Distance(mouth, corner) <= firstFrame + Rounding));
            Vector2 fanned = Vector2.Normalize(new Vector2(-1, Spread)) * FireballSpeed;
            Vector2[] expected = [new Vector2(fanned.X, -fanned.Y), new Vector2(-FireballSpeed, 0), fanned];
            Assert.All(expected.Zip(flown),
                pair => Assert.True(Vector2.Distance(pair.First, pair.Second) <= Rounding, $"{pair}"));
        }

        [Fact]
        public void AFireballThatReachesLinkHurtsHimAndIsGone()
        {
            using TestGame game = EnemiesArena.Alone("Aquamentus", Column, Row).PutLinkAt(BlockColumn, Row + 0.5f);
            int hearts = game.Link.Health;

            int[] fireballs = game.Record(FirstBreath + OneSecond + OneSecond, () => game.EnemyProjectiles().Length);

            Assert.Equal(hearts - 1, game.Link.Health);
            Assert.True(game.Sounds.Played(Sound.LinkHurt));
            Assert.Contains(Fireballs - 1, fireballs);
        }

        [Fact]
        public void AFireballThatReachesABlockIsGone()
        {
            string[] lines = EnemiesArena.EnemyAndBlock("Aquamentus", Column, Row, BlockColumn, BlockRow);
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, lines).PutLinkOutOfReach();
            Rectangle block = game.SolidBlockBoxes().Single();

            Rectangle[][] boxes = game.Record(FirstBreath + OneSecond + OneSecond,
                () => game.EnemyProjectiles().Select(EnemiesProbe.HitboxOf).ToArray());

            Assert.All(boxes, frame => Assert.DoesNotContain(frame, box => box.Intersects(block)));
            Assert.Equal(Fireballs - 1, boxes[^1].Length);
        }

        [Fact]
        public void HeRoarsNoMoreOnceHeIsDead()
        {
            using TestGame game = EnemiesArena.Alone("Aquamentus", Column, Row).ArmLink();
            game.HitsToKill(game.TheEnemy(), EnemiesWeapons.Arrow);
            int mark = game.Sounds.Mark();

            game.Step(WatchFrames);

            Assert.False(game.Sounds.PlayedSince(mark, Sound.BossScream));
        }

        // The top-left corners of the fireballs' hitboxes, in the order he breathed them: up, straight, down
        private static Vector2[] Corners(TestGame game) =>
            [.. game.EnemyProjectiles().Select(fireball => EnemiesProbe.HitboxOf(fireball).Location.ToVector2())];
    }
}
