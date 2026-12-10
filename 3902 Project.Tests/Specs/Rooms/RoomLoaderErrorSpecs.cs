using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Xunit;
using static System.FormattableString;

namespace Tests.Specs.Rooms
{
    // A mistake in a room file stops the game as it loads, with the file name, the line and what is wrong. Each case
    // is a whole room file, its lines separated by \n, and the line the mistake is on (blank lines and # comments
    // count, as in a text editor)
    public sealed class RoomLoaderErrorSpecs
    {
        private const string Kinds = "(Map, Door, Floor, Tiles, Block, Enemy, Npc, Item, Reward, Warp or SideView)";
        private const string Walls = "(Up, Down, Left or Right)";
        private const string EmptyFloor = "Floor,............";
        private const string EmptyTiles = "Tiles,................";

        private const int FloorRows = 7;
        private const int TileRows = 11;

        public static TheoryData<string, int, string> Mistakes { get; } = new()
        {
            { "Dragon,1,1", 1, $"'Dragon' isn't a kind of line {Kinds}" },
            { "map,3,6", 1, $"'map' isn't a kind of line {Kinds}" },
            { "Map,3", 1, "Map lines need 2 values after 'Map', but this one has 1" },
            { "Map,3,6,1", 1, "Map lines need 2 values after 'Map', but this one has 3" },
            { "Map,0,6", 1, "'0' isn't a map column (1 to 8)" },
            { "Map,9,6", 1, "'9' isn't a map column (1 to 8)" },
            { "Map,3,9", 1, "'9' isn't a map row (1 to 8)" },
            { "Map,2.5,6", 1, "'2.5' isn't a map column (1 to 8)" },
            { "Door,Up", 1, "Door lines need 2 values after 'Door', but this one has 1" },
            { "Door,North,OpenDoor", 1, $"'North' isn't a wall {Walls}" },
            { "Door,up,OpenDoor", 1, $"'up' isn't a wall {Walls}" },
            { "Door,4,OpenDoor", 1, $"'4' isn't a wall {Walls}" },
            { "Door,Up,Portal", 1, "'Portal' isn't a kind of door" },
            { "Floor", 1, "Floor lines need 1 values after 'Floor', but this one has 0" },
            { "Floor,....", 1, "a Floor line needs 12 symbols, one per tile, but has 4" },
            { "Floor,.............", 1, "a Floor line needs 12 symbols, one per tile, but has 13" },
            { "Floor,.....X......", 1, "'X' isn't a tile symbol" },
            { Repeated(EmptyFloor, FloorRows + 1), FloorRows + 1, "a room has only 7 Floor lines" },
            { "Tiles,..........", 1, "a Tiles line needs 16 symbols, one per tile, but has 10" },
            { Repeated(EmptyTiles, TileRows + 1), TileRows + 1, "a room has only 11 Tiles lines" },
            { "Block,Lava,1,1", 1, "'Lava' isn't a kind of block" },
            { "Block,PushableBlock,1,1", 1, "'PushableBlock' isn't a kind of block" },
            { "Block,SquareBlock,1", 1, "Block lines need 3 values after 'Block', but this one has 2" },
            { "Block,SquareBlock,a,1", 1, "'a' isn't a number" },
            { "Enemy,Dragon,1,1", 1, "'Dragon' isn't a kind of enemy" },
            { "Enemy,OldMan,1,1", 1, "'OldMan' isn't a kind of enemy" },
            { "Enemy,Stalfos,1", 1, "Enemy lines need 3 values after 'Enemy', but this one has 2" },
            { "Enemy,Stalfos,1,1,Key,Key", 1, "Enemy lines need 3 values after 'Enemy', but this one has 5" },
            { "Enemy,Stalfos,1,1,Sword", 1, "'Sword' isn't a kind of item" },
            { "Enemy,Stalfos,1,1,", 1, "'' isn't a kind of item" },
            { "Enemy,Stalfos,one,1", 1, "'one' isn't a number" },
            { "Npc,Merchant,1,1", 1, "'Merchant' isn't a kind of NPC" },
            { "Item,Sword,1,1", 1, "'Sword' isn't a kind of item" },
            { "Item,Key,1,1,1", 1, "Item lines need 3 values after 'Item', but this one has 4" },
            { "Item,Key,1.5.5,1", 1, "'1.5.5' isn't a number" },
            { "Reward,Stalfos,1,1", 1, "'Stalfos' isn't a kind of item" },
            { "Warp,6,3,Room16_BowPassage,1", 1, "Warp lines need 5 values after 'Warp', but this one has 4" },
            { "Warp,6,three,Room16_BowPassage,1,-1", 1, "'three' isn't a number" },
            { "SideView,Yes", 1, "SideView lines need 0 values after 'SideView', but this one has 1" },
            { "# a comment\n\nDoor,Up,Portal", 3, "'Portal' isn't a kind of door" },
            { "  Door , Up , Portal  ", 1, "'Portal' isn't a kind of door" },
            { "Door,Up,OpenDoor\nEnemy,Dragon,1,1\nItem,Sword,1,1", 2, "'Dragon' isn't a kind of enemy" }
        };

        // A grid of Floor or Tiles lines left unfinished is only found at the end of the file, so no line is named
        public static TheoryData<string, string> UnfinishedGrids { get; } = new()
        {
            { Repeated(EmptyFloor, 3), "has 3 Floor lines, but a room needs all 7 or none" },
            { Repeated(EmptyTiles, TileRows - 1), "has 10 Tiles lines, but a room needs all 11 or none" }
        };

        // Lines the loader accepts, with spaces or an exponent, or a tile past the floor; each puts a key there
        public static TheoryData<string, float, float> AcceptedItemLines { get; } = new()
        {
            { "Item,Key, 2 , 3 ", 2, 3 }, { "Item,Key,1e0,2.5", 1, 2.5f }, { "Item,Key,-1,7", -1, 7 }
        };

        [Theory]
        [MemberData(nameof(Mistakes))]
        public void AMistakeStopsTheRoomLoadingAndSaysWhichLineAndWhatIsWrong(string file, int line, string what)
        {
            InvalidDataException error = Assert.Throws<InvalidDataException>(() => RoomBuilder.Load(file.Split('\n')));

            Assert.Equal(Invariant($"{RoomBuilder.RoomName}.csv, line {line}: {what}"), error.Message);
        }

        [Theory]
        [MemberData(nameof(UnfinishedGrids))]
        public void AnUnfinishedGridStopsTheRoomLoadingAndSaysWhatIsWrong(string file, string what)
        {
            InvalidDataException error = Assert.Throws<InvalidDataException>(() => RoomBuilder.Load(file.Split('\n')));

            Assert.Equal($"{RoomBuilder.RoomName}.csv: {what}", error.Message);
        }

        [Theory]
        [MemberData(nameof(AcceptedItemLines))]
        public void AnItemLineMayHaveSpacesExponentsOrTilesPastTheFloor(string line, float column, float row)
        {
            Room room = RoomBuilder.Load(line);

            Vector2 corner = RoomLayout.TilePosition(column, row);
            Assert.Equal(new Point((int)corner.X, (int)corner.Y), room.Items.Single().Collider.GetCollider().Location);
        }

        private static string Repeated(string line, int times)
        {
            return string.Join('\n', Enumerable.Repeat(line, times));
        }
    }
}
