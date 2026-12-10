using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // Walls and solid blocks stop enemies: each takes up a whole tile of floor, as in the NES, so it never overlaps
    // a block, and a blow that would knock it into one stops short. Keese fly over blocks, and Wallmasters come out
    // of the walls
    public sealed class EnemyBlockedSpecs
    {
        private const int TenSeconds = 600; // frames
        private const int GoriyaHealth = 3;
        private const int Knockback = 64; // pixels: a tile
        private const int KnockbackFrames = 8; // at 8 pixels a frame
        private const int Wandered = 1; // pixels: an enemy walks a pixel in the frame it is hit

        // A Goriya on the tile in front of Link, in reach of his sword
        private const int LinkColumn = 5;
        private const int GoriyaColumn = 6;
        private const int Row = 3;
        private static readonly string GoriyaInFrontOfLink = RoomBuilder.Line("Enemy", "Goriya", GoriyaColumn, Row);

        // Blocks dotted about the floor, a tile apart
        private static readonly string[] Dotted =
        [
            "Floor,............", "Floor,.Q..Q..Q..Q.", "Floor,............", "Floor,.Q..Q..Q..Q.",
            "Floor,............", "Floor,.Q..Q..Q..Q.", "Floor,............"
        ];

        public static TheoryData<string> Walkers { get; } = new() { "Stalfos", "Goriya", "Gel", "Zol", "Aquamentus" };

        // Ten seconds of wandering among the blocks, with Link out of everyone's way, and the floor each takes up
        // never overlaps one, nor leaves the floor
        [Theory]
        [MemberData(nameof(Walkers))]
        public void AnEnemyNeverOverlapsABlock(string kind)
        {
            using TestGame game = InDottedRoom(kind);
            CollisionsEnemy enemy = CollisionsEnemy.At(game, 0);

            for (int frame = 0; frame < TenSeconds; frame++)
            {
                game.Step();
                Assert.DoesNotContain(BlockTiles(), block => block.Intersects(enemy.Tile));
                Assert.True(RoomLayout.FloorBounds.Contains(enemy.Tile));
            }
        }

        [Fact]
        public void KeeseFlyOverBlocks()
        {
            using TestGame game = InDottedRoom("Keese");
            CollisionsEnemy keese = CollisionsEnemy.At(game, 0);

            game.StepUntil(() => BlockTiles().Any(block => block.Intersects(keese.Tile)), TenSeconds);
        }

        // Link walks along the left wall, and one comes out of the wall to creep along it
        [Fact]
        public void AWallmasterComesOutOfTheWall()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Enemy,Wallmaster,0,0"]);
            CollisionsEnemy wallmaster = CollisionsEnemy.At(game, 0);
            game.PutLinkAt(0, 3);

            game.StepUntil(() => !wallmaster.IsHidden, TenSeconds);

            Assert.False(RoomLayout.FloorBounds.Intersects(wallmaster.Box));
        }

        [Fact]
        public void ABlowKnocksAnEnemyATileBack()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, GoriyaInFrontOfLink]);
            CollisionsEnemy goriya = CollisionsEnemy.At(game, 0);
            int startX = goriya.Box.X;

            game.PutLinkAt(LinkColumn, Row).Face(Direction.Right).Hold(Keys.Z).Step(1 + KnockbackFrames);

            Assert.Equal(GoriyaHealth - 1, goriya.HitPoints);
            Assert.InRange(goriya.Box.X - startX, Knockback - Wandered, Knockback + Wandered);
        }

        // It is pushed straight back out of the block, so it stays on its tile
        [Fact]
        public void AnEnemyKnockedTowardsABlockStopsAtIt()
        {
            using TestGame game = TestGame.InRoom(
                [.. CollisionsRooms.WalledIn, .. RoomBuilder.FloorWith('Q', GoriyaColumn + 1, Row), GoriyaInFrontOfLink]);
            CollisionsEnemy goriya = CollisionsEnemy.At(game, 0);
            int startX = goriya.Box.X;

            game.PutLinkAt(LinkColumn, Row).Face(Direction.Right).Hold(Keys.Z).Step(2);

            Assert.Equal(GoriyaHealth - 1, goriya.HitPoints);
            Assert.Equal(startX, goriya.Box.X);
        }

        // An enemy alone among the blocks, near the top-left corner, and Link far outside the room, where nothing can
        // reach him
        private static TestGame InDottedRoom(string kind)
        {
            TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, .. Dotted, RoomBuilder.Line("Enemy", kind, 2, 2)]);
            game.PutLinkHitboxAt(new Point(-RoomLayout.Bounds.Width, -RoomLayout.Bounds.Height));
            return game;
        }

        // The tile of every block on the Dotted floor
        private static IEnumerable<Rectangle> BlockTiles()
        {
            return Dotted.SelectMany((line, row) => line.Split(',')[1].Select((symbol, column) => (symbol, column))
                .Where(tile => tile.symbol == 'Q')
                .Select(tile => CollisionsProbe.Tile(tile.column, row)));
        }
    }
}
