using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.Rooms
{
    // A room's rewards (most of the keys, the boomerangs and the heart container) appear, with the NES's chime,
    // once every enemy that can be killed is dead and the last one's burst of light has gone; on the tile the
    // room file gives, or the nearest clear floor to it. Blade Traps don't hold them back
    public sealed class RewardSpecs
    {
        // A dying enemy's burst of light lasts this long, from the frame it is gone from the room
        private const int BurstFrames = 20;
        private const int MostFramesToReward = 60;

        // Items are 8 x 16 on the sheet, so their middle is this far in from their top-left corner
        private static readonly Vector2 HalfAnItem = new(16, 32);

        // A spec room's reward, on floor tile (2, 2); and one over a square block on tile (5, 3), which appears to
        // its left, the nearest clear floor
        private const float RewardColumn = 2, RewardRow = 2;
        private const int BlockColumn = 5, BlockRow = 3;
        private static readonly Vector2 BesideTheBlock = new(432, 576);
        private static readonly string[] RewardAlone = ["Reward,Key,2,2"];
        private static readonly string[] RewardAndBladeTrap = ["Reward,Key,2,2", "Enemy,BladeTrap,0,0"];
        private static readonly string[] RewardOverABlock =
            [.. RoomBuilder.FloorWith('Q', BlockColumn, BlockRow), "Reward,Key,5,3"];

        // Each room with a reward, the reward, and the middle of where it appears in screen pixels: on its tile,
        // except the heart container, whose tile overlaps a block
        public static TheoryData<string, string, float, float> Rewards { get; } = new()
        {
            { "Room02_KeeseWest", "Key", 672, 768 },
            { "Room05_StalfosKey", "Key", 544, 448 },
            { "Room11_Boomerang", "BoomerangItem", 544, 464 },
            { "Room14_GoriyaKey", "Key", 544, 448 },
            { "Room17_Aquamentus", "HeartContainer", 784, 576 },
            { "Room19_BlueGoriyas", "MagicBoomerangItem", 512, 576 }
        };

        [Theory]
        [MemberData(nameof(Rewards))]
        public void ARoomsRewardAppearsWithAChimeOnceItIsCleared(string room, string reward, float x, float y)
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(room).WaitForRoomToAppear();
            Assert.Null(Find(game, reward));
            int mark = game.Sounds.Mark();

            game.KillEveryEnemy().StepUntil(() => Find(game, reward) != null, MostFramesToReward);

            Assert.Equal(new Vector2(x, y), Find(game, reward).Collider.GetCollider().Center.ToVector2());
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.KeyAppear));
        }

        [Fact]
        public void TheRewardWaitsForTheLastEnemysBurstOfLightToGo()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo("Room02_KeeseWest").WaitForRoomToAppear();
            IEnemy last = game.Room.Enemies[^1];
            foreach (IEnemy enemy in game.Room.Enemies.Take(game.Room.Enemies.Count - 1).ToList())
                game.Kill(enemy);

            game.Step(BurstFrames + MostFramesToReward);
            Assert.Null(Find(game, "Key"));

            game.Kill(last).Step().Step(BurstFrames - 1);
            Assert.Null(Find(game, "Key"));

            game.Step();
            Assert.NotNull(Find(game, "Key"));
        }

        [Fact]
        public void ARewardInARoomWithNoEnemiesAppearsOnTheFirstFrame()
        {
            using TestGame game = TestGame.InRoom(RewardAlone);
            Assert.Empty(game.Room.Items);

            game.Step();

            Assert.Equal(RoomLayout.TilePosition(RewardColumn, RewardRow) + HalfAnItem, Middle(Find(game, "Key")));
            Assert.Contains(game.Sounds.InFrame(game.Frame), request => request.IsPlay(Sound.KeyAppear));
        }

        [Fact]
        public void BladeTrapsDontHoldBackARoomsReward()
        {
            using TestGame game =
                TestGame.WithRooms(TestGame.DefaultSeed, new SpecRoom(SpecRoom.DefaultName, RewardAndBladeTrap));

            game.JumpTo(SpecRoom.DefaultName).Step();

            Assert.NotNull(Find(game, "Key"));
        }

        [Fact]
        public void ARewardListedOverABlockAppearsOnTheNearestClearFloor()
        {
            using TestGame game = TestGame.InRoom(RewardOverABlock);

            game.Step();

            Assert.Equal(BesideTheBlock, Middle(Find(game, "Key")));
        }

        // Once picked up it is gone for good: coming back doesn't bring it again
        [Fact]
        public void ARewardIsGivenOnlyOnce()
        {
            using TestGame game = TestGame.InRoom(RewardAlone);
            game.Step().PutLinkAt(RewardColumn, RewardRow).Step();
            Assert.Equal(1, game.Link.Inventory.Keys);

            game.JumpTo("Room01_Entrance").JumpTo(SpecRoom.DefaultName).Step();

            Assert.Null(Find(game, "Key"));
        }

        private static IItem Find(TestGame game, string label)
        {
            return game.Room.Items.FirstOrDefault(item => Labels.Of(item) == label);
        }

        private static Vector2 Middle(IItem item) => item.Collider.GetCollider().Center.ToVector2();
    }
}
