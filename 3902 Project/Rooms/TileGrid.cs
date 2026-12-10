using System;
using System.Collections.Generic;
using System.IO;
using Environment;
using Interfaces;
using Microsoft.Xna.Framework;
using Player;

namespace Rooms
{
    // Reads a grid of tile symbols one line at a time (the Floor lines, or the Tiles lines of a room file), and checks
    // that a room has either none of those lines or all of them, each the right length.
    // tilePosition turns a column and row in the grid into a position on screen
    internal sealed class TileGrid(string lineKind, int columns, int rows, Func<float, float, Vector2> tilePosition)
    {
        private const char NothingOnTile = '.';

        // What each symbol puts on its tile; '.' leaves the tile as it is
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
}
