using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Xna.Framework;
using Player;

namespace Rooms
{
    // Reads the values on one line of a room file (see RoomLoader), which arrive split at the commas, with the line's
    // kind first. Anything wrong throws InvalidDataException saying what
    internal static class RoomFileFields
    {
        // A Block, Enemy, Npc, Item or Reward line: its kind, then the column and row of its top-left corner
        public static T CreateOnTile<T>(IReadOnlyDictionary<string, Func<Vector2, T>> kinds, string[] fields, string description)
        {
            const int Kind = 1, Column = 2, Row = 3;
            ExpectValues(fields, Row);
            Func<Vector2, T> create = Find(kinds, fields[Kind], description);

            return create(RoomLayout.TilePosition(ParseNumber(fields[Column]), ParseNumber(fields[Row])));
        }

        // A Warp line: the tile Link steps onto, the room it takes him to, and the tile he arrives on there.
        // Whether that room exists is checked once every room has been loaded
        public static Warp ParseWarp(string[] fields)
        {
            const int Column = 1, Row = 2, Destination = 3, ArrivalColumn = 4, ArrivalRow = 5;
            ExpectValues(fields, ArrivalRow);
            Vector2 tile = RoomLayout.TilePosition(ParseNumber(fields[Column]), ParseNumber(fields[Row]));
            Rectangle area = new((int)tile.X, (int)tile.Y, RoomLayout.TileSize, RoomLayout.TileSize);
            Vector2 arrival = RoomLayout.TilePosition(ParseNumber(fields[ArrivalColumn]), ParseNumber(fields[ArrivalRow]));

            return new Warp(area, fields[Destination], arrival);
        }

        public static T Find<T>(IReadOnlyDictionary<string, T> kinds, string name, string description)
        {
            return kinds.TryGetValue(name, out T found)
                ? found
                : throw new InvalidDataException($"'{name}' isn't a kind of {description}");
        }

        public static void ExpectValues(string[] fields, int count)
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
        public static int ParseMapNumber(string text, int largest, string description)
        {
            if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) || number < 1 || number > largest)
                throw new InvalidDataException($"'{text}' isn't a map {description} (1 to {largest})");

            return number;
        }

        public static Direction ParseWall(string text)
        {
            return Enum.TryParse(text, out Direction wall) && Enum.IsDefined(wall)
                ? wall
                : throw new InvalidDataException($"'{text}' isn't a wall (Up, Down, Left or Right)");
        }
    }
}
