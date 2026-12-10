using CSE_3902_Project;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Items
{
    // A heart fills in one of Link's hearts, up to all six the HUD shows (not only the ones he has lost, as in the
    // NES), and a heart container fills them all
    public sealed class HeartItemSpecs
    {
        // Where Link starts in a spec room: an item put there is picked up in the first frame
        private const float StartColumn = 5.5f;
        private const float StartRow = 6;

        // How many hearts he has, and how many after picking up a heart
        public static TheoryData<int, int> OneMoreHeart { get; } = new()
        {
            { 1, 2 }, { 2, 3 }, { 3, 4 }, { 4, 5 },
            { 5, GameSettings.MostHearts }, { GameSettings.MostHearts, GameSettings.MostHearts }
        };

        public static TheoryData<int> HowManyHearts { get; } = new() { 1, 3, 5, GameSettings.MostHearts };

        [Theory]
        [MemberData(nameof(OneMoreHeart))]
        public void AHeartFillsInOneMoreHeartUpToSix(int before, int after)
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", "Heart", StartColumn, StartRow));
            game.SetHearts(before);

            game.Step();

            Assert.Equal(after, game.Link.Health);
        }

        [Theory]
        [MemberData(nameof(HowManyHearts))]
        public void AHeartContainerFillsEveryHeart(int before)
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", "HeartContainer", StartColumn, StartRow));
            game.SetHearts(before);

            game.Step();

            Assert.Equal(GameSettings.MostHearts, game.Link.Health);
            Assert.Equal(GameSettings.MostHearts, game.Link.MaxHealth);
        }

        // Picking it up doesn't stop him flashing, or make him able to be hurt again any sooner
        [Fact]
        public void AHeartPickedUpWhileLinkFlashesStillFillsOneIn()
        {
            const int StartingHearts = 3;
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", "Heart", StartColumn, StartRow));

            game.Hold(Keys.E).Step();

            Assert.Equal(StartingHearts, game.Link.Health);
            Assert.Equal("Damaged", game.LinkHealth());
        }
    }
}
