using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // Walking with WASD or the arrow keys: one step of Link's walking speed every frame a key is held, facing the way
    // he walks, from the very first frame, and stopping dead the frame it is let go of
    public sealed class WalkingSpecs
    {
        private const int WalkFrames = 10;

        // The middle of the floor, with room to walk a long way every way
        private const float MiddleColumn = 5;
        private const float MiddleRow = 3;

        // Each move key and the way it walks Link
        public static TheoryData<Keys, string> MoveKeys { get; } = new()
        {
            { Keys.W, "Up" }, { Keys.A, "Left" }, { Keys.S, "Down" }, { Keys.D, "Right" },
            { Keys.Up, "Up" }, { Keys.Left, "Left" }, { Keys.Down, "Down" }, { Keys.Right, "Right" }
        };

        public static TheoryData<Keys, string> LetterKeys { get; } = new()
        {
            { Keys.W, "Up" }, { Keys.A, "Left" }, { Keys.S, "Down" }, { Keys.D, "Right" }
        };

        // He starts facing the other way, so the key has to turn him too
        [Theory]
        [MemberData(nameof(MoveKeys))]
        public void HoldingAMoveKeyTurnsLinkThatWayAndWalksHimOneStepAFrame(Keys key, string way)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(MiddleColumn, MiddleRow).Face(Back(Way(way)));
            Vector2 start = game.Link.Position;

            game.Hold(key).Step(WalkFrames);

            Assert.Equal(start + Unit(Way(way)) * GameSettings.LinkWalkSpeed * WalkFrames, game.Link.Position);
            Assert.Equal(Way(way), game.Facing);
            Assert.Equal("Walking", game.LinkState);
        }

        [Theory]
        [MemberData(nameof(LetterKeys))]
        public void LettingGoStopsLinkThatFrameStillFacingTheWayHeWalked(Keys key, string way)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(MiddleColumn, MiddleRow).Hold(key).Step(WalkFrames);
            Vector2 walkedTo = game.Link.Position;

            game.Release(key).Step();
            Assert.Equal("Standing", game.LinkState);
            Assert.Equal(walkedTo, game.Link.Position);

            game.Step(WalkFrames);
            Assert.Equal(walkedTo, game.Link.Position);
            Assert.Equal(Way(way), game.Facing);
        }

        [Fact]
        public void ChangingKeysTurnsLinkAndWalksHimTheNewWayInTheSameFrame()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(MiddleColumn, MiddleRow).Hold(Keys.D).Step(WalkFrames);
            Vector2 walkedTo = game.Link.Position;

            game.Release(Keys.D).Hold(Keys.W).Step();

            Assert.Equal(Direction.Up, game.Facing);
            Assert.Equal("Walking", game.LinkState);
            Assert.Equal(walkedTo + Unit(Direction.Up) * GameSettings.LinkWalkSpeed, game.Link.Position);
        }

        [Fact]
        public void LinkStandsStillFacingDownUntilAKeyIsPressed()
        {
            using TestGame game = TestGame.Start();
            Vector2 start = game.Link.Position;

            game.Step(WalkFrames);

            Assert.Equal(start, game.Link.Position);
            Assert.Equal(Direction.Down, game.Facing);
            Assert.Equal("Standing", game.LinkState);
        }
    }
}
