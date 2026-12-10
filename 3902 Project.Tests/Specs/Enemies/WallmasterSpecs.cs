using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // Wallmasters hide in the walls. Once one has waited 1 to 3 seconds, and Link is by a wall, it comes out of that
    // wall two tiles along from him, creeps out onto the floor, along the wall four tiles past him, and back in; only
    // one is out at a time. One that touches Link catches him instead of hurting him, holds him for a second, and
    // then he is back at the entrance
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

        // A second, at 60 frames a second
        private const int CarryFrames = 60;

        // Recorded (seed 1): with Link by a wall from the start, it comes out after this many frames
        private const int FramesToComeOut = 164;

        private const string Entrance = "Room01_Entrance";
        private const string SomewhereElse = "Room02_KeeseWest";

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

            Assert.Equal(FramesToComeOut, System.Array.IndexOf(hidden, false));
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
            Assert.Equal(
                [(new Vector2(0, -CreepSpeed), StepsOut), (new Vector2(CreepSpeed, 0), StepsAlong), (new Vector2(0, CreepSpeed), StepsOut)],
                Legs(EnemiesTracks.Moves(path)));
        }

        // A tile out of the wall, less the step it has taken by the time it is first seen; then four tiles along
        private const int StepsOut = RoomLayout.TileSize / (int)CreepSpeed - 1;
        private const int StepsAlong = TilesAlong * RoomLayout.TileSize / (int)CreepSpeed;

        // Several Wallmasters, and Link by a wall for thirty seconds
        [Fact]
        public void OnlyOneWallmasterIsOutOfTheWallsAtATime()
        {
            string[] lines = [.. Enumerable.Repeat(RoomBuilder.Line("Enemy", "Wallmaster", Column, Row), 3)];
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, lines).PutLinkOutOfReach();

            int[] outAtOnce = game.Record(LongWatchFrames, () => game.Enemies().Count(enemy => !EnemiesProbe.IsHidden(enemy)));

            Assert.Equal(1, outAtOnce.Max());
        }

        [Fact]
        public void AWallmasterThatTouchesLinkCatchesHimWithoutHurtingHim()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row);
            int hearts = game.Link.Health;

            game.StepUntil(() => EnemiesProbe.IsHoldingLink(game.TheEnemy()), LongWatchFrames);

            Assert.Equal("Held", game.LinkState);
            Assert.Equal(hearts, game.Link.Health);
            Assert.False(game.Sounds.Played(Sound.LinkHurt));
        }

        [Fact]
        public void ACaughtLinkIsHeldWhereTheWallmasterIsAndCantWalkSwingOrUseItems()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row).GiveBombs(1);
            IEnemy wallmaster = game.TheEnemy();
            game.StepUntil(() => EnemiesProbe.IsHoldingLink(wallmaster), LongWatchFrames).Step();
            int mark = game.Sounds.Mark();

            game.Hold(Keys.Left).Step().Press(Keys.Z).Press(Keys.D1).Press(Keys.D3).ReleaseAll();

            Assert.Equal(EnemiesProbe.PositionOf(wallmaster), game.Link.Position);
            Assert.Equal("Held", game.LinkState);
            Assert.DoesNotContain(game.Sounds.Requests.Skip(mark), request => request.Name == nameof(Audio.AudioManager.Play));
        }

        [Fact]
        public void ASecondAfterItCatchesHimLinkIsBackAtTheEntranceUnhurt()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row);
            int hearts = game.Link.Health;
            game.StepUntil(() => EnemiesProbe.IsHoldingLink(game.TheEnemy()), LongWatchFrames);
            int caught = game.Frame;

            game.StepUntil(() => game.Room.Name == Entrance, CarryFrames + 1);

            Assert.Equal(CarryFrames, game.Frame - caught);
            Assert.Equal(RoomLayout.EntryPosition(Direction.Down), game.Link.Position);
            Assert.Equal(hearts, game.Link.Health);
            Assert.Equal("Standing", game.LinkState);
            Assert.Equal("Playing", game.State);
        }

        [Fact]
        public void LeavingTheRoomWhileCaughtLetsLinkGoAndSendsTheWallmasterBackIntoTheWall()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row);
            IEnemy wallmaster = game.TheEnemy();
            game.StepUntil(() => EnemiesProbe.IsHoldingLink(wallmaster), LongWatchFrames);

            game.JumpTo(SomewhereElse);

            Assert.Equal("Standing", game.LinkState);
            Assert.True(EnemiesProbe.IsHidden(wallmaster));
            Assert.False(EnemiesProbe.IsHoldingLink(wallmaster));
        }

        // The straight stretches of a path: each step, and how many times in a row it was taken
        private static (Vector2 Step, int Times)[] Legs(Vector2[] moves)
        {
            System.Collections.Generic.List<(Vector2 Step, int Times)> legs = [];
            foreach (Vector2 move in moves)
            {
                if (legs.Count > 0 && legs[^1].Step == move)
                    legs[^1] = (move, legs[^1].Times + 1);
                else
                    legs.Add((move, 1));
            }

            return [.. legs];
        }
    }
}
