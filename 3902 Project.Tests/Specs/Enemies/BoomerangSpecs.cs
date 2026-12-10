using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Rooms;
using Tests.Support;
using Xunit;
using static Tests.Support.EnemiesWeapons;

namespace Tests.Specs.Enemies
{
    // Link's boomerang stops most enemies in their tracks for two seconds without hurting them, but kills Gels and
    // Keese. The magic boomerang does the same, except to Goriyas and Stalfos, which lose half their full health
    // (rounded up) instead. Neither does anything to Aquamentus
    public sealed class BoomerangSpecs
    {
        private const float Column = 6;
        private const float Row = 3;
        private const float BossColumn = 7.5f;
        private const float BossRow = 2;

        // Two seconds, at 60 frames a second
        private const int StunFrames = 120;

        // Far more than a boomerang thrown from beside an enemy takes to reach it
        private const int MostFramesToReach = 30;

        private const int KnockbackFrames = 8;

        // A while to watch Aquamentus pace after a boomerang bounces off him
        private const int WatchFrames = 30;
        private const float PaceSpeed = 0.5f; // pixels per frame

        // The kinds each boomerang only stops
        public static TheoryData<string, string> Stopped { get; } = new()
        {
            { "Stalfos", Boomerang }, { "Zol", Boomerang }, { "Goriya", Boomerang }, { "BlueGoriya", Boomerang },
            { "Wallmaster", Boomerang }, { "Zol", MagicBoomerang }, { "Wallmaster", MagicBoomerang }
        };

        public static TheoryData<string> KilledByTheBoomerang { get; } = ["Gel", "Keese"];

        // How many magic boomerangs each kind it hurts or kills takes
        public static TheoryData<string, int> MagicBlows { get; } = new()
        {
            { "Stalfos", 1 }, { "Goriya", 2 }, { "BlueGoriya", 2 }, { "Gel", 1 }, { "Keese", 1 }
        };

        public static TheoryData<string> Boomerangs { get; } = [Boomerang, MagicBoomerang];

        [Theory]
        [MemberData(nameof(Stopped))]
        public void ABoomerangStopsAnEnemyForTwoSecondsWithoutHurtingIt(string kind, string weapon)
        {
            using TestGame game = EnemiesArena.Alone(kind, Column, Row).ArmLink();
            IEnemy enemy = game.TheEnemy();
            int? health = EnemiesProbe.HitPointsOf(enemy);
            int mark = game.Sounds.Mark();

            Vector2[] track = game.Track(game.BoomerangReaches(enemy, weapon == MagicBoomerang), StunFrames);

            Assert.All(track, at => Assert.Equal(track[0], at));
            Assert.Equal(health, EnemiesProbe.HitPointsOf(enemy));
            Assert.False(EnemiesProbe.IsFlashing(enemy));
            Assert.Equal(0, EnemiesFights.HitsHeardSince(game, mark));
        }

        [Fact]
        public void AStoppedStalfosWalksOnTheFrameAfterItsTwoSecondsAreUp()
        {
            using TestGame game = EnemiesArena.Alone("Stalfos", Column, Row).ArmLink();

            Vector2[] track = game.Track(game.BoomerangReaches(game.TheEnemy(), magic: false), StunFrames + 1);

            Assert.Equal(StunFrames, EnemiesTracks.FramesUntilItMoves(track));
        }

        [Theory]
        [MemberData(nameof(KilledByTheBoomerang))]
        public void TheBoomerangKillsGelsAndKeese(string kind)
        {
            using TestGame game = EnemiesArena.Alone(kind, Column, Row).ArmLink();
            IEnemy enemy = game.TheEnemy();

            Assert.Equal(1, game.HitsToKill(enemy, Boomerang));
            Assert.True(game.Room.IsCleared);
        }

        [Theory]
        [MemberData(nameof(MagicBlows))]
        public void TheMagicBoomerangKillsGoriyasAndStalfosInHalfTheirHealthGelsAndKeeseAtOnce(string kind, int blows)
        {
            using TestGame game = EnemiesArena.Alone(kind, Column, Row).ArmLink();

            Assert.Equal(blows, game.HitsToKill(game.TheEnemy(), MagicBoomerang));
            Assert.True(game.Room.IsCleared);
        }

        [Theory]
        [MemberData(nameof(Boomerangs))]
        public void NeitherBoomerangDoesAnythingToAquamentus(string weapon)
        {
            using TestGame game = EnemiesArena.Alone("Aquamentus", BossColumn, BossRow).ArmLink();
            IEnemy boss = game.TheEnemy();
            int mark = game.Sounds.Mark();

            Vector2[] track = game.Track(game.BoomerangReaches(boss, weapon == MagicBoomerang), WatchFrames);

            Assert.Equal(6, EnemiesProbe.HitPointsOf(boss));
            Assert.Equal(0, EnemiesFights.HitsHeardSince(game, mark));
            Assert.All(EnemiesTracks.Moves(track), move => Assert.Equal(PaceSpeed, System.Math.Abs(move.X)));
        }

        [Fact]
        public void TheMagicBoomerangKnocksAGoriyaAWholeTileAwayFromWhereItHit()
        {
            using TestGame game = EnemiesArena.Alone("Goriya", Column, Row).ArmLink().GiveMagicBoomerang();
            IEnemy goriya = game.TheEnemy();

            game.PutLinkBeside(goriya, Direction.Left).Press(Microsoft.Xna.Framework.Input.Keys.D2).RetreatFrom(goriya);
            game.StepUntil(() => EnemiesProbe.IsFlashing(goriya), MostFramesToReach);
            Vector2[] track = game.Track(goriya, KnockbackFrames);

            Assert.Equal(1, EnemiesProbe.HitPointsOf(goriya));
            Assert.Equal(track[0] + new Vector2(RoomLayout.TileSize, 0), track[^1]);
        }

        [Fact]
        public void AStoppedStalfosStillHurtsLinkWhenHeWalksIntoIt()
        {
            using TestGame game = EnemiesArena.Alone("Stalfos", Column, Row).ArmLink();
            IEnemy stalfos = game.BoomerangReaches(game.TheEnemy(), magic: false);
            int hearts = game.Link.Health;

            game.PutLinkAtPixel(EnemiesProbe.PositionOf(stalfos)).Step();

            Assert.Equal(hearts - 1, game.Link.Health);
            Assert.True(game.Sounds.Played(Sound.LinkHurt));
        }

        [Fact]
        public void AStoppedGoriyaCanStillBeHurt()
        {
            using TestGame game = EnemiesArena.Alone("Goriya", Column, Row).ArmLink();
            IEnemy goriya = game.BoomerangReaches(game.TheEnemy(), magic: false);

            game.SwingAt(goriya);

            Assert.Equal(2, EnemiesProbe.HitPointsOf(goriya));
        }
    }
}
