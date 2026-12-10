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
    // A dead enemy leaves a burst of light, and once it has gone, sometimes an item where it died: a rupee 25% of the
    // time, a heart 15%, bombs 10%, from the game's random numbers. An enemy carrying an item leaves that instead.
    // Whatever is left lands on clear floor, even if the enemy died over a block
    public sealed class DropSpecs
    {
        private const float Column = 6;
        private const float Row = 3;

        // The burst of light: four pictures, 0.08 seconds each
        private const int BurstFrames = 20;

        private const string Nothing = "nothing";

        // A hundred Keese on one tile, and one bomb
        private const int Crowd = 100;

        // Recorded (seed 1): what the hundred leave. About a quarter, a sixth and a tenth, as the chances say
        private const int CrowdRupees = 23;
        private const int CrowdHearts = 15;
        private const int CrowdBombs = 7;

        // A Stalfos killed with one sword blow as soon as the room has appeared leaves, with each of these seeds:
        public static TheoryData<int, string> Drops { get; } = new()
        {
            { 1, Nothing }, { 6, "BombItem" }, { 7, "Heart" }, { 9, "Rupee" }
        };

        public static TheoryData<int> Seeds { get; } = [1, 6, 7, 9];

        [Theory]
        [MemberData(nameof(Drops))]
        public void AKilledStalfosLeavesARupeeAHeartBombsOrNothing(int seed, string drop)
        {
            using TestGame game = EnemiesArena.Alone("Stalfos", Column, Row, seed).ArmLink();

            game.SwingAt(game.TheEnemy()).Step(BurstFrames);

            Assert.Equal(drop == Nothing ? [] : [drop], game.LabelsOfItemsLying());
        }

        [Fact]
        public void TheDropAppearsOnlyOnceTheBurstOfLightHasGone()
        {
            using TestGame game = EnemiesArena.Alone("Stalfos", Column, Row, seed: 9).ArmLink();
            game.SwingAt(game.TheEnemy());

            int[] lying = game.Record(BurstFrames, () => game.LabelsOfItemsLying().Length);

            Assert.All(lying.Take(BurstFrames), count => Assert.Equal(0, count));
            Assert.Equal(1, lying[BurstFrames]);
        }

        [Fact]
        public void TheDropLiesWhereTheEnemyDied()
        {
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, "Enemy,Stalfos,6,3,Key").ArmLink();
            IEnemy stalfos = game.BoomerangReaches(game.TheEnemy(), magic: false);

            Point died = EnemiesProbe.HitboxOf(stalfos).Center;
            game.SwingAt(stalfos).Step(BurstFrames);

            Assert.Equal(died, game.ItemBoxes().Single().Center);
        }

        [Theory]
        [MemberData(nameof(Seeds))]
        public void AStalfosCarryingAKeyLeavesTheKeyAndNothingElse(int seed)
        {
            using TestGame game = EnemiesArena.InArena(seed, "Enemy,Stalfos,6,3,Key").ArmLink();
            Assert.Empty(game.LabelsOfItemsLying());

            game.SwingAt(game.TheEnemy()).Step(BurstFrames);

            Assert.Equal(["Key"], game.LabelsOfItemsLying());
        }

        // A Keese starts over a block (Keese fly over them), carrying a key, and is killed at once
        [Fact]
        public void AKeeseKilledOverABlockLeavesItsKeyOnTheNearestClearFloor()
        {
            string[] lines = ["Enemy,Keese,6,3,Key", .. RoomBuilder.FloorWith('Q', (int)Column, (int)Row)];
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, lines).ArmLink();
            IEnemy keese = game.TheEnemy();
            Rectangle block = game.SolidBlockBoxes().Single();

            game.SwingAt(keese).Step(BurstFrames);

            Rectangle key = game.ItemBoxes().Single();
            Assert.False(key.Intersects(block));
            Assert.True(RoomLayout.FloorBounds.Contains(key));
            Assert.Equal(block.Left, key.Right);
        }

        [Fact]
        public void OfAHundredKeeseKilledAtOnceAboutAQuarterLeaveRupeesASixthHeartsAndATenthBombs()
        {
            string[] crowd = [.. Enumerable.Repeat(RoomBuilder.Line("Enemy", "Keese", Column, Row), Crowd)];
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, crowd).ArmLink().GiveBombs(1);
            IEnemy first = game.Enemies()[0];

            game.PutLinkBeside(first, Direction.Left).Press(Keys.D3).RetreatFrom(first);
            game.StepUntil(() => game.Room.IsCleared, Crowd).Step(BurstFrames);

            string[] drops = game.LabelsOfItemsLying();
            int Count(string kind) => drops.Count(drop => drop == kind);
            Assert.Equal((CrowdRupees, CrowdHearts, CrowdBombs), (Count("Rupee"), Count("Heart"), Count("BombItem")));
        }

        [Fact]
        public void TheRoomsRewardAppearsWithAChimeOnceTheLastEnemysBurstHasGone()
        {
            using TestGame game = EnemiesArena.InArena(1, "Enemy,Stalfos,6,3", "Reward,Key,2,2").ArmLink();
            int mark = game.Sounds.Mark();
            game.SwingAt(game.TheEnemy());

            string[][] lying = game.Record(BurstFrames, game.LabelsOfItemsLying);

            Assert.All(lying.Take(BurstFrames), items => Assert.Empty(items));
            Assert.Equal(["Key"], lying[BurstFrames]);
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.KeyAppear));
        }
    }
}
