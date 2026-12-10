using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Player
{
    // The rules for Link's items as they are now, which are to become the NES's: the B slot will start empty and take
    // the first item he finds, the keys will only use what he has found, and each arrow will cost a rupee
    public sealed class ItemRulesSpecs
    {
        private const float MiddleColumn = 5;
        private const float MiddleRow = 3;

        // Each key and what it sends flying from the start of the game, before he has found anything
        public static TheoryData<Keys, string> UnfoundItems { get; } = new()
        {
            { Keys.D1, "Arrow" }, { Keys.NumPad1, "Arrow" }, { Keys.D2, "Boomerang" }, { Keys.NumPad2, "Boomerang" }
        };

        [Theory]
        [MemberData(nameof(UnfoundItems))]
        [Trait("WillChange", "NesItemRules")]
        public void TheBowAndBoomerangWorkBeforeLinkHasFoundThem(Keys key, string flying)
        {
            using TestGame game = TestGame.Start();

            game.Press(key);

            Assert.Equal([flying], game.Flying());
        }

        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void ArrowsCostNoRupees()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(MiddleColumn, MiddleRow);
            int rupees = game.Rupees();

            game.Press(Keys.D1);

            Assert.Equal(1, game.CountFlying("Arrow"));
            Assert.Equal(rupees, game.Rupees());
        }

        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void LinkCanFireAnArrowWithNoRupees()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.D1);

            Assert.Equal(0, game.Rupees());
            Assert.Equal(1, game.CountFlying("Arrow"));
        }

        // His B slot starts with bombs in it, so B drops one as soon as he has any
        [Theory]
        [InlineData(Keys.X)]
        [InlineData(Keys.B)]
        [Trait("WillChange", "NesItemRules")]
        public void TheBSlotKeysDropBombsFromTheStart(Keys key)
        {
            using TestGame game = TestGame.Start();
            game.GiveBombs(1);

            game.Press(key);

            Assert.Equal(["Bomb"], game.Flying());
            Assert.Equal(SecondaryItem.Bomb, game.Link.EquippedItem);
        }
    }
}
