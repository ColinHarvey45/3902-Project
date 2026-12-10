using System;
using Audio;
using Microsoft.Xna.Framework;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // The wave a spin attack sends out: from a tile in front of Link's middle, the way he faces, at 300 pixels a
    // second, until it hits a wall, a solid block or the first enemy it reaches (which it hurts as the sword does)
    public sealed class SwordWaveSpecs
    {
        private const float Speed = 300; // pixels per second
        private const float FramesPerSecond = 60;
        private const int FlightFrames = 20;
        private const float Rounding = 1; // pixels: hitboxes are placed to the whole pixel
        private const int MostPixelsAFrame = 5;
        private const int MostFrames = 300;

        // The wave is 16 x 16 sheet pixels, and its hitbox is all of it
        private const int Size = 64; // pixels

        private const float MiddleColumn = 5.5f;
        private const float MiddleRow = 3;
        private const int GoriyaHealth = 3;

        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };

        // Where Link stands to send the wave at a wall rather than at the door in it
        public static TheoryData<string, float, float> AtAWall { get; } = new()
        {
            { "Up", 2, 3 }, { "Down", 2, 3 }, { "Left", 5.5f, 1 }, { "Right", 5.5f, 1 }
        };

        [Theory]
        [MemberData(nameof(Ways))]
        public void TheWaveStartsATileInFrontOfLinksMiddle(string way)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            game.PutLinkAt(MiddleColumn, MiddleRow).Face(direction).SpinAttack();

            // It has already flown one frame's worth
            Rectangle wave = CollisionsFlight.Newest(game, "SwordWave").FirstBox;
            Vector2 fromMiddle = (wave.Center - game.LinkHitbox().Center).ToVector2();
            Vector2 expected = direction.ToVector() * (Size + Speed / FramesPerSecond);
            Assert.InRange(Vector2.Distance(fromMiddle, expected), 0, Rounding);
            Assert.Equal(new Point(Size, Size), wave.Size);
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void TheWaveFliesTheWayLinkFacesAtThreeHundredPixelsASecond(string way)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            game.PutLinkAt(MiddleColumn, MiddleRow).Face(direction).SpinAttack();
            CollisionsFlight wave = CollisionsFlight.Newest(game, "SwordWave");

            game.Step(FlightFrames);

            Vector2 moved = (wave.LastBox.Center - wave.FirstBox.Center).ToVector2();
            Vector2 expected = direction.ToVector() * Speed * FlightFrames / FramesPerSecond;
            Assert.InRange(Vector2.Distance(moved, expected), 0, Rounding);
        }

        [Theory]
        [MemberData(nameof(AtAWall))]
        public void TheWaveStopsAtTheWallItReaches(string way, float column, float row)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            game.PutLinkAt(column, row).Face(direction).SpinAttack();

            CollisionsFlight wave = CollisionsFlight.Newest(game, "SwordWave").FollowUntilGone(MostFrames);

            int gap = CollisionsRooms.GapBefore(wave.LastBox, direction, CollisionsRooms.FloorEdge(direction));
            Assert.InRange(gap, 0, MostPixelsAFrame);
        }

        [Fact]
        public void ASolidBlockStopsTheWave()
        {
            const int BlockColumn = 9;
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, .. RoomBuilder.FloorWith('Q', BlockColumn, 3)]);
            game.PutLinkAt(2, MiddleRow).Face(Direction.Right).SpinAttack();

            CollisionsFlight wave = CollisionsFlight.Newest(game, "SwordWave").FollowUntilGone(MostFrames);

            int gap = CollisionsRooms.GapBefore(wave.LastBox, Direction.Right, CollisionsProbe.Tile(BlockColumn, 3).Left);
            Assert.InRange(gap, 0, MostPixelsAFrame);
        }

        // Out of reach of the spin itself, a Goriya further along the row is hit by the wave alone, which ends there
        [Fact]
        public void TheWaveHurtsTheFirstEnemyItReachesAsTheSwordDoesAndEnds()
        {
            using TestGame game = TestGame.InRoom(
                [.. CollisionsRooms.WalledIn, "Floor,............", "Floor,............", "Floor,QQQQQQQQQQQQ",
                    "Floor,............", "Floor,QQQQQQQQQQQQ", "Floor,............", "Floor,............",
                    "Enemy,Goriya,7,3", "Enemy,Goriya,10,3"]);
            CollisionsEnemy nearer = CollisionsEnemy.At(game, 0);
            CollisionsEnemy further = CollisionsEnemy.At(game, 1);
            game.PutLinkAt(0, MiddleRow).Face(Direction.Right).SpinAttack();

            CollisionsFlight wave = CollisionsFlight.Newest(game, "SwordWave").FollowUntilGone(MostFrames);

            Assert.Equal(GoriyaHealth - 1, nearer.HitPoints);
            Assert.Equal(GoriyaHealth, further.HitPoints);
            Assert.True(wave.LastBox.Right < further.Box.Left);
            Assert.True(game.Sounds.Played(Sound.EnemyHit));
        }
    }
}
