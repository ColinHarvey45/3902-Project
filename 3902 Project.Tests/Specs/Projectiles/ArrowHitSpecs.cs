using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // What stops an arrow: solid blocks (but not the tiles Link walks over), and the first enemy it reaches, which
    // loses 2 health. Link has found the bow in each, with rupees to pay for the arrows
    [Trait("WillChange", "NesItemRules")]
    public sealed class ArrowHitSpecs
    {
        private const int MostFrames = 300;
        private const int MostPixelsAFrame = 4; // an arrow goes 3 1/3 pixels a frame

        // Link on the left of the floor, firing right along a row with a block (or tile) on it further along
        private const int LinkColumn = 2;
        private const int Row = 3;
        private const int BlockColumn = 6;

        // A corridor between two rows of blocks along the row Link fires down, so the enemies in it can only walk
        // along it, and stay in the arrow's way
        private static readonly string[] Corridor =
        [
            .. CollisionsRooms.WalledIn, "Floor,............", "Floor,............", "Floor,QQQQQQQQQQQQ",
            "Floor,............", "Floor,QQQQQQQQQQQQ", "Floor,............", "Floor,............"
        ];

        private const int GoriyaHealth = 3;
        private const int ArrowDamage = 2;

        // A symbol from the Floor lines, or a kind of block, and whether it stops an arrow
        public static TheoryData<string, bool> Blocks { get; } = new()
        {
            { "Q", true }, { "P", true }, { "F", true }, { "D", true }, { "G", true }, { "W", true },
            { "FireBlock", true }, { "S", false }, { "B", false }, { "T", false }, { "L", false }, { "FloorTile", false }
        };

        [Theory]
        [MemberData(nameof(Blocks))]
        public void SolidBlocksStopArrowsAndTheTilesLinkWalksOverDont(string block, bool solid)
        {
            using TestGame game = TestGame.InRoom(
                [.. CollisionsRooms.WalledIn, .. CollisionsRooms.OneBlock(block, BlockColumn, Row)]);
            game.GiveBow().PutLinkAt(LinkColumn, Row).Face(Direction.Right).Press(Keys.D1);

            CollisionsFlight arrow = CollisionsFlight.Newest(game, "Arrow").FollowUntilGone(MostFrames);

            int stoppedAt = solid ? CollisionsProbe.Tile(BlockColumn, Row).Left : CollisionsRooms.FloorEdge(Direction.Right);
            Assert.InRange(CollisionsRooms.GapBefore(arrow.LastBox, Direction.Right, stoppedAt), 0, MostPixelsAFrame);
        }

        [Fact]
        public void AnArrowHurtsOnlyTheFirstEnemyItReachesAndIsUsedUp()
        {
            using TestGame game = TestGame.InRoom([.. Corridor, "Enemy,Goriya,4,3", "Enemy,Goriya,8,3"]).GiveBow();
            CollisionsEnemy nearer = CollisionsEnemy.At(game, 0);
            CollisionsEnemy further = CollisionsEnemy.At(game, 1);
            game.PutLinkAt(0, Row).Face(Direction.Right).Press(Keys.D1);

            CollisionsFlight arrow = CollisionsFlight.Newest(game, "Arrow").FollowUntilGone(MostFrames);

            Assert.Equal(GoriyaHealth - ArrowDamage, nearer.HitPoints);
            Assert.Equal(GoriyaHealth, further.HitPoints);
            Assert.True(arrow.LastBox.Right < further.Box.Left);
            Assert.True(game.Sounds.Played(Sound.EnemyHit));
        }

        [Fact]
        public void AnArrowKillsAStalfosAndGoesNoFurther()
        {
            using TestGame game = TestGame.InRoom([.. Corridor, "Enemy,Stalfos,6,3"]).GiveBow();
            Rectangle stalfos = CollisionsEnemy.At(game, 0).Box;
            game.PutLinkAt(LinkColumn, Row).Face(Direction.Right).Press(Keys.D1);

            CollisionsFlight arrow = CollisionsFlight.Newest(game, "Arrow").FollowUntilGone(MostFrames);

            Assert.True(game.Room.IsCleared);
            Assert.True(game.Sounds.Played(Sound.EnemyDie));
            Assert.True(arrow.LastBox.Left < stalfos.Right);
        }

        // Blade Traps can't be hurt, so an arrow goes straight through one (which shoots out at Link meanwhile)
        [Fact]
        public void AnArrowFliesStraightThroughABladeTrap()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Enemy,BladeTrap,8,3"]).GiveBow();
            game.PutLinkAt(LinkColumn, Row).Face(Direction.Right).Press(Keys.D1);

            CollisionsFlight arrow = CollisionsFlight.Newest(game, "Arrow").FollowUntilGone(MostFrames);

            int gap = CollisionsRooms.GapBefore(arrow.LastBox, Direction.Right, CollisionsRooms.FloorEdge(Direction.Right));
            Assert.InRange(gap, 0, MostPixelsAFrame);
            Assert.Single(game.Room.Enemies);
        }

        // NPCs only stop Link: the arrow carries on past the Old Man to the wall
        [Fact]
        public void AnArrowFliesPastTheOldMan()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Npc,OldMan,6,3"]).GiveBow();
            game.PutLinkAt(LinkColumn, Row).Face(Direction.Right).Press(Keys.D1);

            CollisionsFlight arrow = CollisionsFlight.Newest(game, "Arrow").FollowUntilGone(MostFrames);

            int gap = CollisionsRooms.GapBefore(arrow.LastBox, Direction.Right, CollisionsRooms.FloorEdge(Direction.Right));
            Assert.InRange(gap, 0, MostPixelsAFrame);
        }
    }
}
