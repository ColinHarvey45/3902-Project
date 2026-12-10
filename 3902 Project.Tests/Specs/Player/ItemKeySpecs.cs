using System;
using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Player
{
    // The item keys: 1, 2 and 3 (or the numpad's) for the arrow, the boomerang and a bomb, and X or B for whichever
    // is in Link's B slot. Link has picked up the bow, the boomerang and four bombs (see PlayerKit)
    public sealed class ItemKeySpecs
    {
        private const float LinkColumn = 5;
        private const float LinkRow = 3;

        // Each key, what it sends flying, and the sound it makes
        public static TheoryData<Keys, string, string> NumberKeys { get; } = new()
        {
            { Keys.D1, "Arrow", nameof(Sound.ArrowBoomerang) },
            { Keys.NumPad1, "Arrow", nameof(Sound.ArrowBoomerang) },
            { Keys.D2, "Boomerang", nameof(Sound.ArrowBoomerang) },
            { Keys.NumPad2, "Boomerang", nameof(Sound.ArrowBoomerang) },
            { Keys.D3, "Bomb", nameof(Sound.BombDrop) },
            { Keys.NumPad3, "Bomb", nameof(Sound.BombDrop) }
        };

        // The key, the item in the B slot, and what it sends flying
        public static TheoryData<Keys, string, string> BSlotKeys { get; } = new()
        {
            { Keys.X, nameof(SecondaryItem.Arrow), "Arrow" },
            { Keys.B, nameof(SecondaryItem.Arrow), "Arrow" },
            { Keys.X, nameof(SecondaryItem.Boomerang), "Boomerang" },
            { Keys.B, nameof(SecondaryItem.Boomerang), "Boomerang" },
            { Keys.X, nameof(SecondaryItem.Bomb), "Bomb" },
            { Keys.B, nameof(SecondaryItem.Bomb), "Bomb" }
        };

        public static TheoryData<Keys> ItemKeys { get; } = new() { Keys.D1, Keys.D2, Keys.D3 };

        private static readonly Keys[] AllThreeItems = [Keys.D1, Keys.D2, Keys.D3];

        [Theory]
        [MemberData(nameof(NumberKeys))]
        public void EachNumberKeyUsesItsItemWithItsSound(Keys key, string flying, string sound)
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);
            int mark = game.Sounds.Mark();

            game.Press(key);

            Assert.Equal([flying], game.Flying());
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Enum.Parse<Sound>(sound)));
        }

        [Theory]
        [MemberData(nameof(BSlotKeys))]
        public void XAndBUseTheItemInTheBSlot(Keys key, string equipped, string flying)
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Equip(Enum.Parse<SecondaryItem>(equipped));

            game.Press(key);

            Assert.Equal([flying], game.Flying());
        }

        // Pressed in the same frame, they go in the order of the keys: 1, 2, 3
        [Fact]
        public void AllThreeItemsCanBeUsedInOneFrame()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);

            game.Hold(AllThreeItems).Step();

            Assert.Equal(["Arrow", "Boomerang", "Bomb"], game.Flying());
        }

        // He doesn't change pose to use an item, as he does in the NES
        [Theory]
        [MemberData(nameof(ItemKeys))]
        public void UsingAnItemLeavesLinkStanding(Keys key)
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);

            game.Hold(key).Step();

            Assert.Equal("Standing", game.LinkState);
        }

        // A key only works once per press: holding it down uses the item once
        [Theory]
        [MemberData(nameof(ItemKeys))]
        public void HoldingAnItemKeyDownUsesTheItemOnce(Keys key)
        {
            const int AWhile = 45; // frames, past the arrow's half-second wait
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);

            game.Hold(key).Step(AWhile);

            Assert.Single(game.Flying());
        }
    }
}
