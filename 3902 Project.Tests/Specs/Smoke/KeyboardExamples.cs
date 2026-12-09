using System;
using Audio;
using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Smoke
{
    // Examples of playing the game from the keyboard (TestGame.Hold, Press and Type) and listening to it (SoundLog)
    public sealed class KeyboardExamples
    {
        private const int WalkFrames = 10;

        // A clear stretch of the entrance's floor, between the statues, with room to walk every way
        private const float ClearColumn = 5.5f;
        private const float ClearRow = 2;

        private static readonly Keys[] KonamiCode =
            [Keys.Up, Keys.Up, Keys.Down, Keys.Down, Keys.Left, Keys.Right, Keys.Left, Keys.Right];

        // Each move key and the way it walks Link, by name: a public test can't take the game's own (internal) types
        public static TheoryData<Keys, string> MoveKeys { get; } = new()
        {
            { Keys.W, "Up" }, { Keys.A, "Left" }, { Keys.S, "Down" }, { Keys.D, "Right" },
            { Keys.Up, "Up" }, { Keys.Left, "Left" }, { Keys.Down, "Down" }, { Keys.Right, "Right" }
        };

        [Theory]
        [MemberData(nameof(MoveKeys))]
        public void HoldingAMoveKeyWalksLinkThatWayEveryFrame(Keys key, string way)
        {
            using TestGame game = TestGame.Start();
            game.PutLinkAt(ClearColumn, ClearRow);
            Vector2 start = game.Link.Position;
            Direction direction = Enum.Parse<Direction>(way);

            game.Hold(key).Step(WalkFrames);

            Assert.Equal(start + direction.ToVector() * GameSettings.LinkWalkSpeed * WalkFrames, game.Link.Position);
            Assert.Equal(direction, game.Facing);
            Assert.Equal("Walking", game.LinkState);
        }

        [Fact]
        public void UpWinsOverRightWhenBothAreHeld()
        {
            using TestGame game = TestGame.Start();
            game.PutLinkAt(ClearColumn, ClearRow);
            float startX = game.Link.Position.X;

            game.Hold(Keys.Up, Keys.Right).Step();

            Assert.Equal(Direction.Up, game.Facing);
            Assert.Equal(startX, game.Link.Position.X);
        }

        [Fact]
        public void TypingTheKonamiCodeFillsLinksHeartsWithTheSecretSound()
        {
            using TestGame game = TestGame.Start();
            game.SetHearts(1);
            int mark = game.Sounds.Mark();

            game.Type(KonamiCode);

            Assert.Equal(game.Link.MaxHealth, game.Link.Health);
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.Secret));
        }
    }
}
