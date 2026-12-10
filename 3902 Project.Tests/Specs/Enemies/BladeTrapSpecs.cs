using System;
using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;
using static Tests.Support.EnemiesWeapons;

namespace Tests.Specs.Enemies
{
    // A Blade Trap waits until Link lines up with it across or down the room, then shoots out at him at 4 pixels a
    // frame to the middle of the room (where a trap from the other side would meet it), and slides back home at a
    // pixel a frame. A trap that starts in the middle goes right across, until a wall or a block stops it. Nothing
    // can hurt it, and it doesn't stop a room being cleared
    public sealed class BladeTrapSpecs
    {
        private const float ChargeSpeed = 4; // pixels per frame
        private const float ReturnSpeed = 1; // pixels per frame
        private const int WatchFrames = 600; // ten seconds

        // It spends a frame at home seeing Link lined up before it moves
        private const int SeeingFrames = 1;

        private const float LastColumn = RoomLayout.FloorColumns - 1;
        private const float LastRow = RoomLayout.FloorRows - 1;

        // From a corner, it charges to the middle of the room less half its own size: 5 tiles across, or 2.5 down
        private const float AcrossDistance = 5 * RoomLayout.TileSize;
        private const float DownDistance = 2.5f * RoomLayout.TileSize;

        // A trap in each corner, where Link stands to line up with it (out of its reach), and the way it charges
        public static TheoryData<float, float, float, float, string> Charges { get; } = new()
        {
            { 0, 0, 6, 0, "Right" }, { 0, 0, 0, 4, "Down" },
            { LastColumn, 0, 5, 0, "Left" }, { LastColumn, 0, LastColumn, 4, "Down" },
            { 0, LastRow, 6, LastRow, "Right" }, { 0, LastRow, 0, 2, "Up" },
            { LastColumn, LastRow, 5, LastRow, "Left" }, { LastColumn, LastRow, LastColumn, 2, "Up" }
        };

        public static TheoryData<string> Weapons { get; } = [Sword, Arrow, Bomb, Boomerang];

        [Fact]
        public void ABladeTrapWaitsWhileLinkIsntLinedUpWithIt()
        {
            using TestGame game = EnemiesArena.Alone("BladeTrap", 0, 0).PutLinkAt(1, 1);
            IEnemy trap = game.TheEnemy();

            Vector2[] track = game.Track(trap, WatchFrames);

            Assert.All(track, at => Assert.Equal(RoomLayout.TilePosition(0, 0), at));
        }

        [Theory]
        [MemberData(nameof(Charges))]
        public void ABladeTrapShootsOutAtLinkToTheMiddleOfTheRoomAndSlidesBackSlowly(float column, float row,
            float linkColumn, float linkRow, string way)
        {
            using TestGame game = EnemiesArena.Alone("BladeTrap", column, row).PutLinkAt(linkColumn, linkRow);
            Vector2 direction = Enum.Parse<Direction>(way).ToVector();
            float distance = direction.X != 0 ? AcrossDistance : DownDistance;
            int chargeFrames = (int)(distance / ChargeSpeed);
            int returnFrames = (int)(distance / ReturnSpeed);

            Vector2[] moves = EnemiesTracks.Moves(game.Track(game.TheEnemy(), SeeingFrames + chargeFrames + returnFrames));

            Assert.Equal(Vector2.Zero, moves[0]);
            Assert.All(moves.Skip(SeeingFrames).Take(chargeFrames), move => Assert.Equal(direction * ChargeSpeed, move));
            Assert.All(moves.Skip(SeeingFrames + chargeFrames), move => Assert.Equal(-direction * ReturnSpeed, move));
            Assert.Equal(RoomLayout.TilePosition(column, row), EnemiesProbe.PositionOf(game.TheEnemy()));
        }

