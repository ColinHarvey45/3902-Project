using System.Collections.Generic;
using System.Linq;
using Audio;
using Microsoft.Xna.Framework;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // Aquamentus breathes three fireballs to the left in a fan, two and a half seconds after he appears and every three
    // and a half seconds after that (his mouth stays open for one), at 150 pixels a second. They hurt Link
    public sealed class AquamentusFireballSpecs
    {
        private const float Speed = 150; // pixels per second
        private const float FramesPerSecond = 60;
        private const int FirstBreath = 150; // frames after he has appeared
        private const int BetweenBreaths = 210; // frames
        private const int Fireballs = 3;
        private const int FlightFrames = 20;
        private const float Rounding = 1; // pixels: hitboxes are placed to the whole pixel
        private const int MostFrames = 600;
        private const int StartingHearts = 3;
        private const int MostPixelsAFrame = 3; // at 150 pixels a second, 2 1/2 a frame

        // The outer two go this far up or down for every pixel left
        private const float Spread = 0.4f;

        // Aquamentus on the right of the room, as in his room, with Link behind him in the top-right corner, out of
        // the way of the fireballs
        private static readonly string[] Lair = [.. CollisionsRooms.WalledIn, "Enemy,Aquamentus,9,2"];

        [Fact]
        public void HeBreathesThreeFireballsEveryThreeAndAHalfSeconds()
        {
            using TestGame game = TestGame.InRoom(Lair);
            game.PutLinkAt(11, 0);
            int appeared = game.Frame;
            CollisionsLaunches fireballs = CollisionsLaunches.Watch(game, "Fireball");

            game.Step(FirstBreath + 2 * BetweenBreaths);

            IEnumerable<int> breaths = Enumerable.Range(0, Fireballs).SelectMany(
                breath => Enumerable.Repeat(appeared + FirstBreath + breath * BetweenBreaths, Fireballs));
            Assert.Equal(breaths, fireballs.Frames);
        }

        [Fact]
        public void TheFireballsFlyLeftInAFan()
        {
            using TestGame game = TestGame.InRoom(Lair);
            game.PutLinkAt(11, 0).Step(FirstBreath);
            IReadOnlyList<CollisionsFlight> fireballs = CollisionsFlight.All(game, "Fireball");

            game.Step(FlightFrames);

            float across = Speed / new Vector2(1, Spread).Length() * FlightFrames / FramesPerSecond;
            Vector2[] expected =
            [
                new Vector2(-across, -across * Spread),
                new Vector2(-Speed * FlightFrames / FramesPerSecond, 0),
                new Vector2(-across, across * Spread)
            ];
            for (int i = 0; i < Fireballs; i++)
            {
                Vector2 moved = (fireballs[i].LastBox.Location - fireballs[i].FirstBox.Location).ToVector2();
                Assert.InRange(Vector2.Distance(moved, expected[i]), 0, Rounding);
            }
        }

        // The middle one flies along the row his mouth is on, which never changes as he only paces left and right
        [Fact]
        public void AFireballThatReachesLinkHurtsHimAndGoes()
        {
            using TestGame game = TestGame.InRoom(Lair);
            game.PutLinkAt(2, 2).Step(FirstBreath);
            CollisionsFlight straight = CollisionsFlight.All(game, "Fireball")[1];

            straight.FollowUntilGone(MostFrames);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.Contains(Sound.LinkHurt, game.SoundsInFrame(straight.GoneOnFrame.Value));
            Assert.InRange(CollisionsRooms.GapBefore(straight.LastBox, Direction.Left, game.LinkHitbox().Right), 0, MostPixelsAFrame);
        }

        [Fact]
        public void TheFireballsStopAtTheLeftWall()
        {
            using TestGame game = TestGame.InRoom(Lair);
            game.PutLinkAt(11, 0).Step(FirstBreath);
            CollisionsFlight straight = CollisionsFlight.All(game, "Fireball")[1];

            straight.FollowUntilGone(MostFrames);

            int gap = CollisionsRooms.GapBefore(straight.LastBox, Direction.Left, CollisionsRooms.FloorEdge(Direction.Left));
            Assert.InRange(gap, 0, MostPixelsAFrame);
        }
    }
}
