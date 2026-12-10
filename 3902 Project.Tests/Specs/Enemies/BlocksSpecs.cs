using System;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // Each enemy takes up a whole tile of floor, as in the NES, so however it moves it never overlaps a block or the
    // walls (its hitbox is smaller than its tile, and its picture is the size of the tile). One put on a block is
    // pushed off it before it is seen. Keese fly over blocks
    public sealed class BlocksSpecs
    {
        // Thirty seconds of watching, at 60 frames a second
        private const int WatchFrames = 1800;

        // Room 12's floor: rows of blocks with a tile between each, so every enemy keeps bumping into them
        private static readonly string[] Pillars =
        [
            "Floor,............",
            "Floor,.Q.Q.QQ.Q.Q.",
            "Floor,............",
            "Floor,.Q.Q.QQ.Q.Q.",
            "Floor,............",
            "Floor,.Q.Q.QQ.Q.Q.",
            "Floor,............"
        ];

        public static TheoryData<string> Walkers { get; } = ["Stalfos", "Goriya", "BlueGoriya", "Gel", "Zol"];

        public static TheoryData<string> PutOnABlock { get; } = ["Stalfos", "Goriya", "Gel", "Zol"];

        [Theory]
        [MemberData(nameof(Walkers))]
        public void AnEnemyNeverOverlapsABlockOrTheWalls(string kind)
        {
            using TestGame game = AmongThePillars(kind);
            IEnemy enemy = game.TheEnemy();
            Rectangle[] blocks = game.SolidBlockBoxes();

            Rectangle[] tiles = game.Record(WatchFrames, () => TileTakenUp(enemy));

            Assert.All(tiles, tile => Assert.DoesNotContain(blocks, block => block.Intersects(tile)));
            Assert.All(tiles, tile => Assert.True(RoomLayout.FloorBounds.Contains(tile)));
            Assert.True(tiles.Distinct().Count() > RoomLayout.TileSize, "it hardly moved");
        }

        [Fact]
        public void AKeeseFliesOverTheBlocks()
        {
            using TestGame game = AmongThePillars("Keese");
            IEnemy keese = game.TheEnemy();
            Rectangle[] blocks = game.SolidBlockBoxes();

            Rectangle[] hitboxes = game.Record(WatchFrames, () => EnemiesProbe.HitboxOf(keese));

            Assert.Contains(hitboxes, hitbox => blocks.Any(block => block.Intersects(hitbox)));
        }

        // The shortest way off is a whole tile any way; of those, up comes first
        [Theory]
        [MemberData(nameof(PutOnABlock))]
        public void AnEnemyPutOnABlockAppearsOnTheTileAboveIt(string kind)
        {
            const int Column = 6, Row = 3;
            string[] lines = EnemiesArena.EnemyAndBlock(kind, Column, Row, Column, Row);

            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, lines);

            Assert.Equal(RoomLayout.TilePosition(Column, Row - 1), EnemiesProbe.PositionOf(game.TheEnemy()));
        }

        // The enemy in the top-left corner of the room of pillars, and Link out of its reach
        private static TestGame AmongThePillars(string kind) =>
            EnemiesArena.InArena(TestGame.DefaultSeed, [RoomBuilder.Line("Enemy", kind, 0, 0), .. Pillars])
                .PutLinkOutOfReach();

        // The floor an enemy takes up: its hitbox, grown about its middle to a whole tile
        private static Rectangle TileTakenUp(IEnemy enemy)
        {
            Rectangle hitbox = EnemiesProbe.HitboxOf(enemy);
            int width = Math.Max(hitbox.Width, RoomLayout.TileSize);
            int height = Math.Max(hitbox.Height, RoomLayout.TileSize);
            return new Rectangle(hitbox.Center.X - width / 2, hitbox.Center.Y - height / 2, width, height);
        }
    }
}
