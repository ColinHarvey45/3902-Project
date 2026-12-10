using System;
using Audio;
using Microsoft.Xna.Framework;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // When a pushable block won't move: until the room's enemies are dead (Blade Traps don't count), into anything
    // but clear floor, or (for the one-way blocks) any way but its own. Once it has moved, the room's shutters open
    public sealed class PushableBlockRuleSpecs
    {
        // Half a second of pushing, then a pixel a frame for a tile
        private const int FramesToPush = 30;
        private const int SlideFrames = 64;
        private const int PushAndSlide = FramesToPush + SlideFrames;

        // Two frames into the slide, had it been going to move
        private const int SomeOfTheSlide = FramesToPush + 2;

        private static readonly Sound[] SecretThenDoor = [Sound.Secret, Sound.DoorUnlock];

        private const int Column = 5;
        private const int Row = 3;

        // Which way each block can be pushed: any way, or only one
        public static TheoryData<char, string, bool> Pushes { get; } = new()
        {
            { 'P', "Up", true }, { 'P', "Down", true }, { 'P', "Left", true }, { 'P', "Right", true },
            { '^', "Up", true }, { '^', "Down", false }, { 'v', "Down", true }, { 'v', "Up", false },
            { '<', "Left", true }, { '<', "Right", false }, { '>', "Right", true }, { '>', "Left", false }
        };

        // What else is in the room, which stops the block moving right or doesn't
        public static TheoryData<string, bool> Neighbours { get; } = new()
        {
            { "Enemy,Stalfos,11,0", false }, { "Enemy,BladeTrap,0,0", true }, { "Block,SquareBlock,6,3", false },
            { "Enemy,BladeTrap,6,3", false }, { "Item,Rupee,6,3", true }
        };

        [Theory]
        [MemberData(nameof(Pushes))]
        public void OneWayBlocksOnlyMoveTheirWay(char symbol, string way, bool moves)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, .. RoomBuilder.FloorWith(symbol, Column, Row)]);
            Rectangle start = game.ReadyToPush(direction).PushableBlockBox();

            game.Hold(CollisionsSetup.KeyFor(direction)).Step(SomeOfTheSlide);

            Assert.Equal(moves, game.PushableBlockBox() != start);
        }

        // A living enemy anywhere in the room stops it moving at all; a Blade Trap can't be killed, so doesn't. An
        // enemy or a solid block on the tile it would slide onto stops it too, but an item doesn't
        [Theory]
        [MemberData(nameof(Neighbours))]
        public void ItOnlyMovesOnceTheRoomIsClearedAndOntoClearFloor(string line, bool moves)
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, .. RoomBuilder.FloorWith('P', Column, Row), line]);
            Rectangle start = game.ReadyToPush(Direction.Right).PushableBlockBox();

            game.Hold(CollisionsSetup.KeyFor(Direction.Right)).Step(PushAndSlide);

            Assert.Equal(moves, game.PushableBlockBox() != start);
        }

        [Fact]
        public void ItWontMoveOffTheFloor()
        {
            const int LastColumn = 11;
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, .. RoomBuilder.FloorWith('P', LastColumn, Row)]);
            Rectangle start = game.ReadyToPush(Direction.Right).PushableBlockBox();

            game.Hold(CollisionsSetup.KeyFor(Direction.Right)).Step(PushAndSlide);

            Assert.Equal(start, game.PushableBlockBox());
        }

        // As in the NES, a room with a block to push keeps its shutters shut, even with no enemies, until the block
        // has moved; they open, with the door sound, in the frame it finishes sliding
        [Fact]
        public void TheShuttersOpenOnceTheBlockHasMoved()
        {
            using TestGame game = TestGame.InRoom(
                ["Door,Up,DiamondLockedDoor", "Door,Down,Wall", "Door,Left,Wall", "Door,Right,Wall",
                    .. RoomBuilder.FloorWith('P', Column, Row)]);
            game.ReadyToPush(Direction.Right).Hold(CollisionsSetup.KeyFor(Direction.Right));

            game.Step(PushAndSlide - 1);
            Assert.Equal("door Up DiamondLockedDoor open=False", game.DoorLine(game.Room.Name, Direction.Up));

            game.Step();
            Assert.Equal("door Up DiamondLockedDoor open=True", game.DoorLine(game.Room.Name, Direction.Up));
            Assert.Equal(SecretThenDoor, game.SoundsInFrame(game.Frame));
        }
    }
}
