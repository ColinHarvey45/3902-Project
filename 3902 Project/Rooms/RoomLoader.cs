using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Enemies;
using Environment;
using Interfaces;
using Items;
using Microsoft.Xna.Framework;
using Npcs;
using Player;
using Projectiles;
using Enemies.Wanderers;
using Enemies.Hoppers;
using Enemies.Bosses;
using Enemies.Traps;

namespace Rooms
{
    // Builds rooms from the CSV files in Levels/. Each line of a room file adds something to the room:
    //   Map,<column>,<row>            where the room is on the dungeon map in the HUD, 1-8 across and 1-8 down, as in
    //                                 the NESMaps map; leave it out for a room that isn't on the map
    //   Door,<wall>,<kind>            the door (or plain wall) filling the gap in that wall, e.g. Door,Up,KeyholeLockedDoor
    //   Floor,<12 symbols>            one row of the 12 x 7 floor, top row first; the symbols are in TileSymbols
    //   Tiles,<16 symbols>            one row of the whole 16 x 11 room, walls included, for a room without the
    //                                 usual walls (the underground passage); same symbols, and '.' is empty black
    //   Block,<kind>,<column>,<row>   e.g. Block,FireBlock,9,0
    //   Enemy,<kind>,<column>,<row>   e.g. Enemy,Stalfos,6,4
    //   Enemy,<kind>,<column>,<row>,<item kind>
    //                                 an enemy carrying an item, which it drops when it dies, e.g. Enemy,Stalfos,6,1,Key
    //   Npc,<kind>,<column>,<row>     e.g. Npc,OldMan,5.5,2
    //   Item,<kind>,<column>,<row>    e.g. Item,Key,5,3
    //   Reward,<kind>,<column>,<row>  an item that appears there once every enemy in the room is dead, e.g. Reward,Key,8.25,6
    //   Warp,<column>,<row>,<room>,<column>,<row>
    //                                 stepping onto that tile takes Link to the room with that file name, where he
    //                                 is put on the second tile, e.g. the stairs: Warp,6,3,Room16_BowPassage,1,-1
    //   SideView                      the room is seen from the side, like the underground passage: Link walks along
    //                                 the bricks, climbs only ladders, and falls (see SideView)
    // Kinds are class names. Columns run 0-11 and rows 0-6 across the floor, and halves like 5.5 are
    // allowed (as are tiles past the floor, like -1, in a room without the usual walls).
    // Blank lines, and lines starting with #, are ignored.
    // projectiles is where Goriya, Aquamentus and the Old Man's fires put what they throw, breathe and shoot
    internal sealed class RoomLoader(ProjectileManager projectiles)
    {
        private const char NothingOnTile = '.';

        // What each symbol on a Floor or Tiles line puts on its tile; '.' leaves the tile as it is
        private static readonly Dictionary<char, Func<Vector2, IBlock>> TileSymbols = new()
        {
            ['Q'] = position => new SquareBlock(position),
            ['P'] = position => new PushableBlock(position),
            ['^'] = position => new PushableBlock(position, Direction.Up),
            ['v'] = position => new PushableBlock(position, Direction.Down),
            ['<'] = position => new PushableBlock(position, Direction.Left),
            ['>'] = position => new PushableBlock(position, Direction.Right),
            ['F'] = position => new FishStatue(position),
            ['D'] = position => new DragonStatue(position),
            ['G'] = position => new BlueGap(position),
            ['B'] = position => new BlackTile(position),
            ['S'] = position => new SandTile(position),
            ['T'] = position => new Stairs(position),
            ['W'] = position => new WhiteBrick(position),
            ['L'] = position => new Ladder(position)
        };

        private static readonly Dictionary<string, Func<Direction, IBlock>> DoorKinds = new()
        {
            [nameof(OpenDoor)] = side => new OpenDoor(side),
            [nameof(KeyholeLockedDoor)] = side => new KeyholeLockedDoor(side),
            [nameof(DiamondLockedDoor)] = side => new DiamondLockedDoor(side),
            [nameof(BombedWallOpening)] = side => new BombedWallOpening(side),
            [nameof(BombableWall)] = side => new BombableWall(side),
            [nameof(Wall)] = side => new Wall(side)
        };

        private readonly Dictionary<string, Func<Vector2, IBlock>> blockKinds = new()
        {
            [nameof(SquareBlock)] = position => new SquareBlock(position),
            [nameof(FishStatue)] = position => new FishStatue(position),
            [nameof(DragonStatue)] = position => new DragonStatue(position),
            [nameof(BlueGap)] = position => new BlueGap(position),
            [nameof(FloorTile)] = position => new FloorTile(position),
            [nameof(BlackTile)] = position => new BlackTile(position),
            [nameof(SandTile)] = position => new SandTile(position),
            [nameof(Stairs)] = position => new Stairs(position),
            [nameof(WhiteBrick)] = position => new WhiteBrick(position),
            [nameof(Ladder)] = position => new Ladder(position),
            [nameof(FireBlock)] = position => new FireBlock(position, projectiles)
        };