        [Fact]
        public void ABladeTrapGoesStraightOutAgainOnceItIsHomeIfLinkIsStillLinedUp()
        {
            using TestGame game = EnemiesArena.Alone("BladeTrap", 0, 0).PutLinkAt(6, 0);
            int charge = (int)(AcrossDistance / ChargeSpeed);
            int back = (int)(AcrossDistance / ReturnSpeed);

            int home = SeeingFrames + charge + back;

            Vector2[] moves = EnemiesTracks.Moves(game.Track(game.TheEnemy(), home + SeeingFrames + 1));

            Assert.Equal(Vector2.Zero, moves[home]);
            Assert.Equal(new Vector2(ChargeSpeed, 0), moves[home + SeeingFrames]);
        }

        // In the middle there is no "middle of the room" ahead of it, so it would go right across: here a block
        // two tiles along stops it, flush against the block, and it slides back
        [Fact]
        public void ABladeTrapInTheMiddleChargesUntilABlockStopsItThenSlidesBack()
        {
            const float TrapColumn = 6, TrapRow = 3, BlockColumn = 9;
            string[] lines = [RoomBuilder.Line("Enemy", "BladeTrap", TrapColumn, TrapRow), .. RoomBuilder.FloorWith('Q', (int)BlockColumn, (int)TrapRow)];
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, lines).PutLinkAt(LastColumn, TrapRow);
            IEnemy trap = game.TheEnemy();

            Vector2[] track = game.Track(trap, WatchFrames);

            Vector2 againstTheBlock = RoomLayout.TilePosition(BlockColumn - 1, TrapRow);
            int stopped = Array.IndexOf(track, againstTheBlock);
            Assert.True(stopped > 0);
            Assert.All(track, at => Assert.True(at.X <= againstTheBlock.X));
            Assert.Contains(RoomLayout.TilePosition(TrapColumn, TrapRow), track.Skip(stopped));
        }

        [Fact]
        public void ABladeTrapThatReachesLinkHurtsHim()
        {
            using TestGame game = EnemiesArena.Alone("BladeTrap", 0, 0).PutLinkAt(3, 0);
            int hearts = game.Link.Health;

            game.Step((int)(AcrossDistance / ChargeSpeed));

            Assert.Equal(hearts - 1, game.Link.Health);
            Assert.True(game.Sounds.Played(Sound.LinkHurt));
        }

        [Theory]
        [MemberData(nameof(Weapons))]
        public void NothingLinkHasCanHurtABladeTrap(string weapon)
        {
            using TestGame game = EnemiesArena.Alone("BladeTrap", 0, 0).ArmLink();
            IEnemy trap = game.TheEnemy();
            int mark = game.Sounds.Mark();

            game.Strike(trap, weapon, Direction.Right);

            Assert.True(game.IsInRoom(trap));
            Assert.Null(EnemiesProbe.HitPointsOf(trap));
            Assert.Equal(0, EnemiesFights.HitsHeardSince(game, mark));
        }

        // The arrow isn't used up on it, as on an enemy it hurts, but flies on to the wall
        [Fact]
        public void AnArrowFliesStraightThroughABladeTrap()
        {
            using TestGame game = EnemiesArena.Alone("BladeTrap", 0, 3).ArmLink();
            IEnemy trap = game.TheEnemy();
            game.PutLinkBeside(trap, Direction.Right).Face(Direction.Left).Press(Keys.D1).PutLinkAt(LastColumn, 0);

            bool[] overTheTrap = game.Record(WatchFrames / 10,
                () => game.Projectiles.Any(arrow => EnemiesProbe.HitboxOf(arrow).Intersects(EnemiesProbe.HitboxOf(trap))));

            Assert.Contains(true, overTheTrap);
        }

        [Fact]
        public void ARoomWithOnlyBladeTrapsLeftInItIsCleared()
        {
            using TestGame game = EnemiesArena.Alone("BladeTrap", 0, 0);

            Assert.True(game.Room.IsCleared);
        }
    }
}
