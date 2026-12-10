using System;
using Audio;
using Microsoft.Xna.Framework;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // Link picks up every item his hitbox overlaps, each with its own sound, and it is gone from the room. Several in
    // one frame are picked up last first, in the room's order
    public sealed class PickupSpecs
    {
        // An item two rows above where Link starts, out of his reach until he is put on it
        private const float Column = 5.5f;
        private const float Row = 4;

        private static readonly Sound[] HeartThenRupee = [Sound.GetHeart, Sound.GetRupee];

        // Each kind of item, and the sound it makes as Link picks it up
        public static TheoryData<string, string> Items { get; } = new()
        {
            { "Heart", "GetHeart" }, { "HeartContainer", "GetItem" }, { "Rupee", "GetRupee" }, { "TriforcePiece", "Fanfare" },
            { "Fairy", "GetItem" }, { "Key", "GetHeart" }, { "Map", "GetItem" }, { "Compass", "GetItem" },
            { "Bow", "GetItem" }, { "BoomerangItem", "GetItem" }, { "MagicBoomerangItem", "GetItem" },
            { "BombItem", "GetItem" }, { "Clock", "GetItem" }
        };

        // How many pixels Link's hitbox overlaps an item's (0: they only touch), and whether he picks it up
        public static TheoryData<int, bool> Overlaps { get; } = new() { { 0, false }, { 1, true } };

        [Theory]
        [MemberData(nameof(Items))]
        public void LinkPicksUpAnItemHeTouchesWithItsSound(string kind, string sound)
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, RoomBuilder.Line("Item", kind, Column, Row)]);
            game.PutLinkAt(Column, Row);

            game.Step();

            Assert.Equal(0, game.ItemsLeft());
            Assert.Contains(Enum.Parse<Sound>(sound), game.SoundsInFrame(game.Frame));
        }

        // The rupee comes first in the room file, so is picked up second
        [Fact]
        public void ItemsPickedUpTogetherGoLastFirst()
        {
            using TestGame game = TestGame.InRoom(
                [.. CollisionsRooms.WalledIn, RoomBuilder.Line("Item", "Rupee", Column, Row), RoomBuilder.Line("Item", "Heart", Column, Row)]);
            game.PutLinkAt(Column, Row);

            game.Step();

            Assert.Equal(0, game.ItemsLeft());
            Assert.Equal(HeartThenRupee, game.SoundsInFrame(game.Frame));
        }

        [Theory]
        [MemberData(nameof(Overlaps))]
        public void LinksHitboxHasToOverlapTheItem(int overlap, bool pickedUp)
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, RoomBuilder.Line("Item", "Rupee", Column, Row)]);
            Rectangle item = CollisionsProbe.Tile(Column, Row);
            Point size = game.LinkHitbox().Size;
            game.PutLinkHitboxAt(new Point(item.Left - size.X + overlap, item.Top));

            game.Step();

            Assert.Equal(pickedUp ? 0 : 1, game.ItemsLeft());
            Assert.Equal(pickedUp, game.Sounds.Played(Sound.GetRupee));
        }

        // Out of reach, nothing is picked up
        [Fact]
        public void AnItemLinkDoesntTouchStays()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, RoomBuilder.Line("Item", "Key", Column, Row)]);

            game.Step();

            Assert.Equal(1, game.ItemsLeft());
            Assert.Equal(0, game.Link.Inventory.Keys);
        }
    }
}
