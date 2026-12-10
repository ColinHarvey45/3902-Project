using System;
using System.Linq;
using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // Link's boomerang flies out the way he faces at 250 pixels a second for a second and a half (or until it hits
    // a wall), then comes back to his middle, where he catches it; only one is out at a time. He has found it in each
    [Trait("WillChange", "NesItemRules")]
    public sealed class BoomerangFlightSpecs
    {
        private const float Speed = 250; // pixels per second
        private const float FramesPerSecond = 60;
        private const int OutFrames = 90; // a second and a half
        private const int CaughtOnFrame = 180; // thrown on the first frame, it is back three seconds later
        private const float Reach = Speed * OutFrames / FramesPerSecond; // pixels
        private const float Rounding = 1; // pixels: hitboxes are placed to the whole pixel
        private const int MostFrames = 600;

        // It counts as caught once it is this close to Link's middle
        private const float CatchDistance = 8; // pixels

        // Where Link stands to throw it that way right across the floor
        public static TheoryData<string, float, float> Throws { get; } = new()
        {
            { "Up", 2, 6 }, { "Down", 2, 0 }, { "Left", 11, 1 }, { "Right", 0, 1 }
        };

        [Theory]
        [MemberData(nameof(Throws))]
        public void ItFliesOutASecondAndAHalfThenComesBackToLink(string way, float column, float row)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBoomerang();
            Point middle = game.PutLinkAt(column, row).Face(direction).LinkHitbox().Center;
            game.Press(Keys.D2);

            CollisionsFlight boomerang = CollisionsFlight.Newest(game, "Boomerang").FollowUntilGone(MostFrames);

            float[] along = [.. boomerang.Boxes.Select(box => Vector2.Dot((box.Center - middle).ToVector2(), direction.ToVector()))];
            int furthest = Array.IndexOf(along, along.Max());
            Assert.InRange(along[furthest], Reach - Rounding, Reach + Rounding);
            Assert.Equal(OutFrames, boomerang.StartFrame + furthest);
            Assert.Equal(CaughtOnFrame, boomerang.GoneOnFrame);
        }

        [Fact]
        public void ItFliesAtTwoHundredAndFiftyPixelsASecond()
        {
            const int Frames = 60;
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBoomerang();
            game.PutLinkAt(0, 1).Face(Direction.Right).Press(Keys.D2);
            CollisionsFlight boomerang = CollisionsFlight.Newest(game, "Boomerang");

            game.Step(Frames);

            float moved = boomerang.LastBox.Center.X - boomerang.FirstBox.Center.X;
            Assert.InRange(moved, Speed * Frames / FramesPerSecond - Rounding, Speed * Frames / FramesPerSecond + Rounding);
        }

        [Fact]
        public void ItTurnsBackAtAWallItReachesFirst()
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBoomerang();
            game.PutLinkAt(2, 1).Face(Direction.Up).Press(Keys.D2);

            CollisionsFlight boomerang = CollisionsFlight.Newest(game, "Boomerang").FollowUntilGone(MostFrames);

            // It turns back once it has just gone into the wall
            int deepest = boomerang.Boxes.Min(box => CollisionsRooms.GapBefore(box, Direction.Up, CollisionsRooms.FloorEdge(Direction.Up)));
            Assert.InRange(deepest, -(int)Math.Ceiling(Speed / FramesPerSecond), -1);
            Assert.True(boomerang.GoneOnFrame < CaughtOnFrame);
        }

        // Link walks off while it is out, and it comes back to wherever he is
        [Fact]
        public void ItComesBackToWhereLinkHasGone()
        {
            const int WalkFrames = 30;
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBoomerang();
            game.PutLinkAt(0, 1).Face(Direction.Right).Press(Keys.D2);
            CollisionsFlight boomerang = CollisionsFlight.Newest(game, "Boomerang");

            game.Hold(Keys.Down).Step(WalkFrames).Release(Keys.Down);
            boomerang.FollowUntilGone(MostFrames);

            float distance = Vector2.Distance(boomerang.LastBox.Center.ToVector2(), game.LinkHitbox().Center.ToVector2());
            Assert.InRange(distance, 0, CatchDistance + Rounding);
        }

        [Fact]
        public void OnlyOneCanBeOutAtATime()
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBoomerang();
            game.PutLinkAt(0, 1).Face(Direction.Right);

            game.Press(Keys.D2).Press(Keys.D2);
            Assert.Equal(1, game.CountFlying("Boomerang"));
            Assert.Equal(1, game.Sounds.CountPlayed(Sound.ArrowBoomerang));

            // Once it has been caught he can throw it again
            game.StepUntil(() => game.CountFlying("Boomerang") == 0, MostFrames).Press(Keys.D2);
            Assert.Equal(1, game.CountFlying("Boomerang"));
            Assert.Equal(2, game.Sounds.CountPlayed(Sound.ArrowBoomerang));
        }

        // Nothing fired in one room follows Link into the next, so he can throw again at once
        [Fact]
        public void LeavingTheRoomClearsItAway()
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBoomerang();
            game.PutLinkAt(0, 1).Face(Direction.Right).Press(Keys.D2);

            game.JumpTo("Room01_Entrance");
            Assert.Equal(0, game.CountFlying("Boomerang"));

            game.Press(Keys.D2);
            Assert.Equal(1, game.CountFlying("Boomerang"));
        }
    }
}
