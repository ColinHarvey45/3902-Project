using System;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // Wallmasters hide in the walls. Once one has waited 1 to 3 seconds, and Link is by a wall, it comes out of that
    // wall two tiles along from him, creeps out onto the floor, along the wall four tiles past him, and back in; only
    // one is out at a time. (What one does when it touches Link is in WallmasterCatchSpecs)
    public sealed class WallmasterSpecs
    {
        // Where its line puts it doesn't matter
        private const float Column = 7.5f;
        private const float Row = 2;

        private const float MiddleColumn = 5.5f;
        private const float MiddleRow = 3;

        private const int WatchFrames = 600; // ten seconds
        private const int LongWatchFrames = 1800; // thirty seconds
        private const int ShortestWait = 60; // frames: a second
        private const int LongestWait = 180; // frames: three seconds

        private const float CreepSpeed = 2; // pixels per frame
        private const int TilesAhead = 2;
        private const int TilesAlong = 4;

        // A tile out of the wall, less the step it has taken by the time it is first seen; then four tiles along
        private const int StepsOut = RoomLayout.TileSize / (int)CreepSpeed - 1;
        private const int StepsAlong = TilesAlong * RoomLayout.TileSize / (int)CreepSpeed;

        // Recorded (seed 1): with Link by a wall from the start, it comes out after this many frames
        private const int FramesToComeOut = 164;

        private const int Several = 3;

        [Fact]
        public void AWallmasterStaysHiddenInTheWallWhileLinkKeepsAwayFromTheWalls()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row).PutLinkAt(MiddleColumn, MiddleRow);
            IEnemy wallmaster = game.TheEnemy();

            Rectangle[] hitboxes = game.Record(WatchFrames, () => EnemiesProbe.HitboxOf(wallmaster));

            Assert.All(hitboxes, hitbox => Assert.True(hitbox.IsEmpty));
            Assert.True(EnemiesProbe.IsHidden(wallmaster));
        }

        [Fact]
        public void AWallmasterComesOutOnceItHasWaitedBetweenOneAndThreeSecondsAndLinkIsByAWall()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row).PutLinkOutOfReach();
            IEnemy wallmaster = game.TheEnemy();

            bool[] hidden = game.Record(LongestWait, () => EnemiesProbe.IsHidden(wallmaster));

            Assert.Equal(FramesToComeOut, Array.IndexOf(hidden, false));
            Assert.InRange(FramesToComeOut, ShortestWait, LongestWait);
        }

        [Fact]
        public void AWallmasterThatHasWaitedComesOutAsSoonAsLinkGetsToAWall()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row).PutLinkAt(MiddleColumn, MiddleRow);
            IEnemy wallmaster = game.TheEnemy();
            game.Step(LongestWait);

            game.PutLinkOutOfReach().Step();

            Assert.False(EnemiesProbe.IsHidden(wallmaster));
        }

        // Link is in the gap in the bottom wall, by the middle of it: it comes out of the bottom wall two tiles to his
        // left, up onto the floor (it is first seen one step out), right along the wall past him, and back down into it
        [Fact]
        public void AWallmasterCreepsOutTwoTilesFromLinkAlongTheWallPastHimAndBackIn()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row).PutLinkOutOfReach();
            IEnemy wallmaster = game.TheEnemy();
            game.StepUntil(() => !EnemiesProbe.IsHidden(wallmaster), LongestWait);

            (Vector2 At, bool Hidden)[] frames = game.Record(LongestWait + LongestWait,
                () => (EnemiesProbe.PositionOf(wallmaster), EnemiesProbe.IsHidden(wallmaster)));
            Vector2[] path = [.. frames.TakeWhile(frame => !frame.Hidden).Select(frame => frame.At)];

            float outOfTheWall = RoomLayout.FloorBounds.Bottom - CreepSpeed;
            Assert.Equal(new Vector2(game.Link.Position.X - TilesAhead * RoomLayout.TileSize, outOfTheWall), path[0]);
            (Vector2, int)[] legs =
            [
                (new Vector2(0, -CreepSpeed), StepsOut),
                (new Vector2(CreepSpeed, 0), StepsAlong),
                (new Vector2(0, CreepSpeed), StepsOut)
            ];
            Assert.Equal(legs, EnemiesTracks.Legs(EnemiesTracks.Moves(path)));
        }

        // Several Wallmasters, and Link by a wall for thirty seconds
        [Fact]
        public void OnlyOneWallmasterIsOutOfTheWallsAtATime()
        {
            string[] lines = [.. Enumerable.Repeat(RoomBuilder.Line("Enemy", "Wallmaster", Column, Row), Several)];
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, lines).PutLinkOutOfReach();

            int[] outAtOnce = game.Record(LongWatchFrames,
                () => game.Enemies().Count(enemy => !EnemiesProbe.IsHidden(enemy)));

            Assert.Equal(1, outAtOnce.Max());
        }
    }
}
