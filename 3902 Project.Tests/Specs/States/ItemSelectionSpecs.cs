using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.States
{
    // F opens the inventory screen, where the game stands still, and F goes back to playing. What the cursor does on
    // it is in InventoryCursorSpecs
    public sealed class ItemSelectionSpecs
    {
        private const int TwoSeconds = 120; // frames
        private const int HeldFrames = 10;
        private const string StalfosRoom = "Room03_StalfosEast";

        [Fact]
        public void FOpensTheInventoryScreen()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.F);

            Assert.Equal(ItemSelection, game.State);
        }

        [Fact]
        public void FAgainGoesBackToPlaying()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.F).Press(Keys.F);

            Assert.Equal(Playing, game.State);
        }

        // F still down from the press that opened (or closed) the screen doesn't close (or open) it again
        [Fact]
        public void HoldingFOpensTheScreenOnce()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.F).Step(HeldFrames);

            Assert.Equal(ItemSelection, game.State);
        }

        [Fact]
        public void FStillHeldAfterClosingTheScreenDoesNotOpenItAgain()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.F).Hold(Keys.F).Step(HeldFrames);

            Assert.Equal(Playing, game.State);
        }

        [Fact]
        public void NothingInTheRoomMovesWhileTheInventoryIsOpen()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(StalfosRoom).WaitForRoomToAppear().Press(Keys.F);
            string before = game.Scene();

            game.Step(TwoSeconds);

            Assert.Equal(before, game.Scene());
        }

        // Only F and the cursor's keys work here: not pause, the sword, Link's walking or the room keys
        [Fact]
        public void TheOtherKeysDoNothingOnTheInventoryScreen()
        {
            using TestGame game = TestGame.Start();
            game.Press(Keys.F);
            Vector2 start = game.Link.Position;
            int mark = game.Sounds.Mark();

            game.Press(Keys.Space).Press(Keys.Z).Press(Keys.P).Hold(Keys.D).Step(HeldFrames);

            Assert.Equal(ItemSelection, game.State);
            Assert.Equal(Entrance, game.Room.Name);
            Assert.Equal(start, game.Link.Position);
            Assert.False(game.Sounds.PlayedSince(mark, Sound.SwordSlash));
        }

        // The arrow keys move the cursor instead
        [Fact]
        public void TheArrowKeysDoNotWalkLinkOnTheInventoryScreen()
        {
            using TestGame game = TestGame.Start();
            game.Press(Keys.F);
            Vector2 start = game.Link.Position;

            game.Hold(Keys.Up).Step(HeldFrames);

            Assert.Equal(start, game.Link.Position);
        }

        // Opening and closing the screen makes no sound
        [Fact]
        public void TheInventoryScreenIsSilent()
        {
            using TestGame game = TestGame.Start();

            game.Press(Keys.F).Press(Keys.Right).Press(Keys.G).Press(Keys.F);

            Assert.Empty(game.Sounds.SoundsPlayed);
        }
    }
}
