using Tests.Support;
using Xunit;

namespace Tests.Specs.Smoke
{
    // The whole game runs headless (no window, pictures or sound), seeded, for ten seconds of nobody playing
    public sealed class SmokeTests
    {
        private const int TenSeconds = 600; // frames
        private const int RoomFiles = 20;
        private const int StartingHearts = 3;

        [Fact]
        public void EveryRoomLoadsAndTheGameRunsForTenSeconds()
        {
            using TestGame game = TestGame.Start();

            game.Step(TenSeconds);

            Assert.Equal(RoomFiles, game.Rooms.AllRooms.Count);
            Assert.Equal("Room01_Entrance", game.Room.Name);
            Assert.Equal(StartingHearts, game.Link.Health);
            Assert.Equal("Playing", game.State);
        }
    }
}
