using System.Collections.Generic;
using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Items
{
    // The dungeon's one-off items: the map, the compass and the magic boomerang are kept, and the triforce wins the
    // game. The bow, the boomerang, the clock and the fairy do nothing yet
    public sealed class FoundItemSpecs
    {
        // Where Link starts in a spec room: an item put there is picked up in the first frame
        private const float StartColumn = 5.5f;
        private const float StartRow = 6;
        private const int StartingHearts = 3;

        // Each one-off item, and what Link has once he has picked it up
        public static TheoryData<string, string> KeptItems { get; } = new()
        {
            { "Map", "map" }, { "Compass", "compass" },
            { "MagicBoomerangItem", "magic boomerang" }, { "TriforcePiece", "triforce" }
        };

        public static TheoryData<string> ItemsThatDoNothing { get; } = new() { "Clock", "Fairy" };
        public static TheoryData<string> WeaponsThatDoNothingYet { get; } = new() { "Bow", "BoomerangItem" };

        [Theory]
        [MemberData(nameof(KeptItems))]
        public void LinkKeepsTheOneOffItemsHePicksUp(string kind, string has)
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", kind, StartColumn, StartRow));
            Assert.Empty(WhatLinkHas(game));

            game.Step();

            Assert.Equal([has], WhatLinkHas(game));
        }

        [Fact]
        public void PickingUpTheTriforceWinsTheGameWithTheFanfare()
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", "TriforcePiece", StartColumn, StartRow));

            game.Step();

            Assert.Equal("Win", game.State);
            Assert.True(game.Sounds.Played(Sound.Fanfare));
        }

        // His boomerang is then the magic one, which flies on past the second and a half a plain one turns back at
        [Fact]
        public void PickingUpTheMagicBoomerangMakesLinksBoomerangMagic()
        {
            const float LeftEnd = 0;
            const float MiddleRow = 3;
            const int FramesOut = 90;
            using TestGame game = PlayerKit.InClosedRoomWithKit(
                RoomBuilder.Line("Item", "MagicBoomerangItem", StartColumn, StartRow));
            game.PutLinkAt(LeftEnd, MiddleRow).Face(Direction.Right).Press(Keys.D2).Step(FramesOut - 2);
            int furthestForAPlainOne = game.BoxOf("Boomerang").X;

            Assert.True(game.HasMagicBoomerang());
            Assert.True(game.Step().BoxOf("Boomerang").X > furthestForAPlainOne);
        }

        [Theory]
        [MemberData(nameof(ItemsThatDoNothing))]
        public void TheClockAndTheFairyDoNothing(string kind)
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", kind, StartColumn, StartRow));

            game.Step();

            Assert.Empty(WhatLinkHas(game));
            Assert.Equal(StartingHearts, game.Link.Health);
        }

        // Later Link will need them to fire arrows and throw the boomerang, and the first he finds goes in his B slot
        [Theory]
        [MemberData(nameof(WeaponsThatDoNothingYet))]
        [Trait("WillChange", "NesItemRules")]
        public void TheBowAndTheBoomerangDoNothingYet(string kind)
        {
            using TestGame game = TestGame.InRoom(RoomBuilder.Line("Item", kind, StartColumn, StartRow));

            game.Step();

            Assert.Empty(WhatLinkHas(game));
            Assert.Equal(SecondaryItem.Bomb, game.Link.EquippedItem);
        }

        // Everything Link carries, by name: any rupees, keys or bombs, and each one-off item he has
        private static List<string> WhatLinkHas(TestGame game)
        {
            List<string> has = [];
            AddIf(has, game.Rupees() > 0, "rupees");
            AddIf(has, game.DoorKeys() > 0, "keys");
            AddIf(has, game.Bombs() > 0, "bombs");
            AddIf(has, game.HasMap(), "map");
            AddIf(has, game.HasCompass(), "compass");
            AddIf(has, game.HasMagicBoomerang(), "magic boomerang");
            AddIf(has, game.HasTriforce(), "triforce");
            return has;
        }

        private static void AddIf(List<string> list, bool condition, string item)
        {
            if (condition)
                list.Add(item);
        }
    }
}