        private readonly Dictionary<string, Func<Vector2, IEnemy>> enemyKinds = new()
        {
            [nameof(Stalfos)] = position => new Stalfos(position),
            [nameof(Zol)] = position => new Zol(position),
            [nameof(Gel)] = position => new Gel(position),
            [nameof(Keese)] = position => new Keese(position),
            [nameof(Goriya)] = position => new Goriya(position, projectiles),
            [nameof(BlueGoriya)] = position => new BlueGoriya(position, projectiles),
            [nameof(Wallmaster)] = position => new Wallmaster(position),
            [nameof(BladeTrap)] = position => new BladeTrap(position),
            [nameof(Aquamentus)] = position => new Aquamentus(position, projectiles)
        };

        private static readonly Dictionary<string, Func<Vector2, INpc>> NpcKinds = new()
        {
            [nameof(OldMan)] = position => new OldMan(position)
        };

        private static readonly Dictionary<string, Func<Vector2, IItem>> ItemKinds = new()
        {
            [nameof(Heart)] = position => new Heart(position),
            [nameof(HeartContainer)] = position => new HeartContainer(position),
            [nameof(Rupee)] = position => new Rupee(position),
            [nameof(TriforcePiece)] = position => new TriforcePiece(position),
            [nameof(Fairy)] = position => new Fairy(position),
            [nameof(Key)] = position => new Key(position),
            [nameof(Map)] = position => new Map(position),
            [nameof(Compass)] = position => new Compass(position),
            [nameof(Bow)] = position => new Bow(position),
            [nameof(BoomerangItem)] = position => new BoomerangItem(position),
            [nameof(MagicBoomerangItem)] = position => new MagicBoomerangItem(position),
            [nameof(BombItem)] = position => new BombItem(position),
            [nameof(Clock)] = position => new Clock(position)
        };

        // Every room file in folder, in file-name order, which is the order the rooms are switched through
        public Room[] LoadAll(string folder)
        {
            Room[] rooms = Directory.GetFiles(folder, "*.csv")
                .Order(StringComparer.Ordinal)
                .Select(Load)
                .ToArray();

            if (rooms.Length == 0)
                throw new InvalidDataException($"There are no room files in {folder}");

            return rooms;
        }

        // A mistake in the file stops the game with the file name, the line number and what is wrong
        public Room Load(string path)
        {
            Room room = new(Path.GetFileNameWithoutExtension(path));
            TileGrid floor = new("Floor", RoomLayout.FloorColumns, RoomLayout.FloorRows, RoomLayout.TilePosition);
            TileGrid wholeRoom = new("Tiles", RoomLayout.RoomColumns, RoomLayout.RoomRows, RoomLayout.RoomTilePosition);
            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0 || line.StartsWith('#'))
                    continue;

                try
                {
                    AddLine(room, line.Split(',', StringSplitOptions.TrimEntries), floor, wholeRoom);
                }
                catch (InvalidDataException e)
                {
                    throw new InvalidDataException($"{Path.GetFileName(path)}, line {i + 1}: {e.Message}", e);
                }
            }

            try
            {
                floor.CheckComplete();
                wholeRoom.CheckComplete();
            }
            catch (InvalidDataException e)
            {
                throw new InvalidDataException($"{Path.GetFileName(path)}: {e.Message}", e);
            }

