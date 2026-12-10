using System.Linq;
using CSE_3902_Project;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Rooms;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.UI
{
    // What the HUD and the inventory screen read from the game to show: Link's hearts and counts, where he is on the
    // map, which rooms he has been in, and the boss's room for the compass. The pictures themselves can't be drawn
    // without a window, so these pin the numbers behind them
    public sealed class HudDataSpecs
    {
        private const int StartingHearts = 3;

        // The counters have room for two digits
        private const int MostCounted = 99;
        private const int TooMany = 150;

        private const string BossRoom = "Room17_Aquamentus";

        // Map cells count from 0, from the top-left of the 8 x 8 dungeon map
        private static readonly Point EntranceCell = new(2, 5);
        private static readonly Point WestOfEntranceCell = new(1, 5);
        private static readonly Point BossCell = new(4, 1);

        [Fact]
        public void ThereAreSixHeartSlotsAndLinkStartsWithThreeFilled()
        {
            using TestGame game = TestGame.Start();

            Assert.Equal(GameSettings.MostHearts, game.Link.MaxHealth);
            Assert.Equal(StartingHearts, game.Link.Health);
        }

        [Fact]
        public void LinkStartsWithNoRupeesKeysOrBombs()
        {
            using TestGame game = TestGame.Start();

            Assert.Equal(0, game.Link.Inventory.Rupees);
            Assert.Equal(0, game.Link.Inventory.Keys);
            Assert.Equal(0, game.Link.Inventory.Bombs);
        }

        [Fact]
        public void EveryCountStopsAtNinetyNine()
        {
            using TestGame game = TestGame.Start();

            game.GiveRupees(TooMany).GiveKeys(TooMany).GiveBombs(TooMany);

            Assert.Equal(MostCounted, game.Link.Inventory.Rupees);
            Assert.Equal(MostCounted, game.Link.Inventory.Keys);
            Assert.Equal(MostCounted, game.Link.Inventory.Bombs);
        }

        [Fact]
        public void LinksMarkerOnTheMapFollowsHimThroughDoorways()
        {
            using TestGame game = TestGame.Start();
            Assert.Equal(EntranceCell, game.Room.MapPosition);

            game.StartScrollingWest().StepUntilPlaying();

            Assert.Equal(WestOfEntranceCell, game.Room.MapPosition);
        }

        // The test room isn't on the dungeon map, so there is nowhere to mark him
        [Fact]
        public void TheTestRoomHasNoPlaceOnTheMap()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.O);

            Assert.Null(game.Room.MapPosition);
        }

        // The compass makes this room blink: the one room on the map with a boss in it (the test room's Aquamentus
        // isn't on the map)
        [Fact]
        public void TheOnlyBossOnTheMapIsAquamentusInHisRoom()
        {
            using TestGame game = TestGame.Start();

            Room[] bossRooms = game.Rooms.AllRooms
                .Where(room => room.MapPosition != null && room.Enemies.Any(enemy => enemy is IBoss)).ToArray();

            Assert.Equal([BossRoom], bossRooms.Select(room => room.Name));
            Assert.Equal(BossCell, bossRooms[0].MapPosition);
            Assert.Equal("Aquamentus", Labels.Of(bossRooms[0].Enemies.Single()));
        }

        // The inventory screen's map shows only the rooms Link has been in
        [Fact]
        public void OnlyTheRoomsLinkHasBeenInAreVisited()
        {
            using TestGame game = TestGame.Start();
            Assert.Equal([Entrance], VisitedRooms(game));

            game.StartScrollingWest().StepUntilPlaying();

            Assert.Equal([Entrance, WestOfEntrance], VisitedRooms(game));
        }

        private static string[] VisitedRooms(TestGame game)
        {
            return game.Rooms.AllRooms.Where(room => room.Visited).Select(room => room.Name).ToArray();
        }
    }
}
