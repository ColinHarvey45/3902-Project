using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // Opening doors: Link walking into a locked door with a key opens it (and the same door from the room on the
    // other side), using the key up; a bomb going off against a cracked wall blows a hole in it, on both sides too
    public sealed class DoorOpeningSpecs
    {
        private const int MostFrames = 180;
        private const int GoesOffOnFrame = 60; // a bomb placed on the first frame

        // Two rooms side by side on the dungeon map, in squares no real room uses, with a cracked wall between them
        private static readonly SpecRoom CrackedWest = new("SpecCrackedWest", ["Map,7,8", "Door,Right,BombableWall"]);
        private static readonly SpecRoom CrackedEast = new("SpecCrackedEast", ["Map,8,8", "Door,Left,BombableWall"]);

        // Two rooms one above the other, with a locked door between them
        private static readonly SpecRoom LockedSouth = new("SpecLockedSouth", ["Map,7,8", "Door,Up,KeyholeLockedDoor"]);
        private static readonly SpecRoom LockedNorth = new("SpecLockedNorth", ["Map,7,7", "Door,Down,KeyholeLockedDoor"]);

        // The door opens in the frame Link walks into it, before he is stopped, so he walks straight on into the
        // doorway; the door on the other side opens too, for the one key
        [Fact]
        public void AKeyOpensALockedDoorOnBothSides()
        {
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, LockedSouth, LockedNorth);
            game.JumpTo(LockedSouth.Name).GiveKeys(1).PutLinkAt(5.5f, 0).Hold(Keys.Up);

            game.StepUntil(() => game.Sounds.Played(Sound.DoorUnlock), MostFrames);

            Assert.True(game.LinkHitbox().Top < CollisionsRooms.FloorEdge(Direction.Up));
            Assert.Equal(0, game.Link.Inventory.Keys);
            Assert.Equal("door Up KeyholeLockedDoor locked=False", game.DoorLine(LockedSouth.Name, Direction.Up));
            Assert.Equal("door Down KeyholeLockedDoor locked=False", game.DoorLine(LockedNorth.Name, Direction.Down));
        }

        [Fact]
        public void WithoutAKeyALockedDoorStaysShut()
        {
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, LockedSouth, LockedNorth);
            game.JumpTo(LockedSouth.Name).PutLinkAt(5.5f, 0);

            game.Hold(Keys.Up).Step(MostFrames);

            Assert.Equal(CollisionsRooms.FloorEdge(Direction.Up), game.LinkHitbox().Top);
            Assert.False(game.Sounds.Played(Sound.DoorUnlock));
            Assert.Equal("door Up KeyholeLockedDoor locked=True", game.DoorLine(LockedSouth.Name, Direction.Up));
        }

        // Once through, the screen scrolls to the room beyond (the spec fails if he never gets there)
        [Fact]
        public void LinkWalksThroughTheDoorHeHasOpened()
        {
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, LockedSouth, LockedNorth);
            game.JumpTo(LockedSouth.Name).GiveKeys(1).PutLinkAt(5.5f, 0).Hold(Keys.Up);

            game.StepUntil(() => game.State == "Playing" && game.Room.Name == LockedNorth.Name, MostFrames);
        }

        [Fact]
        public void ABombBlowsAHoleInACrackedWallOnBothSides()
        {
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, CrackedWest, CrackedEast);
            int before = game.Frame;
            game.JumpTo(CrackedWest.Name).GiveBombs(1).PutLinkAt(11, 3).Face(Direction.Right).Press(Keys.D3);

            game.Step(GoesOffOnFrame);

            Assert.Contains(Sound.Secret, game.SoundsInFrame(before + GoesOffOnFrame));
            Assert.Equal("door Right BombableWall open=True", game.DoorLine(CrackedWest.Name, Direction.Right));
            Assert.Equal("door Left BombableWall open=True", game.DoorLine(CrackedEast.Name, Direction.Left));
        }

        // Two tiles short of the wall, the blast doesn't reach it
        [Fact]
        public void ABlastThatDoesntReachACrackedWallLeavesIt()
        {
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, CrackedWest, CrackedEast);
            game.JumpTo(CrackedWest.Name).GiveBombs(1).PutLinkAt(9, 3).Face(Direction.Right).Press(Keys.D3);

            game.Step(GoesOffOnFrame);

            Assert.False(game.Sounds.Played(Sound.Secret));
            Assert.Equal("door Right BombableWall open=False", game.DoorLine(CrackedWest.Name, Direction.Right));
        }

        [Fact]
        public void LinkWalksThroughTheHoleIntoTheNextRoom()
        {
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, CrackedWest, CrackedEast);
            game.JumpTo(CrackedWest.Name).GiveBombs(1).PutLinkAt(11, 3).Face(Direction.Right).Press(Keys.D3);
            game.Step(GoesOffOnFrame).Hold(Keys.Right);

            game.StepUntil(() => game.State == "Playing" && game.Room.Name == CrackedEast.Name, MostFrames);
        }
    }
}
