using System;
using System.Linq;
using Audio;
using Interfaces;
using Tests.Support;
using Xunit;
using static Tests.Support.EnemiesWeapons;

namespace Tests.Specs.Enemies
{
    // What one blow does: the damage each weapon takes off, the flash after a blow an enemy survives (when it can't be
    // hurt again), and the cries enemies make when hurt and when killed
    public sealed class DamageSpecs
    {
        private const float Column = 6;
        private const float Row = 3;
        private const float BossColumn = 7.5f;
        private const float BossRow = 2;

        // 0.8 seconds, at 60 frames a second
        private const int FlashFrames = 48;

        // A blue Goriya has 5 health: the sword and its wave take 1, the spin and an arrow 2, a bomb 4, and the
        // magic boomerang half its full health rounded up, 3; the boomerang only stuns it
        public static TheoryData<string, int> BlueGoriyaAfterOneBlow { get; } = new()
        {
            { Sword, 4 }, { SwordWave, 4 }, { Spin, 3 }, { Arrow, 3 }, { Bomb, 1 }, { Boomerang, 5 }, { MagicBoomerang, 2 }
        };

        // Aquamentus has 6; neither boomerang does anything to him
        public static TheoryData<string, int> AquamentusAfterOneBlow { get; } = new()
        {
            { Sword, 5 }, { SwordWave, 5 }, { Spin, 4 }, { Arrow, 4 }, { Bomb, 2 }, { Boomerang, 6 }, { MagicBoomerang, 6 }
        };

        // The enemies that can survive a sword blow, and the cry they give when they do
        public static TheoryData<string, string> Survivors { get; } = new()
        {
            { "Goriya", nameof(Sound.EnemyHit) }, { "BlueGoriya", nameof(Sound.EnemyHit) },
            { "Wallmaster", nameof(Sound.EnemyHit) }, { "Aquamentus", nameof(Sound.BossHit) }
        };

        public static TheoryData<string> SurvivingKinds { get; } = ["Goriya", "BlueGoriya", "Wallmaster", "Aquamentus"];

        // Every kind that can be killed, and the weapon that does it here (the sword only splits a Zol)
        public static TheoryData<string, string> Killable { get; } = new()
        {
            { "Stalfos", Sword }, { "Zol", Arrow }, { "Gel", Sword }, { "Keese", Sword }, { "Goriya", Sword },
            { "BlueGoriya", Sword }, { "Wallmaster", Sword }, { "Aquamentus", Sword }
        };

        [Theory]
        [MemberData(nameof(BlueGoriyaAfterOneBlow))]
        public void OneBlowTakesItsDamageOffABlueGoriya(string weapon, int healthLeft)
        {
            using TestGame game = InArena("BlueGoriya");
            IEnemy goriya = game.TheEnemy();

            game.StrikeWhenHittable(goriya, weapon);

            Assert.Equal(healthLeft, EnemiesProbe.HitPointsOf(goriya));
        }

        [Theory]
        [MemberData(nameof(AquamentusAfterOneBlow))]
        public void OneBlowTakesItsDamageOffAquamentus(string weapon, int healthLeft)
        {
            using TestGame game = InArena("Aquamentus");
            IEnemy boss = game.TheEnemy();

            game.StrikeWhenHittable(boss, weapon);

            Assert.Equal(healthLeft, EnemiesProbe.HitPointsOf(boss));
        }

        [Theory]
        [MemberData(nameof(SurvivingKinds))]
        public void AnEnemyThatSurvivesABlowFlashesAndCantBeHurtForFourFifthsOfASecond(string kind)
        {
            using TestGame game = InArena(kind);
            IEnemy enemy = game.TheEnemy();

            game.SwingAt(enemy);
            int frames = 0;
            while (EnemiesProbe.IsFlashing(enemy) && frames <= FlashFrames)
            {
                game.Step();
                frames++;
            }

            Assert.Equal(FlashFrames, frames);
        }

        [Theory]
        [MemberData(nameof(Survivors))]
        public void AnEnemyThatSurvivesABlowCriesOutAsItIsHurt(string kind, string cry)
        {
            using TestGame game = InArena(kind);
            int mark = game.Sounds.Mark();

            game.SwingAt(game.TheEnemy());

            Assert.Equal([Enum.Parse<Sound>(cry)], game.Sounds.Requests.Skip(mark).Where(IsEnemyCry).Select(Played));
        }

        [Theory]
        [MemberData(nameof(Killable))]
        public void AnEnemyCriesOutOnceAsItDies(string kind, string weapon)
        {
            using TestGame game = InArena(kind);
            int mark = game.Sounds.Mark();

            game.HitsToKill(game.TheEnemy(), weapon);

            Assert.Equal(Sound.EnemyDie, game.Sounds.Requests.Skip(mark).Where(IsEnemyCry).Select(Played).Last());
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.EnemyDie));
        }

        [Fact]
        public void ABlowThatLandsWhileAGoriyaIsFlashingDoesNothing()
        {
            using TestGame game = InArena("Goriya");
            IEnemy goriya = game.TheEnemy();
            game.SwingAt(goriya).WaitForLinkToStand();
            int mark = game.Sounds.Mark();

            game.PutLinkBeside(goriya, EnemiesArena.RoomierSide(goriya)).Press(Microsoft.Xna.Framework.Input.Keys.Z);

            Assert.True(EnemiesProbe.IsFlashing(goriya));
            Assert.Equal(2, EnemiesProbe.HitPointsOf(goriya));
            Assert.Equal(0, EnemiesFights.HitsHeardSince(game, mark));
        }

        private static TestGame InArena(string kind)
        {
            bool boss = kind == "Aquamentus";
            return EnemiesArena.Alone(kind, boss ? BossColumn : Column, boss ? BossRow : Row).ArmLink();
        }

        private static bool IsEnemyCry(SoundRequest request) =>
            request.IsPlay(Sound.EnemyHit) || request.IsPlay(Sound.BossHit) || request.IsPlay(Sound.EnemyDie);

        private static Sound Played(SoundRequest request) => (Sound)request.Argument;
    }
}
