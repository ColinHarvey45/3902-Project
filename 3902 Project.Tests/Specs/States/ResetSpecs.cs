using System.Linq;
using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.States
{
    // R starts the level again at any time: every room is reloaded from its file, and Link is back at the entrance
    // with 3 of his 6 hearts and nothing picked up
    public sealed class ResetSpecs
    {
        private const int GameStartHearts = 3;
        private const int Plenty = 10;
        private const int HeldFrames = 10;
        private const string MapRoom = "Room10_Map";

        // The dungeon map lies on this floor tile of its room
        private const float MapColumn = 10.25f;
        private const float MapRow = 3;

        public static TheoryData<string> States { get; } = new(AllStates);

        [Theory]
        [MemberData(nameof(States))]
        public void RStartsTheLevelAgainFromAnyState(string state)
        {
            using TestGame game = TestGame.Start();
            game.IntoState(state);

            game.Press(Keys.R);

            Assert.Equal(Playing, game.State);
            Assert.Equal(Entrance, game.Room.Name);
            Assert.Equal(RoomLayout.EntryPosition(Direction.Down), game.Link.Position);
        }

        [Fact]
        public void LinkStartsAgainWithThreeHeartsAndNothingPickedUp()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(1).GiveRupees(Plenty).GiveKeys(Plenty).GiveBombs(Plenty).GiveMagicBoomerang();

            game.Press(Keys.R);

            Assert.Equal(GameStartHearts, game.Link.Health);
            Assert.Equal(0, game.Link.Inventory.Rupees);
            Assert.Equal(0, game.Link.Inventory.Keys);
            Assert.Equal(0, game.Link.Inventory.Bombs);
            Assert.False(game.Link.Inventory.HasMagicBoomerang);
        }

        // Facing down, standing, and no longer flashing from a hit
        [Fact]
        public void LinkStartsAgainStandingStillFacingDown()
        {
            using TestGame game = TestGame.Start();
            game.Hold(Keys.Right).Step().Release(Keys.Right).Press(Keys.E);

            game.Press(Keys.R);

            Assert.Equal(Direction.Down, game.Facing);
            Assert.Equal("Standing", game.LinkState);
            Assert.Equal("Healthy", Labels.Of(game.LinkBody.HealthState));
        }

        // The map picked up in room 10 is back where it was, and Link no longer has it
        [Fact]
        public void EveryRoomIsReloadedFromItsFile()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(MapRoom).WaitForRoomToAppear().PutLinkAt(MapColumn, MapRow).Step();
            Assert.True(game.Link.Inventory.HasMap);

            game.Press(Keys.R);

            Assert.False(game.Link.Inventory.HasMap);
            Assert.Contains(game.RoomNamed(MapRoom).Items, item => Labels.Of(item) == "Map");
        }

        [Fact]
        public void OnlyTheEntranceCountsAsVisitedAgain()
        {
            using TestGame game = TestGame.Start();
            game.Press(Keys.P).Press(Keys.P);

            game.Press(Keys.R);

            Assert.Equal([Entrance], game.Rooms.AllRooms.Where(room => room.Visited).Select(room => room.Name));
        }

        // The sword swing in the air is gone with the room it was in
        [Fact]
        public void NothingIsLeftFlying()
        {
            using TestGame game = TestGame.Start();
            game.Hold(Keys.Z).Step().Release(Keys.Z);
            Assert.NotEmpty(game.Projectiles);

            game.Press(Keys.R);

            Assert.Empty(game.Projectiles);
        }

        // R still down after the restart doesn't restart again, so Link, walking right, isn't put back each frame
        [Fact]
        public void HoldingRRestartsOnlyOnce()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.R, Keys.D).Step(HeldFrames);

            Vector2 walked = new(GameSettings.LinkWalkSpeed * HeldFrames, 0);
            Assert.Equal(RoomLayout.EntryPosition(Direction.Down) + walked, game.Link.Position);
        }

        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void TheBSlotIsEmptyAgainAndTheItemsFoundAreLost()
        {
            using TestGame game = TestGame.Start();
            game.GiveBow();

            game.Press(Keys.R);

            Assert.Null(game.Link.EquippedItem);
            Assert.False(game.Link.Inventory.HasFound(SecondaryItem.Arrow));
        }
    }
}
