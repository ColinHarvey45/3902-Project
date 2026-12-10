using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // As the spin starts, Link's sword sends a wave flying the way he faces, from the tile in front of him, at
    // 300 pixels a second, until it hits an enemy, a wall or a block
    public sealed class SwordWaveSpecs
    {
        private const int HeldToCharge = 53; // frames (see SwordChargeSpecs)

        // A tile square, its middle starting a tile in front of his middle
        private const int WaveSize = 64; // pixels

        private const int FlightFrames = 10;

        private const float LinkColumn = 5;
        private const float LinkRow = 3;
        private const float TopRow = 0;

        // Where the wave's hitbox is from Link's top-left corner, 10 frames after the one it set off in: a tile, and 11
        // frames of flight (55 pixels)
        public static TheoryData<string, int, int> WaveAfterTenFrames { get; } = new()
        {
            { "Up", 0, -119 }, { "Down", 0, 119 }, { "Left", -119, 0 }, { "Right", 119, 0 }
        };

        [Theory]
        [MemberData(nameof(WaveAfterTenFrames))]
        public void TheWaveFliesStraightTheWayLinkFaced(string facing, int fromLinkX, int fromLinkY)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Way(facing));

            Spin(game).Step(FlightFrames);

            Point corner = game.Link.Position.ToPoint() + new Point(fromLinkX, fromLinkY);
            Assert.Equal(new Rectangle(corner, new Point(WaveSize)), game.BoxOf("SwordWave"));
        }

        // From the middle of the floor it flies right up to the right wall, then is gone the frame it would go in
        [Fact]
        public void TheWaveIsUsedUpWhenItHitsTheWall()
        {
            const int FramesToTheWall = 63;
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Right);

            Spin(game).Step(FramesToTheWall);
            Assert.Equal(RoomLayout.FloorBounds.Right, game.BoxOf("SwordWave").Right);

            game.Step();
            Assert.Equal(0, game.CountFlying("SwordWave"));
        }

        [Fact]
        public void TheWaveIsStoppedByABlock()
        {
            const string BlockTwoTilesAway = "Block,SquareBlock,8,3";
            const int FramesPastTheBlock = 60;
            using TestGame game = PlayerKit.InClosedRoom(BlockTwoTilesAway);
            game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Right);

            Spin(game).Step(FramesPastTheBlock);

            Assert.Equal(0, game.CountFlying("SwordWave"));
        }

        // Far beyond the sword's reach; the Stalfos is shut in a corridor of blocks, so it can't wander out of the way
        [Fact]
        public void TheWaveKillsAStalfosAcrossTheRoomAndIsUsedUp()
        {
            const int FramesToReachIt = 80;
            using TestGame game = PlayerKit.InClosedRoom(
                "Floor,............", "Floor,............", "Floor,QQQQQQQQQQQQ", "Floor,............",
                "Floor,QQQQQQQQQQQQ", "Floor,............", "Floor,............", "Enemy,Stalfos,9,3");
            game.PutLinkAt(LinkColumn - 1, LinkRow).Face(Direction.Right);

            Spin(game).Step(FramesToReachIt);

            Assert.Empty(game.EnemiesLeft());
            Assert.True(game.Sounds.Played(Sound.EnemyDie));
            Assert.Equal(0, game.CountFlying("SwordWave"));
        }

        // Facing a wall, the wave starts inside it
        [Fact]
        public void AWaveStartedInsideAWallIsGoneAtOnce()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(LinkColumn, TopRow).Face(Direction.Up);

            Spin(game);

            Assert.Equal(["SpinSwing"], game.Flying());
        }

        // Charges the sword and lets go: the frame he starts to spin, and the wave sets off
        private static TestGame Spin(TestGame game)
        {
            return game.Hold(Keys.Z).Step(HeldToCharge).Release(Keys.Z).Step();
        }
    }
}
