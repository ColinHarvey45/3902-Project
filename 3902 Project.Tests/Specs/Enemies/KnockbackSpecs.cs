using System;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // A blow an enemy survives knocks it back a whole tile, straight away from the blow, quickly (8 pixels a frame),
    // unless the edge of the floor or a block stops it first. Aquamentus is too big to be knocked back
    public sealed class KnockbackSpecs
    {
        private const float Column = 5;
        private const float Row = 3;
        private const int KnockbackSpeed = 8; // pixels per frame
        private const int KnockbackFrames = RoomLayout.TileSize / KnockbackSpeed;

        // Long enough for a boomerang thrown from beside an enemy to reach it and stun it
        private const int BoomerangReachFrames = 6;

        // Half a tile right of the middle of the floor, with a block one tile to its left: knocked left, it can only
        // go half a tile before it is against the block
        private const float NearBlockColumn = 5.5f;
        private const int BlockColumn = 4;

        // Aquamentus paces half a pixel a frame
        private const float PaceSpeed = 0.5f; // pixels per frame

        public static TheoryData<string> Sides { get; } = ["Left", "Right", "Up", "Down"];

        // A Goriya on each edge of the floor, and the side Link hits it from, which knocks it into the wall
        public static TheoryData<float, float, string> AgainstTheWalls { get; } = new()
        {
            { 0, Row, "Right" }, { RoomLayout.FloorColumns - 1, Row, "Left" }, { Column, 0, "Down" },
            { Column, RoomLayout.FloorRows - 1, "Up" }
        };

        [Theory]
        [MemberData(nameof(Sides))]
        public void ASwordBlowKnocksAGoriyaAWholeTileStraightAwayFromLink(string side)
        {
            using TestGame game = EnemiesArena.Alone("Goriya", Column, Row);
            IEnemy goriya = game.TheEnemy();
            Direction from = Enum.Parse<Direction>(side);

            game.PutLinkBeside(goriya, from).Hold(Keys.Z).Step().Release(Keys.Z).RetreatFrom(goriya);
            Vector2[] track = game.Track(goriya, KnockbackFrames);

            Vector2 away = from.Opposite().ToVector();
            Assert.All(EnemiesTracks.Moves(track), move => Assert.Equal(away * KnockbackSpeed, move));
            Assert.Equal(track[0] + away * RoomLayout.TileSize, track[^1]);
        }

        [Theory]
        [MemberData(nameof(AgainstTheWalls))]
        public void AGoriyaKnockedIntoTheWallStaysOnTheFloor(float column, float row, string side)
        {
            using TestGame game = EnemiesArena.Alone("Goriya", column, row).ArmLink();
            IEnemy goriya = game.TheEnemy();
            Direction from = Enum.Parse<Direction>(side);
            game.ThrowBoomerang(goriya, from).Step(BoomerangReachFrames);

            game.PutLinkBeside(goriya, from).Hold(Keys.Z).Step().Release(Keys.Z).RetreatFrom(goriya);
            Vector2[] track = game.Track(goriya, KnockbackFrames);

            Assert.Equal(2, EnemiesProbe.HitPointsOf(goriya));
            Assert.All(track, at => Assert.Equal(track[0], at));
            Assert.True(EnemiesArena.IsOnFloor(goriya));
        }

        [Fact]
        public void AGoriyaKnockedTowardsABlockStopsAgainstIt()
        {
            string[] lines = EnemiesArena.EnemyAndBlock("Goriya", NearBlockColumn, Row, BlockColumn, (int)Row);
            using TestGame game = EnemiesArena.InArena(TestGame.DefaultSeed, lines).ArmLink();
            IEnemy goriya = game.TheEnemy();
            game.ThrowBoomerang(goriya, Direction.Right).Step(BoomerangReachFrames);

            game.PutLinkBeside(goriya, Direction.Right).Hold(Keys.Z).Step().Release(Keys.Z).RetreatFrom(goriya);
            float hitAtY = EnemiesProbe.PositionOf(goriya).Y;
            game.Step(KnockbackFrames);

            Vector2 againstTheBlock = new(RoomLayout.TilePosition(BlockColumn + 1, Row).X, hitAtY);
            Assert.Equal(againstTheBlock, EnemiesProbe.PositionOf(goriya));
        }

        [Fact]
        public void ABombKnocksABlueGoriyaAWholeTileAwayFromTheMiddleOfItsBlast()
        {
            using TestGame game = EnemiesArena.Alone("BlueGoriya", Column, Row).ArmLink();
            IEnemy goriya = game.TheEnemy();
            game.ThrowBoomerang(goriya, Direction.Left).Step(BoomerangReachFrames);
            game.GiveBombs(1).PutLinkBeside(goriya, Direction.Left).Press(Keys.D3).RetreatFrom(goriya);

            game.StepUntil(() => !game.Blast().IsEmpty, MostFramesToExplode);
            Vector2 hitAt = EnemiesProbe.PositionOf(goriya);
            Vector2 fromBlast = EnemiesProbe.HitboxOf(goriya).Center.ToVector2() - game.Blast().Center.ToVector2();
            game.Step(KnockbackFrames);

            Assert.Equal(hitAt + fromBlast.ToDirection().ToVector() * RoomLayout.TileSize, EnemiesProbe.PositionOf(goriya));
        }

        [Fact]
        public void AquamentusIsTooBigToBeKnockedBack()
        {
            using TestGame game = EnemiesArena.Alone("Aquamentus", NearBlockColumn + 2, Row - 1);
            IEnemy boss = game.TheEnemy();

            game.SwingAt(boss);
            Vector2[] track = game.Track(boss, KnockbackFrames);

            Assert.Equal(5, EnemiesProbe.HitPointsOf(boss));
            Assert.All(EnemiesTracks.Moves(track), move => Assert.Equal(PaceSpeed, Math.Abs(move.X)));
            Assert.All(track, at => Assert.Equal(track[0].Y, at.Y));
        }

        // More than a bomb's one-second fuse
        private const int MostFramesToExplode = 90;
    }
}
