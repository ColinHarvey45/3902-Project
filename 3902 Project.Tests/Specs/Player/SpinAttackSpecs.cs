using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // The spin attack, from letting go of a charged sword: Link turns round once with his sword out for 0.4 seconds,
    // deaf to every key, and the spin (an invisible projectile) hits everything in a square a little more than a tile
    // out all round him
    public sealed class SpinAttackSpecs
    {
        private const int HeldToCharge = 53; // frames (see SwordChargeSpecs)

        // He spins in the frame the key comes up and the 23 after; the spin's hitbox is gone a frame before he stops
        private const int SpinFrames = 24;

        // 40 x 40 sheet pixels, centred on his middle
        private const int SpinSize = 160; // pixels

        private const int StartingHearts = 3;

        private const float LinkColumn = 5;
        private const float LinkRow = 3;

        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };

        private static readonly Keys[] EveryKey = [Keys.W, Keys.D, Keys.Z, Keys.N, Keys.D1, Keys.D2, Keys.D3, Keys.X];

        [Fact]
        public void LinkSpinsForTwentyFourFramesThenStands()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Spin(game.PutLinkAt(LinkColumn, LinkRow));

            game.Step(SpinFrames - 2);
            Assert.Equal("Spinning", game.LinkState);
            Assert.Equal(["SpinSwing", "SwordWave"], game.Flying());

            game.Step();
            Assert.Equal("Spinning", game.LinkState);
            Assert.Equal(0, game.CountFlying("SpinSwing"));

            game.Step();
            Assert.Equal("Standing", game.LinkState);
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void TheSpinsHitboxIsASquareCentredOnLinkWhicheverWayHeFaces(string facing)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Way(facing));

            Spin(game);

            Point middle = (game.Link.Position + new Vector2(RoomLayout.TileSize / 2)).ToPoint();
            Rectangle expected = new(middle - new Point(SpinSize / 2), new Point(SpinSize));
            Assert.Equal(expected, game.BoxOf("SpinSwing"));
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void LinkEndsTheSpinFacingTheWayHeStarted(string facing)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Way(facing));

            Spin(game).Step(SpinFrames);

            Assert.Equal(Way(facing), game.Facing);
        }

        [Fact]
        public void NoKeyMovesTurnsOrArmsLinkWhileHeSpins()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            Vector2 start = Spin(game.PutLinkAt(LinkColumn, LinkRow)).Link.Position;
            int soundsBefore = game.Sounds.SoundsPlayed.Count();

            game.Type(EveryKey);

            Assert.Equal(start, game.Link.Position);
            Assert.Equal(Direction.Down, game.Facing);
            Assert.Equal(soundsBefore, game.Sounds.SoundsPlayed.Count());
            Assert.Equal(["SpinSwing", "SwordWave"], game.Flying());
        }

        // He stops spinning during the frame's update, after the keys have been read
        [Fact]
        public void AnItemKeyPressedInTheFrameTheSpinEndsIsIgnored()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            Spin(game.PutLinkAt(LinkColumn, LinkRow)).Step(SpinFrames - 1);

            game.Press(Keys.D1);
            Assert.Equal(0, game.CountFlying("Arrow"));

            game.Press(Keys.D1);
            Assert.Equal(1, game.CountFlying("Arrow"));
        }

        // Where the swing can't reach. The Stalfos is boxed in by blocks on its tile, so it can't wander into Link
        [Fact]
        public void TheSpinKillsAStalfosDiagonallyBesideLink()
        {
            using TestGame game = PlayerKit.InClosedRoom(
                "Enemy,Stalfos,6,4", "Block,SquareBlock,5,4", "Block,SquareBlock,6,3",
                "Block,SquareBlock,7,4", "Block,SquareBlock,6,5");
            game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Down);

            Spin(game);

            Assert.Empty(game.EnemiesLeft());
            Assert.Equal(StartingHearts, game.Link.Health);
        }

        // The spin moves with him: knocked back mid-spin, he is still in the middle of it
        [Fact]
        [Trait("WillChange", "SpinFollowsLink")]
        public void TheSpinsHitboxFollowsLinkWhenHeIsKnockedBack()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Right);
            Rectangle spinStarted = Spin(game).BoxOf("SpinSwing");
            Vector2 before = game.Link.Position;

            game.Press(Keys.E);

            Assert.NotEqual(before, game.Link.Position);
            Assert.NotEqual(spinStarted, game.BoxOf("SpinSwing"));
            Assert.Equal(SpinBoxRound(game.Link.Position), game.BoxOf("SpinSwing"));
        }

        // Knocked back mid-spin, the spin stays centred on him every frame until it ends
        [Fact]
        public void TheSpinsHitboxStaysCentredOnLinkForTheRestOfTheSpin()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Spin(game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Left)).Press(Keys.E);

            while (game.CountFlying("SpinSwing") > 0)
            {
                Assert.Equal(SpinBoxRound(game.Link.Position), game.BoxOf("SpinSwing"));
                game.Step();
            }
        }

        // 40 x 40 sheet pixels centred on Link's middle, where his top-left corner is linkPosition
        private static Rectangle SpinBoxRound(Vector2 linkPosition)
        {
            Point middle = (linkPosition + new Vector2(RoomLayout.TileSize / 2)).ToPoint();
            return new Rectangle(middle - new Point(SpinSize / 2), new Point(SpinSize));
        }

        // Charges the sword and lets go: the frame he starts to spin
        private static TestGame Spin(TestGame game)
        {
            return game.Hold(Keys.Z).Step(HeldToCharge).Release(Keys.Z).Step();
        }
    }
}
