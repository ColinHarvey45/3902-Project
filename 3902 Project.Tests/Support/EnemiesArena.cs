using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Rooms;

namespace Tests.Support
{
    // An empty room for fighting enemies in, and Link put where a blow will reach one. The bow and the boomerang lie
    // in it, for Link to pick up before he uses them (as the NES will make him), and he gets rupees for his arrows
    internal static class EnemiesArena
    {
        // How far Link's hitbox stays off an enemy's when he stands beside it: close enough for his sword to reach,
        // too far for it to touch him before his blow lands
        public const int Gap = 4; // pixels

        // Where the bow and the boomerang lie, in the bottom corners, out of the enemies' way
        private const float BowColumn = 0;
        private const float BoomerangColumn = RoomLayout.FloorColumns - 1;
        private const float ItemRow = RoomLayout.FloorRows - 1;

        // Link's hitbox is 12 x 12 sheet pixels, 2 in from the edges of his tile
        private const int LinkInset = 8; // pixels
        private const int LinkHitbox = 48; // pixels
        private const float HalfTile = RoomLayout.TileSize / 2f;

        private const int MostRupees = 99;

        // The middle of the bottom wall
        private const float DoorwayColumn = (RoomLayout.FloorColumns - 1) / 2f;

        // The room's lines: the lines given (its enemies, and any floor), and the bow and the boomerang
        public static string[] RoomWith(params string[] lines)
        {
            return
            [
                .. lines,
                RoomBuilder.Line("Item", "Bow", BowColumn, ItemRow),
                RoomBuilder.Line("Item", "BoomerangItem", BoomerangColumn, ItemRow)
            ];
        }

        // Link in a room with just that enemy on that floor tile, its smoke cleared
        public static TestGame Alone(string kind, float column, float row, int seed = TestGame.DefaultSeed)
        {
            return InArena(seed, RoomBuilder.Line("Enemy", kind, column, row));
        }

        // The lines for one enemy, on that floor tile, and a square block on another
        public static string[] EnemyAndBlock(string kind, float column, float row, int blockColumn, int blockRow)
        {
            return [RoomBuilder.Line("Enemy", kind, column, row), .. RoomBuilder.FloorWith('Q', blockColumn, blockRow)];
        }

        // Link in an arena made of those lines, its smoke cleared
        public static TestGame InArena(int seed, params string[] lines)
        {
            return TestGame.InRoom(seed, RoomWith(lines));
        }

        // Picks up the bow and the boomerang (walking onto each, a frame apiece), and takes a purse of rupees
        public static TestGame ArmLink(this TestGame game)
        {
            Vector2 back = game.Link.Position;
            game.PutLinkAt(BowColumn, ItemRow).Step().PutLinkAt(BoomerangColumn, ItemRow).Step();
            game.Link.PlaceAt(back);
            return game.GiveRupees(MostRupees);
        }

        // Link in the gap in the bottom wall of a room with no door there, below the floor, where no enemy can
        // reach him (though a Wallmaster comes out for him, as he is by a wall)
        public static TestGame PutLinkOutOfReach(this TestGame game)
        {
            return game.PutLinkAt(DoorwayColumn, RoomLayout.FloorRows);
        }

        // Link's top-left corner exactly there, in screen pixels
        public static TestGame PutLinkAtPixel(this TestGame game, Vector2 topLeft)
        {
            game.Link.PlaceAt(topLeft);
            return game;
        }

        // Link level with the enemy's middle, his hitbox Gap pixels off its hitbox on the given side, facing it
        public static TestGame PutLinkBeside(this TestGame game, IEnemy enemy, Direction side)
        {
            Rectangle box = EnemiesProbe.HitboxOf(enemy);
            Vector2 middle = box.Center.ToVector2();
            Vector2 topLeft = side switch
            {
                Direction.Left => new Vector2(box.Left - Gap - LinkHitbox - LinkInset, middle.Y - HalfTile),
                Direction.Right => new Vector2(box.Right + Gap - LinkInset, middle.Y - HalfTile),
                Direction.Up => new Vector2(middle.X - HalfTile, box.Top - Gap - LinkHitbox - LinkInset),
                _ => new Vector2(middle.X - HalfTile, box.Bottom + Gap - LinkInset)
            };

            return game.PutLinkAtPixel(topLeft).Face(side.Opposite());
        }

        // Link level with the enemy's middle, tiles away from it (middle to middle) on the given side, facing it
        public static TestGame PutLinkAway(this TestGame game, IEnemy enemy, Direction side, float tiles)
        {
            Vector2 middle = EnemiesProbe.HitboxOf(enemy).Center.ToVector2();
            Vector2 linkMiddle = middle + side.ToVector() * tiles * RoomLayout.TileSize;
            return game.PutLinkAtPixel(linkMiddle - new Vector2(HalfTile)).Face(side.Opposite());
        }

        // Whether Link's whole tile would be on the floor with its top-left corner there
        public static bool FitsOnFloor(Vector2 topLeft)
        {
            Rectangle tile = new(topLeft.ToPoint(), new Point(RoomLayout.TileSize));
            return RoomLayout.FloorBounds.Contains(tile);
        }

        // The side of the enemy (left or right) with more floor beyond it
        public static Direction RoomierSide(IEnemy enemy)
        {
            Rectangle floor = RoomLayout.FloorBounds;
            Rectangle box = EnemiesProbe.HitboxOf(enemy);
            return box.Left - floor.Left > floor.Right - box.Right ? Direction.Left : Direction.Right;
        }

        // Whether the enemy is all on the floor (not half in the wall, as a Wallmaster coming out is)
        public static bool IsOnFloor(IEnemy enemy)
        {
            Rectangle box = EnemiesProbe.HitboxOf(enemy);
            return !box.IsEmpty && RoomLayout.FloorBounds.Contains(box);
        }
    }
}
