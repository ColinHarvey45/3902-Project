using System;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.States
{
    // On the inventory screen (F) the arrow keys move the cursor over the items Link has found, boomerang, bombs and
    // bow from left to right, wrapping round at both ends, and G puts the one under it in his B slot. Items he hasn't
    // found aren't there, and with none found there is no cursor and G does nothing
    public sealed class InventoryCursorSpecs
    {
        private const string NesItemRules = "NesItemRules";

        // The item in the B slot, the arrow key pressed once on the screen, and the item G then equips
        public static TheoryData<string, Keys, string> OneStep { get; } = new()
        {
            { "Bomb", Keys.Right, "Arrow" },
            { "Bomb", Keys.Down, "Arrow" },
            { "Bomb", Keys.Left, "Boomerang" },
            { "Bomb", Keys.Up, "Boomerang" },
            { "Arrow", Keys.Left, "Bomb" },
            { "Boomerang", Keys.Right, "Bomb" },
            { "Arrow", Keys.Right, "Boomerang" },
            { "Arrow", Keys.Down, "Boomerang" },
            { "Boomerang", Keys.Left, "Arrow" },
            { "Boomerang", Keys.Up, "Arrow" }
        };

        public static TheoryData<string> Items { get; } = new() { "Arrow", "Boomerang", "Bomb" };

        [Theory]
        [MemberData(nameof(OneStep))]
        [Trait("WillChange", NesItemRules)]
        public void AnArrowKeyMovesTheCursorOneItemAndWrapsRound(string equipped, Keys key, string chosen)
        {
            using TestGame game = EverythingFound();
            game.Equip(Enum.Parse<SecondaryItem>(equipped));

            game.Press(Keys.F).Press(key).Press(Keys.G);

            Assert.Equal(Enum.Parse<SecondaryItem>(chosen), game.Link.EquippedItem);
        }

        // G straight away equips what is already equipped
        [Theory]
        [MemberData(nameof(Items))]
        [Trait("WillChange", NesItemRules)]
        public void TheCursorStartsOnTheEquippedItem(string equipped)
        {
            using TestGame game = EverythingFound();
            SecondaryItem item = Enum.Parse<SecondaryItem>(equipped);
            game.Equip(item);

            game.Press(Keys.F).Press(Keys.G);

            Assert.Equal(item, game.Link.EquippedItem);
        }

        [Fact]
        [Trait("WillChange", NesItemRules)]
        public void ThreeStepsTheSameWayComeBackRound()
        {
            using TestGame game = EverythingFound();
            game.Equip(SecondaryItem.Arrow);

            game.Press(Keys.F).Type(Keys.Right, Keys.Right, Keys.Right).Press(Keys.G);

            Assert.Equal(SecondaryItem.Arrow, game.Link.EquippedItem);
        }

        [Fact]
        [Trait("WillChange", NesItemRules)]
        public void MovingTheCursorWithoutGLeavesTheBSlotAlone()
        {
            using TestGame game = EverythingFound();
            game.Equip(SecondaryItem.Bomb);

            game.Press(Keys.F).Press(Keys.Right).Press(Keys.F);

            Assert.Equal(SecondaryItem.Bomb, game.Link.EquippedItem);
        }

        // Each time the screen opens, the cursor goes back to the equipped item, wherever it was left
        [Fact]
        [Trait("WillChange", NesItemRules)]
        public void ReopeningTheScreenPutsTheCursorBackOnTheEquippedItem()
        {
            using TestGame game = EverythingFound();
            game.Equip(SecondaryItem.Bomb);

            game.Press(Keys.F).Press(Keys.Right).Press(Keys.F).Press(Keys.F).Press(Keys.G);

            Assert.Equal(SecondaryItem.Bomb, game.Link.EquippedItem);
        }

        // Only the arrow keys move it, not W A S D
        [Fact]
        [Trait("WillChange", NesItemRules)]
        public void WasdDoesNotMoveTheCursor()
        {
            using TestGame game = EverythingFound();
            game.Equip(SecondaryItem.Bomb);

            game.Press(Keys.F).Type(Keys.W, Keys.A, Keys.S, Keys.D).Press(Keys.G);

            Assert.Equal(SecondaryItem.Bomb, game.Link.EquippedItem);
        }

        // Link walking up as F is pressed: the up key, still down, doesn't move the cursor when the screen opens
        [Fact]
        [Trait("WillChange", NesItemRules)]
        public void AnArrowKeyAlreadyHeldWhenTheScreenOpensDoesNotMoveTheCursor()
        {
            using TestGame game = EverythingFound();
            game.Equip(SecondaryItem.Bomb);

            game.Hold(Keys.Up).Step().Press(Keys.F).Release(Keys.Up).Press(Keys.G);

            Assert.Equal(SecondaryItem.Bomb, game.Link.EquippedItem);
        }

        // The B key (X) then uses the item chosen on the screen
        [Fact]
        [Trait("WillChange", NesItemRules)]
        public void TheChosenItemIsTheOneTheBKeyUses()
        {
            using TestGame game = EverythingFound();
            game.Equip(SecondaryItem.Bomb);

            game.Press(Keys.F).Press(Keys.Right).Press(Keys.G).Press(Keys.F).Hold(Keys.X).Step();

            Assert.Contains(game.Projectiles, projectile => Labels.Of(projectile) == "Arrow");
        }

        // The bombs, which he hasn't found, are skipped over both ways
        [Theory]
        [InlineData(Keys.Right)]
        [InlineData(Keys.Left)]
        public void TheCursorSkipsAnItemLinkHasNotFound(Keys key)
        {
            using TestGame game = TestGame.Start();
            game.GiveBoomerang().GiveBow();

            game.Press(Keys.F).Press(key).Press(Keys.G);

            Assert.Equal(SecondaryItem.Arrow, game.Link.EquippedItem);
        }

        [Fact]
        public void WithOnlyOneItemFoundTheCursorStaysOnIt()
        {
            using TestGame game = TestGame.Start();
            game.GiveBombs(1);

            game.Press(Keys.F).Type(Keys.Right, Keys.Left, Keys.Down).Press(Keys.G);

            Assert.Equal(SecondaryItem.Bomb, game.Link.EquippedItem);
        }

        // With nothing found there is nothing to choose, so the B slot stays empty
        [Fact]
        public void GDoesNothingBeforeLinkHasFoundAnything()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.F).Type(Keys.Right, Keys.Left).Press(Keys.G).Press(Keys.F);

            Assert.Null(game.Link.EquippedItem);
            Assert.Equal("Playing", game.State);
        }

        // Link having found all three items, with rupees for arrows and a bomb
        private static TestGame EverythingFound()
        {
            return TestGame.Start().GiveBow().GiveBoomerang().GiveBombs(1);
        }
    }
}
