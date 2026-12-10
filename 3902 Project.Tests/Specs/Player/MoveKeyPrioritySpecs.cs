using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // Link only walks in four directions, so when more than one move key is held one of them wins: up, then down,
    // then left, then right, whichever was pressed first and whether it is a letter or an arrow
    public sealed class MoveKeyPrioritySpecs
    {
        private const int WalkFrames = 10;
        private const float MiddleColumn = 5;
        private const float MiddleRow = 3;

        // Two keys held together, and the way Link walks
        public static TheoryData<Keys, Keys, string> TwoKeys { get; } = new()
        {
            { Keys.W, Keys.S, "Up" }, { Keys.W, Keys.A, "Up" }, { Keys.W, Keys.D, "Up" },
            { Keys.S, Keys.A, "Down" }, { Keys.S, Keys.D, "Down" }, { Keys.A, Keys.D, "Left" },
            { Keys.Up, Keys.Down, "Up" }, { Keys.Up, Keys.Left, "Up" }, { Keys.Up, Keys.Right, "Up" },
            { Keys.Down, Keys.Left, "Down" }, { Keys.Down, Keys.Right, "Down" }, { Keys.Left, Keys.Right, "Left" },

            // A letter and an arrow
            { Keys.Right, Keys.W, "Up" }, { Keys.D, Keys.Up, "Up" }, { Keys.Left, Keys.S, "Down" },
            { Keys.A, Keys.Down, "Down" }, { Keys.Right, Keys.A, "Left" }, { Keys.D, Keys.Left, "Left" }
        };

        private static readonly Keys[] AllFourLetters = [Keys.W, Keys.A, Keys.S, Keys.D];

        [Theory]
        [MemberData(nameof(TwoKeys))]
        public void WhenTwoMoveKeysAreHeldOnlyTheOneThatWinsWalksLink(Keys one, Keys other, string winner)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(MiddleColumn, MiddleRow);
            Vector2 start = game.Link.Position;

            game.Hold(one, other).Step(WalkFrames);

            Assert.Equal(start + Unit(Way(winner)) * GameSettings.LinkWalkSpeed * WalkFrames, game.Link.Position);
            Assert.Equal(Way(winner), game.Facing);
        }

        [Fact]
        public void WithAllFourHeldLinkWalksUp()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(MiddleColumn, MiddleRow);
            Vector2 start = game.Link.Position;

            game.Hold(AllFourLetters).Step(WalkFrames);

            Assert.Equal(start + Unit(Direction.Up) * GameSettings.LinkWalkSpeed * WalkFrames, game.Link.Position);
        }

        // It isn't the key pressed first that wins: up, pressed while he walks right, turns him at once
        [Fact]
        public void PressingUpWhileWalkingRightTurnsLinkUpStraightAway()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(MiddleColumn, MiddleRow).Hold(Keys.D).Step(WalkFrames);
            Vector2 walkedTo = game.Link.Position;

            game.Hold(Keys.W).Step();

            Assert.Equal(Direction.Up, game.Facing);
            Assert.Equal(walkedTo + Unit(Direction.Up) * GameSettings.LinkWalkSpeed, game.Link.Position);
        }

        // ...whereas right, pressed while he walks up, makes no difference until up is let go of
        [Fact]
        public void PressingRightWhileWalkingUpChangesNothingUntilUpIsLetGo()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(MiddleColumn, MiddleRow).Hold(Keys.W).Step();
            Vector2 walkedTo = game.Link.Position;

            game.Hold(Keys.D).Step();
            Assert.Equal(Direction.Up, game.Facing);
            Assert.Equal(walkedTo + Unit(Direction.Up) * GameSettings.LinkWalkSpeed, game.Link.Position);

            game.Release(Keys.W).Step();
            Assert.Equal(Direction.Right, game.Facing);
        }
    }
}
