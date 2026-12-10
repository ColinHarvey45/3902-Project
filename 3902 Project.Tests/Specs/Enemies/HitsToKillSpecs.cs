using Tests.Support;
using Xunit;
using static Tests.Support.EnemiesWeapons;

namespace Tests.Specs.Enemies
{
    // How many blows of each of Link's weapons each kind of enemy takes to kill, landed one at a time as a player
    // would, waiting for it to stop flashing between them. Damage: the sword and its wave 1, the spin and an arrow 2,
    // a bomb 4. Health: Stalfos, Gel and Keese 1, Zol 2, Goriya and Wallmaster 3, blue Goriya 5, Aquamentus 6
    public sealed class HitsToKillSpecs
    {
        // Where each enemy starts: the middle of the floor, or for Aquamentus, where he is in his own room
        private const float Column = 6;
        private const float Row = 3;
        private const float BossColumn = 7.5f;
        private const float BossRow = 2;

        public static TheoryData<string, string, int> Blows { get; } = new()
        {
            { "Stalfos", Sword, 1 }, { "Stalfos", SwordWave, 1 }, { "Stalfos", Spin, 1 }, { "Stalfos", Arrow, 1 },
            { "Stalfos", Bomb, 1 },
            { "Zol", Spin, 1 }, { "Zol", Arrow, 1 }, { "Zol", Bomb, 1 },
            { "Gel", Sword, 1 }, { "Gel", SwordWave, 1 }, { "Gel", Spin, 1 }, { "Gel", Arrow, 1 }, { "Gel", Bomb, 1 },
            { "Keese", Sword, 1 }, { "Keese", SwordWave, 1 }, { "Keese", Spin, 1 }, { "Keese", Arrow, 1 },
            { "Keese", Bomb, 1 },
            { "Goriya", Sword, 3 }, { "Goriya", SwordWave, 3 }, { "Goriya", Spin, 2 }, { "Goriya", Arrow, 2 },
            { "Goriya", Bomb, 1 },
            { "BlueGoriya", Sword, 5 }, { "BlueGoriya", SwordWave, 5 }, { "BlueGoriya", Spin, 3 },
            { "BlueGoriya", Arrow, 3 }, { "BlueGoriya", Bomb, 2 },
            { "Wallmaster", Sword, 3 }, { "Wallmaster", SwordWave, 3 }, { "Wallmaster", Spin, 2 },
            { "Wallmaster", Arrow, 2 }, { "Wallmaster", Bomb, 1 },
            { "Aquamentus", Sword, 6 }, { "Aquamentus", SwordWave, 6 }, { "Aquamentus", Spin, 3 },
            { "Aquamentus", Arrow, 3 }, { "Aquamentus", Bomb, 2 }
        };

        [Theory]
        [MemberData(nameof(Blows))]
        public void EachKindOfEnemyDiesToSoManyBlowsOfEachWeapon(string kind, string weapon, int blows)
        {
            bool boss = kind == "Aquamentus";
            using TestGame game = EnemiesArena.Alone(kind, boss ? BossColumn : Column, boss ? BossRow : Row).ArmLink();

            Assert.Equal(blows, game.HitsToKill(game.TheEnemy(), weapon));
            Assert.True(game.Room.IsCleared);
        }
    }
}
