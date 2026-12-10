using System;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // What stops Link walking: solid blocks, the walls, the Old Man and closed doors, against which his hitbox comes to
    // rest; he walks over the floor tiles and through open doors (out to the edge of a room with nothing beyond)
    public sealed class LinkStoppedSpecs
    {
        private const float WalkSpeed = 3; // pixels per frame
        private const int WalkFrames = 40;
        private const int LongWalk = 60; // frames: far enough to reach any wall from the floor tile beside it

        // Link two tiles to the left of a block (or tile), walking right towards it
        private const int LinkColumn = 2;
        private const int BlockColumn = 4;
        private const int Row = 3;

        // A Stalfos boxed into the bottom-right corner, so the room is never cleared and a shutter stays shut
        private static readonly string[] Uncleared =
            ["Block,SquareBlock,10,6", "Block,SquareBlock,11,5", "Enemy,Stalfos,11,6"];

        // A symbol from the Floor lines, or a kind of block, and whether it stops Link
        public static TheoryData<string, bool> Blocks { get; } = new()
        {
            { "Q", true }, { "P", true }, { "F", true }, { "D", true }, { "G", true }, { "W", true },
            { "FireBlock", true }, { "S", false }, { "B", false }, { "T", false }, { "L", false }, { "FloorTile", false }
        };

        // What fills the gap in the top wall, and whether it stops Link (he has no keys, and the room isn't cleared)
        public static TheoryData<string, bool> TopDoors { get; } = new()
        {
            { "Wall", true }, { "KeyholeLockedDoor", true }, { "DiamondLockedDoor", true }, { "BombableWall", true },
            { "OpenDoor", false }, { "BombedWallOpening", false }
        };

        // Each wall, and the floor tile beside it Link walks into it from, away from its door
        public static TheoryData<string, float, float> Walls { get; } = new()
        {
            { "Up", 2, 0 }, { "Down", 2, 6 }, { "Left", 0, 1 }, { "Right", 11, 1 }
        };

        // Each wall, and the floor tile beside its door
        public static TheoryData<string, float, float> Doors { get; } = new()
        {
            { "Up", 5.5f, 0 }, { "Down", 5.5f, 6 }, { "Left", 0, 3 }, { "Right", 11, 3 }
        };

        [Theory]
        [MemberData(nameof(Blocks))]
        public void SolidBlocksStopLinkAndHeWalksOverTheTiles(string block, bool solid)
        {
            using TestGame game = TestGame.InRoom(
                [.. CollisionsRooms.WalledIn, .. CollisionsRooms.OneBlock(block, BlockColumn, Row)]);
            float startX = game.PutLinkAt(LinkColumn, Row).Link.Position.X;

            game.Hold(Keys.Right).Step(WalkFrames);

            if (solid)
                Assert.Equal(CollisionsProbe.Tile(BlockColumn, Row).Left, game.LinkHitbox().Right);
            else
                Assert.Equal(startX + WalkSpeed * WalkFrames, game.Link.Position.X);
        }

        [Theory]
        [MemberData(nameof(TopDoors))]
        public void ClosedDoorsStopLinkAndOpenOnesLetHimOutToTheEdgeOfTheRoom(string door, bool closed)
        {
            using TestGame game = TestGame.InRoom(["Door,Up," + door, .. Uncleared]);
            game.PutLinkAt(5.5f, 0);

            game.Hold(Keys.Up).Step(LongWalk);

            Direction edge = Direction.Up;
            int stoppedAt = closed ? CollisionsRooms.FloorEdge(edge) : CollisionsRooms.RoomEdge(edge);
            Assert.Equal(stoppedAt, game.LinkHitbox().Top);
        }

        [Theory]
        [MemberData(nameof(Walls))]
        public void TheWallsStopLink(string side, float column, float row)
        {
            Direction wall = Enum.Parse<Direction>(side);
            using TestGame game = TestGame.InRoom(CollisionsRooms.OpenDoors);
            game.PutLinkAt(column, row);

            game.Hold(CollisionsSetup.KeyFor(wall)).Step(LongWalk);

            Assert.Equal(CollisionsRooms.FloorEdge(wall), CollisionsRooms.EdgeOf(game.LinkHitbox(), wall));
        }

        // With no room beyond (a spec room isn't on the dungeon map), he stops at the very edge of the screen
        [Theory]
        [MemberData(nameof(Doors))]
        public void LinkWalksOutThroughAnOpenDoorInEveryWall(string side, float column, float row)
        {
            Direction wall = Enum.Parse<Direction>(side);
            using TestGame game = TestGame.InRoom(CollisionsRooms.OpenDoors);
            game.PutLinkAt(column, row);

            game.Hold(CollisionsSetup.KeyFor(wall)).Step(LongWalk);

            Assert.Equal(CollisionsRooms.RoomEdge(wall), CollisionsRooms.EdgeOf(game.LinkHitbox(), wall));
        }

        [Fact]
        public void TheOldManStopsLink()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Npc,OldMan,5.5,2"]);
            game.PutLinkAt(5.5f, 4);

            game.Hold(Keys.Up).Step(WalkFrames);

            Assert.Equal(CollisionsProbe.Tile(5.5f, 2).Bottom, game.LinkHitbox().Top);
        }
    }
}
