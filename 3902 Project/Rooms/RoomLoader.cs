using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Environment;
using Interfaces;
using Microsoft.Xna.Framework;
using Player;
using Projectiles;
using static Rooms.RoomFileFields;

namespace Rooms
{
    // Builds rooms from the CSV files in Levels/. Each line of a room file adds something to the room:
    //   Map,<column>,<row>            where the room is on the dungeon map in the HUD, 1-8 across and 1-8 down, as in
    //                                 the NESMaps map; leave it out for a room that isn't on the map
    //   Door,<wall>,<kind>            the door (or plain wall) filling the gap in that wall, e.g. Door,Up,KeyholeLockedDoor
    //   Floor,<12 symbols>            one row of the 12 x 7 floor, top row first; the symbols are in TileGrid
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
    // Kinds are class names, listed in RoomObjectKinds. Columns run 0-11 and rows 0-6 across the floor, and halves
    // like 5.5 are allowed (as are tiles past the floor, like -1, in a room without the usual walls).
    // Blank lines, and lines starting with #, are ignored.
    internal sealed class RoomLoader
    {
        private readonly RoomObjectKinds kinds;

        // What each kind of line adds to the room being loaded
        private readonly Dictionary<string, Action<RoomBeingLoaded, string[]>> lineReaders;

        // projectiles is where Goriya, Aquamentus and the Old Man's fires put what they throw, breathe and shoot
        public RoomLoader(ProjectileManager projectiles)
        {
            kinds = new RoomObjectKinds(projectiles);
            lineReaders = new()
            {
                ["Map"] = ReadMap,
                ["Door"] = ReadDoor,
                ["Floor"] = ReadFloor,
                ["Tiles"] = ReadTiles,
                ["Block"] = (loading, fields) => loading.Room.AddBlock(CreateOnTile(kinds.Blocks, fields, "block")),
                ["Enemy"] = ReadEnemy,
                ["Npc"] = (loading, fields) => loading.Room.AddNpc(CreateOnTile(RoomObjectKinds.Npcs, fields, "NPC")),
                ["Item"] = (loading, fields) => loading.Room.AddItem(CreateOnTile(RoomObjectKinds.Items, fields, "item")),
                ["Reward"] = (loading, fields) => loading.Room.AddReward(CreateOnTile(RoomObjectKinds.Items, fields, "item")),
                ["Warp"] = (loading, fields) => loading.Room.AddWarp(ParseWarp(fields)),
                ["SideView"] = ReadSideView
            };
        }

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
            RoomBeingLoaded loading = new(Path.GetFileNameWithoutExtension(path));
            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < lines.Length; i++)
                ReadLine(loading, lines[i].Trim(), path, i + 1);

            SayWhere(Path.GetFileName(path), loading.CheckComplete);
            return loading.Room;
        }

        private void ReadLine(RoomBeingLoaded loading, string line, string path, int lineNumber)
        {
            if (line.Length == 0 || line.StartsWith('#'))
                return;

            string[] fields = line.Split(',', StringSplitOptions.TrimEntries);
            SayWhere($"{Path.GetFileName(path)}, line {lineNumber}", () => LineReader(fields[0])(loading, fields));
        }

        private Action<RoomBeingLoaded, string[]> LineReader(string kind)
        {
            return lineReaders.TryGetValue(kind, out Action<RoomBeingLoaded, string[]> reader)
                ? reader
                : throw new InvalidDataException(
                    $"'{kind}' isn't a kind of line (Map, Door, Floor, Tiles, Block, Enemy, Npc, Item, Reward, Warp or SideView)");
        }

        // Puts where in the file the mistake read found is, in front of what is wrong
        private static void SayWhere(string where, Action read)
        {
            try
            {
                read();
            }
            catch (InvalidDataException e)
            {
                throw new InvalidDataException($"{where}: {e.Message}", e);
            }
        }

        private static void ReadMap(RoomBeingLoaded loading, string[] fields)
        {
            ExpectValues(fields, 2);
            loading.Room.SetMapPosition(ParseMapNumber(fields[1], Room.MapColumns, "column") - 1,
                ParseMapNumber(fields[2], Room.MapRows, "row") - 1);
        }

        private static void ReadDoor(RoomBeingLoaded loading, string[] fields)
        {
            ExpectValues(fields, 2);
            Direction side = ParseWall(fields[1]);

            // Anything but a wall is a doorway, which the inventory screen's map shows (a cracked wall once it is
            // blown open)
            loading.Room.AddDoor(side, Find(RoomObjectKinds.Doors, fields[2], "door")(side),
                isDoorway: fields[2] is not (nameof(Wall) or nameof(BombableWall)));
        }

        private static void ReadFloor(RoomBeingLoaded loading, string[] fields)
        {
            ExpectValues(fields, 1);
            loading.Floor.AddRow(loading.Room, fields[1]);
        }

        private static void ReadTiles(RoomBeingLoaded loading, string[] fields)
        {
            ExpectValues(fields, 1);
            loading.Room.RemoveDungeonWalls();
            loading.WholeRoom.AddRow(loading.Room, fields[1]);
        }

        // An Enemy line, which may end with the kind of item the enemy carries
        private void ReadEnemy(RoomBeingLoaded loading, string[] fields)
        {
            const int CarriedItem = 4;
            bool carries = fields.Length == CarriedItem + 1;
            IEnemy enemy = CreateOnTile(kinds.Enemies, carries ? fields[..CarriedItem] : fields, "enemy");
            loading.Room.AddEnemy(enemy);

            if (carries)
                loading.Room.GiveItemTo(enemy, Find(RoomObjectKinds.Items, fields[CarriedItem], "item")(Vector2.Zero));
        }

        private static void ReadSideView(RoomBeingLoaded loading, string[] fields)
        {
            ExpectValues(fields, 0);
            loading.Room.ViewFromTheSide();
        }
    }
}
