using System.IO;
using System.Linq;
using CSE_3902_Project;
using Interfaces;
using Player;
using Projectiles;
using Rooms;
using static System.FormattableString;

namespace Tests.Support
{
    // Builds a room, or one thing in a room, from room-file lines (see the top of Rooms/RoomLoader.cs) through the
    // game's own RoomLoader, so the specs never call the constructors of rooms, enemies, items or blocks, which the
    // refactor may change. The lines go into a file of their own in a new temporary folder, deleted once loaded.
    // The random numbers start again from TestGame.DefaultSeed for each room, so its enemies wander the same way every
    // run. The room hasn't been entered, so its enemies are there at once, with no smoke; update it with a GameClock
    internal static class RoomBuilder
    {
        // What a room built here is called (its file name, without .csv)
        public const string RoomName = "SpecRoom";

        private const char EmptyTile = '.';

        public static Room Load(params string[] lines)
        {
            return LoadWithProjectiles(lines).Room;
        }

        // The room, and where its Goriyas, Aquamentus and fires put what they throw, breathe and shoot
        public static (Room Room, ProjectileManager Projectiles) LoadWithProjectiles(params string[] lines)
        {
            GameRandom.Reseed(TestGame.DefaultSeed);
            ProjectileManager projectiles = new();
            DirectoryInfo folder = Directory.CreateTempSubdirectory();
            try
            {
                string path = Path.Combine(folder.FullName, RoomName + ".csv");
                File.WriteAllLines(path, lines);
                return (new RoomLoader(projectiles).Load(path), projectiles);
            }
            finally
            {
                folder.Delete(recursive: true);
            }
        }

        // One thing, alone in a room, by its kind (class name) and the floor tile of its top-left corner
        public static IEnemy Enemy(string kind, float column, float row)
        {
            return Load(Line("Enemy", kind, column, row)).Enemies.Single();
        }

        public static IItem Item(string kind, float column, float row)
        {
            return Load(Line("Item", kind, column, row)).Items.Single();
        }

        public static IBlock Block(string kind, float column, float row)
        {
            return Load(Line("Block", kind, column, row)).Blocks.Single();
        }

        public static INpc Npc(string kind, float column, float row)
        {
            return Load(Line("Npc", kind, column, row)).Npcs.Single();
        }

        public static IBlock Door(Direction side, string kind)
        {
            return Load(Invariant($"Door,{side},{kind}")).DoorOn(side);
        }

        // The block a floor symbol (e.g. 'P', a pushable block) puts on that floor tile
        public static IBlock Tile(char symbol, int column, int row)
        {
            return Load(FloorWith(symbol, column, row)).Blocks.Single();
        }

        // An Enemy, Item, Block, Npc or Reward line, e.g. Line("Enemy", "Stalfos", 6.5f, 4) is "Enemy,Stalfos,6.5,4"
        public static string Line(string lineKind, string kind, float column, float row)
        {
            return Invariant($"{lineKind},{kind},{column},{row}");
        }

        // All seven Floor lines, empty but for symbol on one tile
        public static string[] FloorWith(char symbol, int column, int row)
        {
            string empty = new(EmptyTile, RoomLayout.FloorColumns);
            char[] tiles = empty.ToCharArray();
            tiles[column] = symbol;
            string withSymbol = new(tiles);

            return Enumerable.Range(0, RoomLayout.FloorRows)
                .Select(each => "Floor," + (each == row ? withSymbol : empty))
                .ToArray();
        }
    }
}
