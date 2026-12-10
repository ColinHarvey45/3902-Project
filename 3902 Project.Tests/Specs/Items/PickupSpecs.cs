using System;
using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Items
{
    // Link picks up any item his hitbox touches, in that frame: it makes its sound and is gone from the room for good
    public sealed class PickupSpecs
    {
        // Where Link starts in a spec room: an item put there is picked up in the first frame
        private const float StartColumn = 5.5f;
        private const float StartRow = 6;

        // Each kind of item, by its name in the room files, and the sound it makes as he picks it up
        public static TheoryData<string, string> ItemSounds { get; } = new()
        {
            { "Heart", nameof(Sound.GetHeart) },
            { "HeartContainer", nameof(Sound.GetItem) },
            { "Rupee", nameof(Sound.GetRupee) },
            { "BombItem", nameof(Sound.GetItem) },
            { "Key", nameof(Sound.GetHeart) },
            { "Map", nameof(Sound.GetItem) },
            { "Compass", nameof(Sound.GetItem) },
            { "TriforcePiece", nameof(Sound.Fanfare) },
            { "Bow", nameof(Sound.GetItem) },
            { "BoomerangItem", nameof(Sound.GetItem) },
            { "MagicBoomerangItem", nameof(Sound.GetItem) },
            { "Clock", nameof(Sound.GetItem) },
            { "Fairy", nameof(Sound.GetItem) }
        };

        [Theory]
        [MemberData(nameof(ItemSounds))]
        public void PickingUpAnItemMakesItsSoundAndTakesItOutOfTheRoom(string kind, string sound)
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", kind, StartColumn, StartRow));
            Assert.Single(game.ItemsLying());

            game.Step();

            Assert.Empty(game.ItemsLying());
            Assert.Equal(1, game.Sounds.CountPlayed(Enum.Parse<Sound>(sound)));
        }

        [Fact]
        public void AnItemOutOfLinksReachStaysWhereItIs()
        {
            const float TwoTilesUp = StartRow - 2;
            const int AWhile = 60; // frames
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", "Rupee", StartColumn, TwoTilesUp));

            game.Step(AWhile);

            Assert.Equal(["Rupee"], game.ItemsLying());
            Assert.Equal(0, game.Rupees());
        }

        // The rupee's hitbox (8 x 16 sheet pixels) starts 72 pixels above his: 24 steps take him to its edge
        [Fact]
        public void LinkPicksUpAnItemInTheFrameHisHitboxFirstOverlapsIt()
        {
            const float TwoTilesUp = StartRow - 2;
            const int StepsToItsEdge = 24;
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", "Rupee", StartColumn, TwoTilesUp));

            game.Hold(Keys.W).Step(StepsToItsEdge);
            Assert.Equal(0, game.Rupees());

            game.Step();
            Assert.Equal(1, game.Rupees());
            Assert.Empty(game.ItemsLying());
        }

        [Fact]
        public void LinkPicksUpEveryItemHeTouchesInTheSameFrame()
        {
            using TestGame game = TestGame.InRoom(
                RoomBuilder.Line("Item", "Rupee", StartColumn, StartRow),
                RoomBuilder.Line("Item", "Key", StartColumn, StartRow));

            game.Step();

            Assert.Equal(1, game.Rupees());
            Assert.Equal(1, game.DoorKeys());
            Assert.Empty(game.ItemsLying());
        }

        // Most items stay put; the fairy flutters about, but never off the floor. It starts well away from Link
        [Fact]
        public void TheFairyFluttersAboutTheFloor()
        {
            const float MiddleColumn = 5;
            const float MiddleRow = 1;
            const int TwoSeconds = 120; // frames
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", "Fairy", MiddleColumn, MiddleRow));
            Rectangle start = game.ItemBox();

            for (int frame = 0; frame < TwoSeconds; frame++)
            {
                game.Step();
                Assert.True(RoomLayout.FloorBounds.Contains(game.ItemBox()));
            }

            Assert.NotEqual(start, game.ItemBox());
        }
    }
}
