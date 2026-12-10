using Audio;
using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Input
{
    // The Konami code, typed while playing, all with the arrow keys or all with W A S D, fills Link's hearts with the
    // "secret" sound. Every key pressed counts towards it, and the keys still do what they always do
    public sealed class CheatCodeSpecs
    {
        private const int OneHeart = 1;

        private static readonly Keys[] ArrowCode =
            [Keys.Up, Keys.Up, Keys.Down, Keys.Down, Keys.Left, Keys.Right, Keys.Left, Keys.Right];

        private static readonly Keys[] WasdCode = [Keys.W, Keys.W, Keys.S, Keys.S, Keys.A, Keys.D, Keys.A, Keys.D];

        // Each code typed in two halves, and either half on its own
        private static readonly Keys[] ArrowFirstHalf = ArrowCode[..4];
        private static readonly Keys[] ArrowSecondHalf = ArrowCode[4..];
        private static readonly Keys[] WasdFirstHalf = WasdCode[..4];
        private static readonly Keys[] WasdSecondHalf = WasdCode[4..];

        // The arrow code with K (which does nothing) pressed in the middle, and with an extra up in front
        private static readonly Keys[] Interrupted =
            [Keys.Up, Keys.Up, Keys.Down, Keys.Down, Keys.K, Keys.Left, Keys.Right, Keys.Left, Keys.Right];

        private static readonly Keys[] ExtraUpFirst = [Keys.Up, .. ArrowCode];

        [Fact]
        public void TheWasdCodeFillsLinksHeartsWithTheSecretSound()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart);

            game.Type(WasdCode);

            Assert.Equal(GameSettings.MostHearts, game.Link.Health);
            Assert.Equal(1, game.Sounds.CountPlayed(Sound.Secret));
        }

        [Fact]
        public void HalfInArrowsAndHalfInWasdDoesNothing()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart);

            game.Type(ArrowFirstHalf).Type(WasdSecondHalf).Type(WasdFirstHalf).Type(ArrowSecondHalf);

            Assert.Equal(OneHeart, game.Link.Health);
            Assert.False(game.Sounds.Played(Sound.Secret));
        }

        [Fact]
        public void AnyOtherKeyInTheMiddleSpoilsIt()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart);

            game.Type(Interrupted);

            Assert.Equal(OneHeart, game.Link.Health);
        }

        // Only the last eight keys count, so whatever came before doesn't matter
        [Fact]
        public void KeysBeforeTheCodeDoNotSpoilIt()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart);

            game.Type(ExtraUpFirst);

            Assert.Equal(GameSettings.MostHearts, game.Link.Health);
        }

        [Fact]
        public void TypingItTwiceWorksTwice()
        {
            using TestGame game = TestGame.Start();

            game.Type(ArrowCode).SetHearts(OneHeart).Type(ArrowCode);

            Assert.Equal(GameSettings.MostHearts, game.Link.Health);
            Assert.Equal(2, game.Sounds.CountPlayed(Sound.Secret));
        }

        // He takes a step each way as it is typed, so he ends up where he started, facing the last way
        [Fact]
        public void LinkStillWalksWhileTheCodeIsTyped()
        {
            using TestGame game = TestGame.Start();
            Vector2 start = game.Link.Position;

            game.Press(Keys.Up);
            Assert.Equal(start - new Vector2(0, GameSettings.LinkWalkSpeed), game.Link.Position);

            game.Type(ArrowCode[1..]);
            Assert.Equal(start, game.Link.Position);
            Assert.Equal(Direction.Right, game.Facing);
        }

        // On the inventory screen the arrow keys move the cursor instead
        [Fact]
        public void TypedOnTheInventoryScreenItDoesNothing()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart).Press(Keys.F);

            game.Type(ArrowCode).Press(Keys.F).Step();

            Assert.Equal(OneHeart, game.Link.Health);
        }

        // The Space that pauses is a key typed like any other
        [Fact]
        public void PausingHalfWayThroughSpoilsIt()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(OneHeart);

            game.Type(ArrowFirstHalf).Press(Keys.Space).Press(Keys.Space).Type(ArrowSecondHalf);

            Assert.Equal(OneHeart, game.Link.Health);
        }

        // Starting the level again forgets the keys typed before
        [Fact]
        public void RestartingHalfWayThroughSpoilsIt()
        {
            using TestGame game = TestGame.Start();

            game.Type(ArrowFirstHalf).Press(Keys.R).SetHearts(OneHeart).Type(ArrowSecondHalf);

            Assert.Equal(OneHeart, game.Link.Health);
        }

        // With every heart already full, it still makes the sound
        [Fact]
        public void AtFullHeartsItStillPlaysTheSecretSound()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(GameSettings.MostHearts);

            game.Type(ArrowCode);

            Assert.Equal(GameSettings.MostHearts, game.Link.Health);
            Assert.True(game.Sounds.Played(Sound.Secret));
        }
    }
}
