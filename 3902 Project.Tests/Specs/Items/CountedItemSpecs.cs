using Tests.Support;
using Xunit;

namespace Tests.Specs.Items
{
    // What Link carries starts empty, and the HUD's two digits are as many as he can carry of anything: a rupee or a
    // key is one more, a pack of bombs four more, up to 99
    public sealed class CountedItemSpecs
    {
        // Where Link starts in a spec room: an item put there is picked up in the first frame
        private const float StartColumn = 5.5f;
        private const float StartRow = 6;

        // The most of anything he can carry
        private const int Most = 99;

        // Each kind of item and how many rupees, keys and bombs it gives him
        public static TheoryData<string, int, int, int> Counts { get; } = new()
        {
            { "Rupee", 1, 0, 0 }, { "Key", 0, 1, 0 }, { "BombItem", 0, 0, 4 }
        };

        // Each kind of item, which count it adds to (rupees, keys or bombs), how many he has, and how many after
        public static TheoryData<string, string, int, int> NearlyFull { get; } = new()
        {
            { "Rupee", "rupees", 98, Most }, { "Rupee", "rupees", Most, Most },
            { "Key", "keys", 98, Most }, { "Key", "keys", Most, Most },
            { "BombItem", "bombs", 95, Most }, { "BombItem", "bombs", 97, Most }
        };

        [Fact]
        public void LinkStartsWithNothing()
        {
            using TestGame game = TestGame.Start();

            Assert.Equal(0, game.Rupees());
            Assert.Equal(0, game.DoorKeys());
            Assert.Equal(0, game.Bombs());
            Assert.False(game.HasMap());
            Assert.False(game.HasCompass());
            Assert.False(game.HasMagicBoomerang());
            Assert.False(game.HasTriforce());
        }

        [Theory]
        [MemberData(nameof(Counts))]
        public void PickingUpACountedItemAddsToItsCount(string kind, int rupees, int keys, int bombs)
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", kind, StartColumn, StartRow));

            game.Step();

            Assert.Equal(rupees, game.Rupees());
            Assert.Equal(keys, game.DoorKeys());
            Assert.Equal(bombs, game.Bombs());
        }

        [Theory]
        [MemberData(nameof(NearlyFull))]
        public void NoCountGoesPastNinetyNine(string kind, string count, int before, int after)
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", kind, StartColumn, StartRow));
            GiveSome(game, count, before);

            game.Step();

            Assert.Equal(after, CountOf(game, count));
        }

        private static void GiveSome(TestGame game, string count, int amount)
        {
            if (count == "rupees")
                game.GiveRupees(amount);
            else if (count == "keys")
                game.GiveKeys(amount);
            else
                game.GiveBombs(amount);
        }

        private static int CountOf(TestGame game, string count) => count switch
        {
            "rupees" => game.Rupees(),
            "keys" => game.DoorKeys(),
            _ => game.Bombs()
        };
    }
}
