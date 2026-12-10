using Audio;
using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // Link's hearts, and being hurt (E hurts him, for testing): each hit takes a heart, knocks him back a little the
    // opposite way to how he faces, and makes him flash for a second, during which nothing can hurt him again
    public sealed class HurtSpecs
    {
        private const int StartingHearts = 3;
        private const int Knockback = 4; // pixels

        // He flashes in the frame he is hurt and the 58 after it, and is healthy again in the next
        private const int FlashFrames = 59;

        private const float MiddleColumn = 5;
        private const float MiddleRow = 3;

        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };

        private static readonly Keys[] ThreeMoreHits = [Keys.E, Keys.E, Keys.E];

        [Fact]
        public void LinkStartsWithThreeOfHisSixHearts()
        {
            using TestGame game = TestGame.Start();

            Assert.Equal(StartingHearts, game.Link.Health);
            Assert.Equal(GameSettings.MostHearts, game.Link.MaxHealth);
            Assert.Equal("Healthy", game.LinkHealth());
        }

        [Fact]
        public void EachHitTakesAHeartWithTheHurtSound()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            int mark = game.Sounds.Mark();

            game.Press(Keys.E);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.Equal("Damaged", game.LinkHealth());
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.LinkHurt));
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void AHitKnocksLinkBackTheOppositeWayToHowHeFaces(string facing)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Vector2 start = game.PutLinkAt(MiddleColumn, MiddleRow).Face(Way(facing)).Link.Position;

            game.Press(Keys.E);

            Assert.Equal(start - Unit(Way(facing)) * Knockback, game.Link.Position);
            Assert.Equal(Way(facing), game.Facing);
        }

        [Fact]
        public void LinkFlashesForASecondAfterAHit()
        {
            using TestGame game = PlayerKit.InClosedRoom();

            game.Hold(Keys.E).Step().Release(Keys.E).Step(FlashFrames - 1);
            Assert.Equal("Damaged", game.LinkHealth());

            game.Step();
            Assert.Equal("Healthy", game.LinkHealth());
        }

        [Fact]
        public void NothingHurtsLinkWhileHeFlashes()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Vector2 start = game.PutLinkAt(MiddleColumn, MiddleRow).Link.Position;
            int mark = game.Sounds.Mark();

            game.Press(Keys.E).Type(ThreeMoreHits);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.LinkHurt));
            Assert.Equal(start - Unit(Direction.Down) * Knockback, game.Link.Position);
        }

        // The keys are read before he stops flashing, so a hit in the frame he stops is still too soon
        [Fact]
        public void AHitInTheFrameLinkStopsFlashingDoesNothing()
        {
            using TestGame game = PlayerKit.InClosedRoom();

            game.Hold(Keys.E).Step().Release(Keys.E).Step(FlashFrames - 1).Press(Keys.E);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
        }

        [Fact]
        public void LinkCanBeHurtAgainOnceHeHasStoppedFlashing()
        {
            using TestGame game = PlayerKit.InClosedRoom();

            game.Hold(Keys.E).Step().Release(Keys.E).Step(FlashFrames).Press(Keys.E);

            Assert.Equal(StartingHearts - 2, game.Link.Health);
            Assert.Equal("Damaged", game.LinkHealth());
        }

        [Fact]
        public void LosingTheLastHeartIsGameOver()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.SetHearts(1);

            game.Hold(Keys.E).Step();

            Assert.Equal(0, game.Link.Health);
            Assert.Equal("GameOver", game.State);
            Assert.True(game.Sounds.Played(Sound.LinkDie));
        }
    }
}
