using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // A blow that doesn't kill a Zol outright (the sword's, or its wave's) splits it into two Gels, a quarter of a
    // tile either side of where it was, which can't be hurt for a moment. Each lands on the floor, clear of blocks
    public sealed class ZolSpecs
    {
        private const float Column = 5;
        private const float Row = 3;

        // A quarter of a tile
        private const float GelSpacing = RoomLayout.TileSize / 4f; // pixels

        // As after a hit: 0.8 seconds, at 60 frames a second
        private const int GraceFrames = 48;

        // Longer than the burst of light an enemy leaves when it dies, after which its drop appears
        private const int BurstFrames = 30;

        // Far more than a boomerang thrown from beside an enemy takes to reach it
        private const int MostFramesToReach = 30;

        [Fact]
        public void TheSwordSplitsAZolIntoTwoGelsAQuarterTileEitherSideOfIt()
        {
            using TestGame game = EnemiesArena.Alone("Zol", Column, Row).ArmLink();
            IEnemy zol = game.BoomerangReaches(game.TheEnemy(), magic: false);
            Vector2 at = EnemiesProbe.PositionOf(zol);

            game.SwingAt(zol);

            Assert.Equal(["Gel", "Gel"], game.Enemies().Select(Tests.Support.Probe.Labels.Of));
            Assert.Equal([at - new Vector2(GelSpacing, 0), at + new Vector2(GelSpacing, 0)], GelPositions(game));
        }

        [Fact]
        public void SplittingMakesTheHurtCryNotTheDyingOne()
        {
            using TestGame game = EnemiesArena.Alone("Zol", Column, Row).ArmLink();
            int mark = game.Sounds.Mark();

            game.SwingAt(game.TheEnemy());

            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.EnemyHit));
            Assert.Equal(0, game.Sounds.CountPlayedSince(mark, Sound.EnemyDie));
        }

        [Fact]
        public void TheSwordsWaveSplitsAZolToo()
        {
            using TestGame game = EnemiesArena.Alone("Zol", Column, Row).ArmLink();

            game.StrikeWhenHittable(game.TheEnemy(), EnemiesWeapons.SwordWave);

            Assert.Equal(2, game.EnemiesOfKind("Gel").Length);
            Assert.Empty(game.EnemiesOfKind("Zol"));
        }

        [Fact]
        public void TheTwoGelsCantBeHurtForFourFifthsOfASecond()
        {
            using TestGame game = EnemiesArena.Alone("Zol", Column, Row).ArmLink();
            game.SwingAt(game.TheEnemy());
            IEnemy[] gels = game.EnemiesOfKind("Gel");

            Assert.All(gels, gel => Assert.True(EnemiesProbe.IsFlashing(gel)));
            game.Step(GraceFrames - 1);
            Assert.All(gels, gel => Assert.True(EnemiesProbe.IsFlashing(gel)));
            game.Step();
            Assert.All(gels, gel => Assert.False(EnemiesProbe.IsFlashing(gel)));
        }

        [Fact]
        public void AGelThatWouldLandOffTheFloorLandsWhereTheZolWas()
        {
            using TestGame game = EnemiesArena.Alone("Zol", 0, Row).ArmLink();
            IEnemy zol = game.BoomerangReaches(game.TheEnemy(), magic: false);
            Vector2 at = EnemiesProbe.PositionOf(zol);

            game.SwingAt(zol);

            Assert.Equal([at, at + new Vector2(GelSpacing, 0)], GelPositions(game));
        }

        [Fact]
        public void AGelThatLandsOnABlockIsPushedOffItAtOnce()
        {
            string[] lines = [RoomBuilder.Line("Enemy", "Zol", Column, Row), .. RoomBuilder.FloorWith('Q', (int)Column + 1, (int)Row)];
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, lines).ArmLink();
            IEnemy zol = game.TheEnemy();
            game.ThrowBoomerang(zol, Direction.Left)
                .StepUntil(() => game.LinksBoomerang().Intersects(EnemiesProbe.HitboxOf(zol)), MostFramesToReach);
            Vector2 at = EnemiesProbe.PositionOf(zol);

            game.PutLinkBeside(zol, Direction.Left).Hold(Keys.Z).Step();

            Assert.Equal([at - new Vector2(GelSpacing, 0), at], GelPositions(game));
        }

        [Fact]
        public void ASplitZolLeavesNothingBehindAndTheRoomIsntCleared()
        {
            using TestGame game = EnemiesArena.Alone("Zol", Column, Row).ArmLink();

            game.SwingAt(game.TheEnemy()).Step(BurstFrames);

            Assert.Empty(game.ItemsLying());
            Assert.False(game.Room.IsCleared);
        }

        [Fact]
        public void KillingBothGelsClearsTheRoom()
        {
            using TestGame game = EnemiesArena.Alone("Zol", Column, Row).ArmLink();
            game.SwingAt(game.TheEnemy()).WaitForLinkToStand();

            foreach (IEnemy gel in game.EnemiesOfKind("Gel"))
                Assert.Equal(1, game.HitsToKill(gel, EnemiesWeapons.Sword));

            Assert.True(game.Room.IsCleared);
        }

        // Left to right
        private static Vector2[] GelPositions(TestGame game) =>
            game.EnemiesOfKind("Gel").Select(EnemiesProbe.PositionOf).OrderBy(at => at.X).ToArray();
    }
}
