using System;
using System.Linq;
using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.Input
{
    // How the keyboard runs commands: most keys once per press, the walk keys every frame they are held, and keys
    // pressed in the same frame in the order of the Keys enum (not the order they went down)
    public sealed class KeyboardSpecs
    {
        private const int HeldFrames = 10;

        // A clear stretch of the entrance's floor, between the statues, with room to walk every way
        private const float ClearColumn = 5.5f;
        private const float ClearRow = 2;

        private const string TestRoom = "Room00_Test";
        private const string RoomAfterEntrance = "Room02_KeeseWest";
        private const string SecondRoomAfterEntrance = "Room03_StalfosEast";

        // Two walk keys held together, and the way Link walks: up and down win over left and right, up over down,
        // and left over right, whether they are letters or arrows
        public static TheoryData<Keys, Keys, string> TwoWalkKeys { get; } = new()
        {
            { Keys.Down, Keys.Left, "Down" },
            { Keys.Left, Keys.Right, "Left" },
            { Keys.Up, Keys.Down, "Up" },
            { Keys.S, Keys.W, "Up" },
            { Keys.D, Keys.A, "Left" },
            { Keys.Right, Keys.S, "Down" },
            { Keys.W, Keys.Down, "Up" },
            { Keys.A, Keys.Right, "Left" }
        };

        [Theory]
        [MemberData(nameof(TwoWalkKeys))]
        public void OfTwoWalkKeysHeldTogetherOneWins(Keys first, Keys second, string way)
        {
            using TestGame game = TestGame.Start();
            game.PutLinkAt(ClearColumn, ClearRow);
            Vector2 start = game.Link.Position;
            Direction direction = Enum.Parse<Direction>(way);

            game.Hold(first, second).Step(HeldFrames);

            Assert.Equal(direction, game.Facing);
            Assert.Equal(start + direction.ToVector() * GameSettings.LinkWalkSpeed * HeldFrames, game.Link.Position);
        }

        // The next-room key held for many frames moves only one room on
        [Fact]
        public void AKeyHeldDownRunsItsCommandOnce()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.P).Step(HeldFrames);

            Assert.Equal(RoomAfterEntrance, game.Room.Name);
        }

        [Fact]
        public void LettingGoAndPressingAgainRunsItAgain()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.P).Press(Keys.P);

            Assert.Equal(SecondRoomAfterEntrance, game.Room.Name);
        }

        // Space comes before F in the Keys enum: the game pauses, then the inventory opens over the pause
        [Fact]
        public void SpaceAndFTogetherEndOnTheInventoryScreen()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.F, Keys.Space).Step();

            Assert.Equal(ItemSelection, game.State);
        }

        // O comes before P: back to the test room, then on to the entrance again, so room 2 is never visited
        [Fact]
        public void OAndPTogetherGoBackARoomThenOnAgain()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.P, Keys.O).Step();

            Assert.Equal(Entrance, game.Room.Name);
            Assert.True(game.RoomNamed(TestRoom).Visited);
            Assert.False(game.RoomNamed(RoomAfterEntrance).Visited);
        }

        // The keys pressed with the one that left the state keep running in the frame it changed
        [Fact]
        public void AKeyPressedWithPauseStillRunsThatFrame()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.Space, Keys.P).Step();

            Assert.Equal(Paused, game.State);
            Assert.Equal(RoomAfterEntrance, game.Room.Name);
        }

        [Theory]
        [InlineData(Keys.Z)]
        [InlineData(Keys.N)]
        public void BothSwordKeysSwingTheSword(Keys key)
        {
            using TestGame game = TestGame.Start();

            game.Hold(key).Step();

            Assert.Equal("Attacking", game.LinkState);
            Assert.Equal(["SwordSwing"], game.Projectiles.Select(Labels.Of));
        }
    }
}
