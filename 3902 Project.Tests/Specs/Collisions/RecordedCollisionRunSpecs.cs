using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.Collisions
{
    // Whole runs full of collisions, recorded frame by frame (see Probe/RunLog) from the game as it was before the
    // refactor: any change at all to what happens in them, however small, changes their digests
    public sealed class RecordedCollisionRunSpecs
    {
        private const int FourSeconds = 240; // frames
        private const int TwoSeconds = 120; // frames

        // Link fires an arrow, throws the boomerang and drops a bomb among two Goriyas and a Stalfos, walks off, swings
        // and spins his sword, then walks about among them. Re-recorded once he had to find the bow and the boomerang
        private const string FightDigest = "4691FDBF213A53995679C72C886D80B40C2231375B64248A1589A7B98C9D02AD";

        // Link bombs a cracked wall, walks off into a block and pushes it along, pushes it again (it stays), and walks
        // out through the shutter it opened
        private const string PushDigest = "A3C289E7369623465D460C20E1F9017D3B60ACC4018F98E529C87BC61A89293E";

        private static readonly string[] Fight =
        [
            .. CollisionsRooms.WalledIn, "Floor,............", "Floor,...Q....Q...", "Floor,............",
            "Floor,............", "Floor,............", "Floor,...Q....Q...", "Floor,............",
            "Enemy,Goriya,2,1", "Enemy,Goriya,9,5", "Enemy,Stalfos,6,2"
        ];

        private static readonly string[] Push =
        [
            "Door,Up,DiamondLockedDoor", "Door,Left,BombableWall", "Door,Right,Wall", "Door,Down,Wall",
            .. RoomBuilder.FloorWith('P', 5, 3)
        ];

        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void AFightIsExactlyAsRecorded()
        {
            using TestGame game = TestGame.InRoom(Fight);
            RunLog log = new(game);
            game.GiveBombs(2).GiveBow().GiveBoomerang().PutLinkAt(5.5f, 3).Face(Direction.Up);

            game.Press(Keys.D1).Face(Direction.Left).Press(Keys.D2).Face(Direction.Down).Press(Keys.D3);
            game.Hold(Keys.Right).Step(TwoSeconds).Release(Keys.Right).Press(Keys.Z).SpinAttack();
            game.Hold(Keys.Up, Keys.Left).Step(FourSeconds);

            Assert.Equal(FightDigest, log.Digest());
        }

        // Each snapshot shows Link's B slot, which the NES item rules start empty, so this was re-recorded with them
        [Trait("WillChange", "NesItemRules")]
        [Fact]
        public void APushAndABombAreExactlyAsRecorded()
        {
            using TestGame game = TestGame.InRoom(Push);
            RunLog log = new(game);
            game.GiveBombs(1).PutLinkAt(0, 3).Face(Direction.Left).Press(Keys.D3).Hold(Keys.Right).Step(TwoSeconds);

            game.ReleaseAll().ReadyToPush(Direction.Up).Hold(Keys.Up).Step(TwoSeconds);
            game.ReleaseAll().PutLinkAt(5.5f, 1).Hold(Keys.Up).Step(TwoSeconds);

            Assert.Equal(PushDigest, log.Digest());
        }
    }
}
