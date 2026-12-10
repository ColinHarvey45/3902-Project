using System;
using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // Each fireball the Old Man's fires shoot goes straight at Link at 150 pixels a second, one every second and a
    // half. One that reaches him hurts him and goes, and solid blocks stop them
    public sealed class FireballFlightSpecs
    {
        private const float Speed = 150; // pixels per second
        private const float FramesPerSecond = 60;
        private const int FlightFrames = 20;
        private const float Rounding = 1; // pixels: hitboxes are placed to the whole pixel
        private const int ShotFrames = 90; // a second and a half between shots
        private const int MostFrames = 300;
        private const int StartingHearts = 3;

        // At 150 pixels a second a fireball goes 2 1/2 pixels a frame
        private static readonly int MostPixelsAFrame = (int)Math.Ceiling(Speed / FramesPerSecond);

        // Counted from the frame before the swing: it reaches the Old Man on the first frame, and the fire shoots on
        // the next
        private const int FirstShotOnFrame = 2;

        // One fire in the middle of the floor and the Old Man below it, where Link (just inside the bottom door, where
        // he starts) can reach him with his sword
        private static readonly string[] OneFire =
            [.. CollisionsRooms.WalledIn, "Block,FireBlock,5.5,3", "Npc,OldMan,5.5,5"];

        // Where Link goes once he has attacked the Old Man, and which way that is from the fire
        public static TheoryData<string, float, float> Targets { get; } = new()
        {
            { "Up", 5.5f, 0 }, { "Down", 5.5f, 6 }, { "Left", 2.5f, 3 }, { "Right", 8.5f, 3 }
        };

        // The fire aims at wherever Link is on the frame it shoots, the one after his sword reaches the Old Man
        [Theory]
        [MemberData(nameof(Targets))]
        public void AFireShootsStraightAtLinkAtAHundredAndFiftyPixelsASecond(string way, float column, float row)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(OneFire);
            game.Face(Direction.Up).Hold(Keys.Z).Step();

            game.PutLinkAt(column, row).Release(Keys.Z).Step();
            CollisionsFlight fireball = CollisionsFlight.Newest(game, "Fireball");
            game.Step(FlightFrames);

            Vector2 moved = (fireball.LastBox.Location - fireball.FirstBox.Location).ToVector2();
            Vector2 expected = direction.ToVector() * Speed * FlightFrames / FramesPerSecond;
            Assert.InRange(Vector2.Distance(moved, expected), 0, Rounding);
        }

        [Fact]
        public void TheFiresKeepShootingEveryOneAndAHalfSeconds()
        {
            using TestGame game = TestGame.InRoom(OneFire);
            CollisionsLaunches fireballs = CollisionsLaunches.Watch(game, "Fireball");
            int first = game.Frame + FirstShotOnFrame;

            game.Face(Direction.Up).Press(Keys.Z).Step(2 * ShotFrames);

            int[] everyShot = [first, first + ShotFrames, first + 2 * ShotFrames];
            Assert.Equal(everyShot, fireballs.Frames);
        }

        [Fact]
        public void AFireballThatReachesLinkHurtsHimAndGoes()
        {
            using TestGame game = TestGame.InRoom(OneFire);
            game.Face(Direction.Up).Press(Keys.Z);

            CollisionsFlight fireball = CollisionsFlight.Newest(game, "Fireball").FollowUntilGone(MostFrames);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.Contains(Sound.LinkHurt, game.SoundsInFrame(fireball.GoneOnFrame.Value));
        }

        // Even when it can't hurt him, as he is still flashing from a hit, the fireball is used up on him
        [Fact]
        public void AFireballGoesWhenItReachesLinkEvenWhileHeIsFlashing()
        {
            using TestGame game = TestGame.InRoom(OneFire);
            game.Face(Direction.Up).Press(Keys.Z).Press(Keys.E);

            CollisionsFlight fireball = CollisionsFlight.Newest(game, "Fireball").FollowUntilGone(MostFrames);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.InRange(CollisionsRooms.GapBefore(fireball.LastBox, Direction.Down, game.LinkHitbox().Top), 0, MostPixelsAFrame);
            Assert.Equal(1, game.Sounds.CountPlayed(Sound.LinkHurt));
        }

        [Fact]
        public void ASolidBlockStopsAFireball()
        {
            const int BlockColumn = 3;
            using TestGame game = TestGame.InRoom([.. OneFire, .. RoomBuilder.FloorWith('Q', BlockColumn, 3)]);
            game.Face(Direction.Up).Hold(Keys.Z).Step();

            game.PutLinkAt(1, 3).Release(Keys.Z).Step();
            CollisionsFlight fireball = CollisionsFlight.Newest(game, "Fireball").FollowUntilGone(MostFrames);

            int gap = CollisionsRooms.GapBefore(fireball.LastBox, Direction.Left, CollisionsProbe.Tile(BlockColumn, 3).Right);
            Assert.InRange(gap, 0, MostPixelsAFrame);
            Assert.Equal(StartingHearts, game.Link.Health);
        }
    }
}
