using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // An arrow leaves Link's middle and flies the way he faces at 200 pixels a second, until it reaches a wall or,
    // through an open door, the edge of the room. Link has found the bow in each, with rupees to pay for the arrows
    [Trait("WillChange", "NesItemRules")]
    public sealed class ArrowFlightSpecs
    {
        private const float Speed = 200; // pixels per second
        private const float FramesPerSecond = 60;
        private const int FlightFrames = 45; // as far as an arrow from the middle of the room goes without hitting a wall
        private const int MostFramesToHitAWall = 300;

        // Hitboxes are placed to the whole pixel, so a measurement can be a pixel out
        private const float Rounding = 1; // pixels

        // At 200 pixels a second an arrow goes 3 1/3 pixels a frame, so it stops at most that far short of a wall
        private const int MostPixelsAFrame = 4;

        // An arrow is 16 x 5 sheet pixels, lying the way it flies
        private const int Length = 64; // pixels
        private const int Thickness = 20; // pixels

        // Link in the middle of the floor, in line with the door in every wall
        private const float MiddleColumn = 5.5f;
        private const float MiddleRow = 3;

        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };

        // Where Link stands to fire that way at a wall rather than at the door in it
        public static TheoryData<string, float, float> AtAWall { get; } = new()
        {
            { "Up", 2, 3 }, { "Down", 2, 3 }, { "Left", 5.5f, 1 }, { "Right", 5.5f, 1 }
        };

        [Theory]
        [MemberData(nameof(Ways))]
        public void AnArrowFliesTheWayLinkFacesAtTwoHundredPixelsASecond(string way)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBow();
            game.PutLinkAt(MiddleColumn, MiddleRow).Face(direction).Press(Keys.D1);
            CollisionsFlight arrow = CollisionsFlight.Newest(game, "Arrow");

            game.Step(FlightFrames);

            Vector2 moved = (arrow.LastBox.Center - arrow.FirstBox.Center).ToVector2();
            Vector2 expected = direction.ToVector() * Speed * FlightFrames / FramesPerSecond;
            Assert.InRange(Vector2.Distance(moved, expected), 0, Rounding);
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void AnArrowLeavesFromLinksMiddleLyingTheWayItFlies(string way)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBow();
            game.PutLinkAt(MiddleColumn, MiddleRow).Face(direction).Hold(Keys.D1).Step();

            // It has already flown one frame's worth
            Rectangle arrow = CollisionsFlight.Newest(game, "Arrow").FirstBox;
            Vector2 fromMiddle = (arrow.Center - game.LinkHitbox().Center).ToVector2();
            Assert.InRange(Vector2.Distance(fromMiddle, direction.ToVector() * Speed / FramesPerSecond), 0, Rounding);

            bool upOrDown = direction is Direction.Up or Direction.Down;
            Assert.Equal(upOrDown ? new Point(Thickness, Length) : new Point(Length, Thickness), arrow.Size);
        }

        [Theory]
        [MemberData(nameof(AtAWall))]
        public void AnArrowStopsAtTheWallItReaches(string way, float column, float row)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBow();
            game.PutLinkAt(column, row).Face(direction).Press(Keys.D1);

            CollisionsFlight arrow = CollisionsFlight.Newest(game, "Arrow").FollowUntilGone(MostFramesToHitAWall);

            int gap = CollisionsRooms.GapBefore(arrow.LastBox, direction, CollisionsRooms.FloorEdge(direction));
            Assert.InRange(gap, 0, MostPixelsAFrame);
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void AnArrowFiredThroughAnOpenDoorStopsAtTheEdgeOfTheRoom(string way)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(CollisionsRooms.OpenDoors).GiveBow();
            game.PutLinkAt(MiddleColumn, MiddleRow).Face(direction).Press(Keys.D1);

            CollisionsFlight arrow = CollisionsFlight.Newest(game, "Arrow").FollowUntilGone(MostFramesToHitAWall);

            int gap = CollisionsRooms.GapBefore(arrow.LastBox, direction, CollisionsRooms.RoomEdge(direction));
            Assert.InRange(gap, 0, MostPixelsAFrame);
        }
    }
}
