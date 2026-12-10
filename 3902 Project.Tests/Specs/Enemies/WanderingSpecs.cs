using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // Stalfos and Goriyas walk freely (not tile by tile), a pixel a frame, up, down, left or right, turning a random
    // way every two seconds and whenever they reach the edge of the floor
    public sealed class WanderingSpecs
    {
        private const float Column = 6;
        private const float Row = 3;

        // Fifteen seconds of watching, at 60 frames a second
        private const int WatchFrames = 900;

        // Two seconds
        private const int TurnFrames = 120;

        // The furthest a tile-sized enemy's top-left corner goes across and down the floor
        private static readonly int RightmostX = RoomLayout.FloorBounds.Right - RoomLayout.TileSize;
        private static readonly int LowestY = RoomLayout.FloorBounds.Bottom - RoomLayout.TileSize;

        // Standing still (a Goriya waiting for its boomerang), or a pixel one of the four ways
        private static readonly Vector2[] FourWays =
            [Vector2.Zero, Vector2.UnitX, -Vector2.UnitX, Vector2.UnitY, -Vector2.UnitY];

        public static TheoryData<string> Wanderers { get; } = ["Stalfos", "Goriya", "BlueGoriya"];

        [Theory]
        [MemberData(nameof(Wanderers))]
        public void AWandererWalksAPixelAFrameUpDownLeftOrRight(string kind)
        {
            using TestGame game = EnemiesArena.Alone(kind, Column, Row).PutLinkOutOfReach();

            Vector2[] moves = EnemiesTracks.Moves(game.Track(game.TheEnemy(), WatchFrames));

            Assert.All(moves, move => Assert.Contains(move, FourWays));
            Assert.Contains(moves, move => move != Vector2.Zero);
        }

        [Theory]
        [MemberData(nameof(Wanderers))]
        public void AWandererNeverLeavesTheFloor(string kind)
        {
            using TestGame game = EnemiesArena.Alone(kind, Column, Row).PutLinkOutOfReach();
            IEnemy enemy = game.TheEnemy();

            Rectangle[] hitboxes = game.Record(WatchFrames, () => EnemiesProbe.HitboxOf(enemy));

            Assert.All(hitboxes, hitbox => Assert.True(RoomLayout.FloorBounds.Contains(hitbox)));
        }

        // It turns (perhaps the same way again) on every 120th frame it walks, and at the edge of the floor
        [Fact]
        public void AStalfosOnlyEverTurnsEveryTwoSecondsOrAtTheEdgeOfTheFloor()
        {
            using TestGame game = EnemiesArena.Alone("Stalfos", Column, Row).PutLinkOutOfReach();
            Vector2[] track = game.Track(game.TheEnemy(), WatchFrames);
            Vector2[] moves = EnemiesTracks.Moves(track);

            int[] turns = [.. Enumerable.Range(1, moves.Length - 1).Where(frame => moves[frame] != moves[frame - 1])];

            Assert.NotEmpty(turns);
            Assert.All(turns,
                frame => Assert.True((frame + 1) % TurnFrames == 0 || IsAtTheEdge(track[frame]), $"turned on {frame}"));
        }

        private static bool IsAtTheEdge(Vector2 at) =>
            at.X == RoomLayout.FloorBounds.Left || at.X == RightmostX
            || at.Y == RoomLayout.FloorBounds.Top || at.Y == LowestY;
    }
}
