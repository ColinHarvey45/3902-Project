using System;
using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Player
{
    // The NES's rules for Link's items: the B slot starts empty and takes the first item he finds, the keys only use
    // what he has found, and each arrow costs a rupee
    public sealed class ItemRulesSpecs
    {
        private const float MiddleColumn = 5;
        private const float MiddleRow = 3;

        // Where Link starts in a spec room: an item put there is picked up in the first frame
        private const float StartColumn = 5.5f;
        private const float StartRow = 6;

        // Long enough for an arrow to reach a wall, by when he can fire again
        private const int ArrowGoneFrames = 300;

        // Each key and the item it uses
        public static TheoryData<Keys, string> ItemKeys { get; } = new()
        {
            { Keys.D1, "Arrow" }, { Keys.NumPad1, "Arrow" }, { Keys.D2, "Boomerang" }, { Keys.NumPad2, "Boomerang" },
            { Keys.D3, "Bomb" }, { Keys.NumPad3, "Bomb" }
        };

        public static TheoryData<Keys> BSlotKeys { get; } = new() { Keys.X, Keys.B };

        // With a rupee to spare, so only having found the item matters (bombs are found by having some)
        [Theory]
        [MemberData(nameof(ItemKeys))]
        [Trait("WillChange", "NesItemRules")]
        public void NoKeyUsesAnItemBeforeLinkHasFoundIt(Keys key, string item)
        {
            using TestGame game = TestGame.Start();
            game.GiveRupees(1);

            game.Press(key);

            Assert.Equal(0, game.CountFlying(item));
            Assert.False(game.Link.Inventory.HasFound(Enum.Parse<SecondaryItem>(item)));
            Assert.Equal(0, game.Sounds.CountPlayed(Sound.ArrowBoomerang));
        }

        [Theory]
        [MemberData(nameof(ItemKeys))]
        public void EachKeyUsesItsItemOnceLinkHasFoundIt(Keys key, string item)
        {
            using TestGame game = TestGame.Start();
            game.GiveBow().GiveBoomerang().GiveBombs(1);

            game.Press(key);

            Assert.Equal([item], game.Flying());
        }

        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void EachArrowCostsARupee()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(MiddleColumn, MiddleRow);
            int rupees = game.Rupees();

            game.Press(Keys.D1);

            Assert.Equal(1, game.CountFlying("Arrow"));
            Assert.Equal(rupees - 1, game.Rupees());
        }

        // Not even the sound
        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void LinkCantFireAnArrowWithNoRupees()
        {
            using TestGame game = PlayerKit.InClosedRoom(RoomBuilder.Line("Item", "Bow", StartColumn, StartRow));
            game.Step();

            game.Press(Keys.D1);

            Assert.Equal(0, game.Rupees());
            Assert.Equal(0, game.CountFlying("Arrow"));
            Assert.Equal(0, game.Sounds.CountPlayed(Sound.ArrowBoomerang));
        }

        // His last rupee pays for one more arrow, and then he can fire no more
        [Fact]
        public void TheLastRupeePaysForTheLastArrow()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.Link.Inventory.Find(SecondaryItem.Arrow);
            game.GiveRupees(1).PutLinkAt(MiddleColumn, MiddleRow);

            game.Press(Keys.D1).StepUntil(() => game.CountFlying("Arrow") == 0, ArrowGoneFrames).Press(Keys.D1);

            Assert.Equal(0, game.Rupees());
            Assert.Equal(1, game.Sounds.CountPlayed(Sound.ArrowBoomerang));
        }

        // As in the NES, the B slot is empty, so B does nothing, until he finds something
        [Theory]
        [MemberData(nameof(BSlotKeys))]
        [Trait("WillChange", "NesItemRules")]
        public void TheBSlotKeysDoNothingBeforeLinkHasFoundAnything(Keys key)
        {
            using TestGame game = TestGame.Start();

            game.Press(key);

            Assert.Empty(game.Flying());
            Assert.Null(game.Link.EquippedItem);
        }

        // Bombs are found by having some, and then go into the empty B slot
        [Theory]
        [MemberData(nameof(BSlotKeys))]
        public void TheBSlotKeysDropABombOnceLinkHasSome(Keys key)
        {
            using TestGame game = TestGame.Start();
            game.GiveBombs(1);

            game.Press(key);

            Assert.Equal(["Bomb"], game.Flying());
            Assert.Equal(SecondaryItem.Bomb, game.Link.EquippedItem);
        }

        // Only the first item he finds goes into the empty B slot; after that it changes only on the inventory screen
        [Fact]
        public void OnlyTheFirstItemFoundGoesIntoTheBSlot()
        {
            using TestGame game = TestGame.Start();

            game.GiveBoomerang().GiveBow().GiveBombs(1);

            Assert.Equal(SecondaryItem.Boomerang, game.Link.EquippedItem);
        }

        // Each kind of item lying in the room, and what picking it up lets Link use
        [Theory]
        [InlineData("Bow", "Arrow")]
        [InlineData("BoomerangItem", "Boomerang")]
        [InlineData("MagicBoomerangItem", "Boomerang")]
        [InlineData("BombItem", "Bomb")]
        public void PickingUpAnItemFindsItAndPutsItInTheEmptyBSlot(string kind, string found)
        {
            SecondaryItem item = Enum.Parse<SecondaryItem>(found);
            using TestGame game = PlayerKit.InClosedRoom(RoomBuilder.Line("Item", kind, StartColumn, StartRow));

            game.Step();

            Assert.True(game.Link.Inventory.HasFound(item));
            Assert.Equal(item, game.Link.EquippedItem);
        }
    }
}
