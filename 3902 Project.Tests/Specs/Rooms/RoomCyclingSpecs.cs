using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Jumping between rooms for testing: P or the right mouse button goes to the next room in file-name order, O or
    // the left button to the previous one, wrapping round at both ends, so the test room is just before the
    // entrance. Clicks only count inside the game window, and a held key or button changes the room only once
    public sealed class RoomCyclingSpecs
    {
        private const int HeldFrames = 10;
        private const string Entrance = "Room01_Entrance";
        private const string NextRoom = "Room02_KeeseWest";
        private const string LastRoom = "Room19_BlueGoriyas";
        private const string TestRoom = "Room00_Test";

        // The rooms P goes through from the entrance, all the way round
        private static readonly string[] Forwards =
        [
            "Room02_KeeseWest", "Room03_StalfosEast", "Room04_StalfosNorth", "Room05_StalfosKey",
            "Room06_KeeseNorthWest", "Room07_Compass", "Room08_MovableBlock", "Room09_OldMan", "Room10_Map",
            "Room11_Boomerang", "Room12_Wallmasters", "Room13_WaterMaze", "Room14_GoriyaKey", "Room15_BladeTraps",
            "Room16_BowPassage", "Room17_Aquamentus", "Room18_Triforce", "Room19_BlueGoriyas", "Room00_Test",
            "Room01_Entrance"
        ];

        private static readonly string[] NoLines = [];

        // A point in window pixels, and whether a click there counts: the window is 1024 x 928 from (0, 0)
        public static TheoryData<int, int, bool> ClickPoints { get; } = new()
        {
            { 0, 0, true }, { 1023, 927, true }, { 1024, 0, false }, { 0, 928, false }, { -1, 464, false },
            { 512, -1, false }
        };

        [Fact]
        public void PressingPGoesThroughEveryRoomInFileOrderAndWrapsRound()
        {
            using TestGame game = TestGame.Start();

            Assert.Equal(Forwards, RoomsAfterEachPressOf(game, Keys.P));
        }

        [Fact]
        public void PressingOGoesBackThroughThemWithTheTestRoomJustBeforeTheEntrance()
        {
            using TestGame game = TestGame.Start();
            IEnumerable<string> backwards = Forwards.Reverse().Skip(1).Append(Entrance);

            Assert.Equal(backwards, RoomsAfterEachPressOf(game, Keys.O));
        }

        [Fact]
        public void TheRightButtonGoesToTheNextRoomAndTheLeftToThePrevious()
        {
            using TestGame game = TestGame.Start();

            game.ClickRightAt(MouseActions.InsideWindow);
            Assert.Equal(NextRoom, game.Room.Name);

            game.ClickLeft().ClickLeft();
            Assert.Equal(TestRoom, game.Room.Name);
        }

        [Theory]
        [MemberData(nameof(ClickPoints))]
        public void AClickCountsOnlyInsideTheWindow(int x, int y, bool counts)
        {
            using TestGame game = TestGame.Start();

            game.ClickRightAt(new Point(x, y));

            Assert.Equal(counts ? NextRoom : Entrance, game.Room.Name);
        }

        [Fact]
        public void HoldingAMouseButtonDownChangesTheRoomOnlyOnce()
        {
            using TestGame game = TestGame.Start();
            game.MoveMouse(MouseActions.InsideWindow).Input.RightButton = ButtonState.Pressed;

            game.Step(HeldFrames);

            Assert.Equal(NextRoom, game.Room.Name);
        }

        [Fact]
        public void HoldingPChangesTheRoomOnlyOnce()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.P).Step(HeldFrames);

            Assert.Equal(NextRoom, game.Room.Name);
        }

        // Keys pressed in the same frame run in the order of their key codes: O, then P
        [Fact]
        public void PressingOAndPTogetherGoesBackThenOnAgain()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.O, Keys.P);

            Assert.Equal(Entrance, game.Room.Name);
        }

        // A spec's own rooms (called Spec...) come after the dungeon's in file-name order
        [Fact]
        public void RoomsAddedAfterTheLastRoomComeBeforeTheTestRoom()
        {
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, new SpecRoom("SpecA", NoLines),
                new SpecRoom("SpecB", NoLines));
            game.JumpTo(LastRoom);

            string[] next = [.. Enumerable.Range(0, 3).Select(_ => game.Press(Keys.P).Room.Name)];

            Assert.Equal(["SpecA", "SpecB", TestRoom], next);
        }

        [Fact]
        public void ChangingRoomLeavesWhateverIsFlyingBehind()
        {
            using TestGame game = TestGame.Start();
            game.GiveBombs(1).Press(Keys.D3);
            Assert.Single(game.Projectiles);

            game.Press(Keys.P);

            Assert.Empty(game.Projectiles);
        }

        private static List<string> RoomsAfterEachPressOf(TestGame game, Keys key)
        {
            return [.. Forwards.Select(_ => game.Press(key).Room.Name)];
        }
    }
}