            return room;
        }

        private void AddLine(Room room, string[] fields, TileGrid floor, TileGrid wholeRoom)
        {
            switch (fields[0])
            {
                case "Map":
                    ExpectValues(fields, 2);
                    room.SetMapPosition(ParseMapNumber(fields[1], Room.MapColumns, "column") - 1,
                        ParseMapNumber(fields[2], Room.MapRows, "row") - 1);
                    break;

                case "Door":
                {
                    ExpectValues(fields, 2);
                    Direction side = ParseWall(fields[1]);

                    // Anything but a wall is a doorway, which the pause screen's map shows (a cracked wall once it is
                    // blown open)
                    room.AddDoor(side, Find(DoorKinds, fields[2], "door")(side),
                        isDoorway: fields[2] is not (nameof(Wall) or nameof(BombableWall)));
                    break;
                }

                case "Floor":
                    ExpectValues(fields, 1);
                    floor.AddRow(room, fields[1]);
                    break;

                case "Tiles":
                    ExpectValues(fields, 1);
                    room.RemoveDungeonWalls();
                    wholeRoom.AddRow(room, fields[1]);
                    break;

                case "Block":
                    room.AddBlock(CreateOnTile(blockKinds, fields, "block"));
                    break;

                case "Enemy":
                    AddEnemy(room, fields);
                    break;

                case "Npc":
                    room.AddNpc(CreateOnTile(NpcKinds, fields, "NPC"));
                    break;

                case "Item":
                    room.AddItem(CreateOnTile(ItemKinds, fields, "item"));
                    break;

                case "Reward":
                    room.AddReward(CreateOnTile(ItemKinds, fields, "item"));
                    break;

                case "Warp":
                    room.AddWarp(ParseWarp(fields));
                    break;

                case "SideView":
                    ExpectValues(fields, 0);
                    room.ViewFromTheSide();
                    break;

                default:
                    throw new InvalidDataException(
                        $"'{fields[0]}' isn't a kind of line (Map, Door, Floor, Tiles, Block, Enemy, Npc, Item, Reward, Warp or SideView)");
            }
        }

        // Reads a grid of tile symbols one line at a time (the Floor lines, or the Tiles lines), and checks
        // that a room has either none of those lines or all of them, each the right length.
        // tilePosition turns a column and row in the grid into a position on screen
        private sealed class TileGrid(string lineKind, int columns, int rows, Func<float, float, Vector2> tilePosition)
        {

            private int rowsRead;

            public void AddRow(Room room, string symbols)
            {
                if (rowsRead == rows)
                    throw new InvalidDataException($"a room has only {rows} {lineKind} lines");

                if (symbols.Length != columns)
                    throw new InvalidDataException(
                        $"a {lineKind} line needs {columns} symbols, one per tile, but has {symbols.Length}");

                for (int column = 0; column < columns; column++)
                {
                    if (symbols[column] == NothingOnTile)
                        continue;

                    if (!TileSymbols.TryGetValue(symbols[column], out Func<Vector2, IBlock> create))
                        throw new InvalidDataException($"'{symbols[column]}' isn't a tile symbol");

                    room.AddBlock(create(tilePosition(column, rowsRead)));
                }

                rowsRead++;
            }

            public void CheckComplete()
            {
                if (rowsRead is not 0 && rowsRead != rows)
                    throw new InvalidDataException($"has {rowsRead} {lineKind} lines, but a room needs all {rows} or none");
            }

        }

        // An Enemy line, which may end with the kind of item the enemy carries
        private void AddEnemy(Room room, string[] fields)
        {
            const int CarriedItem = 4;
            bool carries = fields.Length == CarriedItem + 1;
            IEnemy enemy = CreateOnTile(enemyKinds, carries ? fields[..CarriedItem] : fields, "enemy");
            room.AddEnemy(enemy);

            if (carries)
                room.GiveItemTo(enemy, Find(ItemKinds, fields[CarriedItem], "item")(Vector2.Zero));
        }

        // A Block, Enemy, Npc, Item or Reward line: its kind, then the column and row of its top-left corner
        private static T CreateOnTile<T>(Dictionary<string, Func<Vector2, T>> kinds, string[] fields, string description)
        {
            const int Kind = 1, Column = 2, Row = 3;
            ExpectValues(fields, Row);
            Func<Vector2, T> create = Find(kinds, fields[Kind], description);

            return create(RoomLayout.TilePosition(ParseNumber(fields[Column]), ParseNumber(fields[Row])));
        }

        // A Warp line: the tile Link steps onto, the room it takes him to, and the tile he arrives on there.
        // Whether that room exists is checked once every room has been loaded
        private static Warp ParseWarp(string[] fields)
        {
            const int Column = 1, Row = 2, Destination = 3, ArrivalColumn = 4, ArrivalRow = 5;
            ExpectValues(fields, ArrivalRow);
            Vector2 tile = RoomLayout.TilePosition(ParseNumber(fields[Column]), ParseNumber(fields[Row]));
            Rectangle area = new((int)tile.X, (int)tile.Y, RoomLayout.TileSize, RoomLayout.TileSize);
            Vector2 arrival = RoomLayout.TilePosition(ParseNumber(fields[ArrivalColumn]), ParseNumber(fields[ArrivalRow]));

            return new Warp(area, fields[Destination], arrival);
        }

        private static T Find<T>(Dictionary<string, T> kinds, string name, string description)
        {
            return kinds.TryGetValue(name, out T found)
                ? found
                : throw new InvalidDataException($"'{name}' isn't a kind of {description}");
        }

        private static void ExpectValues(string[] fields, int count)
        {
            if (fields.Length - 1 != count)
                throw new InvalidDataException($"{fields[0]} lines need {count} values after '{fields[0]}', but this one has {fields.Length - 1}");
        }

        private static float ParseNumber(string text)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float number)
                ? number
                : throw new InvalidDataException($"'{text}' isn't a number");
        }

        // A whole number from 1 to largest, for a column or row on the dungeon map
        private static int ParseMapNumber(string text, int largest, string description)
        {
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) || number < 1 || number > largest)
                throw new InvalidDataException($"'{text}' isn't a map {description} (1 to {largest})");

            return number;
        }

        private static Direction ParseWall(string text)
        {
            return Enum.TryParse(text, out Direction wall) && Enum.IsDefined(wall)
                ? wall
                : throw new InvalidDataException($"'{text}' isn't a wall (Up, Down, Left or Right)");
        }
    }
}
