using System.Linq;
using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // Link's boomerang and the enemies it reaches: it turns back from the first one, which it stuns for two seconds,
    // except that it kills Gels and Keese and bounces off Aquamentus. The magic one hurts Goriyas and Stalfos instead
    public sealed class BoomerangHitSpecs
    {
        private const int MostFrames = 600;
        private const float OutPixels = 375; // how far it goes in a second and a half if it hits nothing
        private const int AquamentusHealth = 6;

        // It goes 4 1/6 pixels a frame, so it is at most that far into whatever turns it back
        private const int MostPixelsAFrame = 5;

        // How long an enemy the boomerang reaches stays still, from the frame it is reached: two seconds
        private const int StunnedFrames = 120;

        // A corridor between two rows of blocks along the row Link throws down, so the enemies in it can only walk
        // along it, and stay in the boomerang's way
        private const int Row = 3;
        private static readonly string[] Corridor =
        [
            .. CollisionsRooms.WalledIn, "Floor,............", "Floor,............", "Floor,QQQQQQQQQQQQ",
            "Floor,............", "Floor,QQQQQQQQQQQQ", "Floor,............", "Floor,............"
        ];

        // An enemy in the boomerang's way, and its health once the magic boomerang has reached it (0: it died)
        public static TheoryData<string, int> MagicHits { get; } = new()
        {
            { "Goriya", 1 }, { "BlueGoriya", 2 }, { "Stalfos", 0 }, { "Gel", 0 }
        };

        public static TheoryData<string> KilledByTheBoomerang { get; } = new() { "Gel", "Keese" };

        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void ItStunsAStalfosForTwoSecondsAndTurnsBack()
        {
            using TestGame game = TestGame.InRoom([.. Corridor, "Enemy,Stalfos,4,3"]);
            CollisionsEnemy stalfos = CollisionsEnemy.At(game, 0);
            game.GiveBoomerang().PutLinkAt(0, Row).Face(Direction.Right).Press(Keys.D2);
            CollisionsFlight boomerang = CollisionsFlight.Newest(game, "Boomerang");

            game.StepUntil(() => boomerang.LastBox.Intersects(stalfos.Box), MostFrames);
            Rectangle stunnedAt = stalfos.Box;
            Assert.True(boomerang.IsFlying);

            game.Step(StunnedFrames);
            Assert.Equal(stunnedAt, stalfos.Box);
            Assert.False(boomerang.IsFlying);
            game.Step();
            Assert.NotEqual(stunnedAt, stalfos.Box);
            Assert.True(stalfos.IsInRoom);
        }

        [Theory]
        [MemberData(nameof(KilledByTheBoomerang))]
        [Trait("WillChange", "NesItemRules")]
        public void ItKillsGelsAndKeese(string kind)
        {
            using TestGame game = TestGame.InRoom([.. Corridor, RoomBuilder.Line("Enemy", kind, 3, Row)]);
            game.GiveBoomerang().PutLinkAt(0, Row).Face(Direction.Right).Press(Keys.D2);

            game.StepUntil(() => game.Room.IsCleared, MostFrames);

            Assert.True(game.Sounds.Played(Sound.EnemyDie));
        }

        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void ItBouncesOffAquamentus()
        {
            BouncesOffAquamentus(magic: false);
        }

        [Fact]
        public void TheMagicBoomerangBouncesOffAquamentusToo()
        {
            BouncesOffAquamentus(magic: true);
        }

        [Theory]
        [MemberData(nameof(MagicHits))]
        public void TheMagicBoomerangHurtsGoriyasAndStalfosByHalfTheirHealth(string kind, int healthLeft)
        {
            using TestGame game = TestGame.InRoom([.. Corridor, RoomBuilder.Line("Enemy", kind, 4, Row)]);
            CollisionsEnemy enemy = CollisionsEnemy.At(game, 0);
            game.GiveMagicBoomerang().PutLinkAt(0, Row).Face(Direction.Right).Press(Keys.D2);

            CollisionsFlight.Newest(game, "Boomerang").FollowUntilGone(MostFrames);

            Assert.Equal(healthLeft, enemy.IsInRoom ? enemy.HitPoints : 0);
        }

        // It only turns back when it hits something, which with nothing in the way is the wall on the far side
        [Fact]
        public void TheMagicBoomerangFliesRightAcrossTheRoom()
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            Point middle = game.GiveMagicBoomerang().PutLinkAt(0, 1).Face(Direction.Right).LinkHitbox().Center;
            game.Press(Keys.D2);

            CollisionsFlight boomerang = CollisionsFlight.Newest(game, "Boomerang").FollowUntilGone(MostFrames);

            Assert.True(boomerang.Boxes.Max(box => box.Center.X) - middle.X > OutPixels);
            int deepest = boomerang.Boxes.Min(box => CollisionsRooms.GapBefore(box, Direction.Right, CollisionsRooms.FloorEdge(Direction.Right)));
            Assert.InRange(deepest, -MostPixelsAFrame, -1);
        }

        private static void BouncesOffAquamentus(bool magic)
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Enemy,Aquamentus,5,2.5"]);
            CollisionsEnemy aquamentus = CollisionsEnemy.At(game, 0);
            if (magic)
                game.GiveMagicBoomerang();
            else
                game.GiveBoomerang();
            Point middle = game.PutLinkAt(0, Row).Face(Direction.Right).LinkHitbox().Center;
            game.Press(Keys.D2);

            CollisionsFlight boomerang = CollisionsFlight.Newest(game, "Boomerang");
            game.StepUntil(() => boomerang.LastBox.Intersects(aquamentus.Box), MostFrames);
            int reachedAt = boomerang.LastBox.Center.X;
            boomerang.FollowUntilGone(MostFrames);

            // It came back from where it reached him, well short of where it turns back on its own
            Assert.Equal(reachedAt, boomerang.Boxes.Max(box => box.Center.X));
            Assert.True(reachedAt - middle.X < OutPixels);
            Assert.Equal(AquamentusHealth, aquamentus.HitPoints);
            Assert.False(game.Sounds.Played(Sound.BossHit));
        }
    }
}
