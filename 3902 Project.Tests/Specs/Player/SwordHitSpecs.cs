using Audio;
using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // What Link's sword reaches: the tile in front of him, whichever way he faces, and not the one behind. A Stalfos
    // dies to one hit, so it shows where the swing landed
    public sealed class SwordHitSpecs
    {
        private const float LinkColumn = 5;
        private const float LinkRow = 3;
        private const int SwingFrames = 11;

        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };

        private static readonly Keys[] RightAndSword = [Keys.D, Keys.Z];

        [Theory]
        [MemberData(nameof(Ways))]
        public void TheSwordKillsAStalfosOnTheTileInFrontOfLink(string facing)
        {
            using TestGame game = PlayerKit.InClosedRoom(StalfosNextToLink(Way(facing)));
            game.PutLinkAt(LinkColumn, LinkRow).Face(Way(facing));

            game.Press(Keys.Z);

            Assert.Empty(game.EnemiesLeft());
            Assert.True(game.Sounds.Played(Sound.EnemyDie));
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void TheSwordMissesAStalfosOnTheTileBehindLink(string facing)
        {
            using TestGame game = PlayerKit.InClosedRoom(StalfosNextToLink(Back(Way(facing))));
            game.PutLinkAt(LinkColumn, LinkRow).Face(Way(facing));

            game.Press(Keys.Z).Step(SwingFrames);

            Assert.Equal(["Stalfos"], game.EnemiesLeft());
        }

        // The sword key's command runs before the move key's, so he swings the way he was facing and doesn't turn
        [Fact]
        public void TheSwordAndAMoveKeyInTheSameFrameSwingTheWayLinkFacedWithoutMovingHim()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Vector2 start = game.PutLinkAt(LinkColumn, LinkRow).Face(Direction.Down).Link.Position;

            game.Hold(RightAndSword).Step();

            Vector2 below = start + Unit(Direction.Down) * RoomLayout.TileSize;
            Assert.Equal(below.ToPoint(), game.BoxOf("SwordSwing").Location);
            Assert.Equal(start, game.Link.Position);
            Assert.Equal(Direction.Down, game.Facing);
        }

        [Fact]
        public void SwingingTheSwordStopsAWalkingLink()
        {
            const int WalkFrames = 5;
            using TestGame game = PlayerKit.InClosedRoom();
            Vector2 start = game.PutLinkAt(LinkColumn, LinkRow).Link.Position;

            game.Hold(Keys.D).Step(WalkFrames).Hold(Keys.Z).Step(SwingFrames);

            Vector2 walked = Unit(Direction.Right) * GameSettings.LinkWalkSpeed * WalkFrames;
            Assert.Equal(start + walked, game.Link.Position);
            Assert.Equal("Attacking", game.LinkState);
        }

        private static string StalfosNextToLink(Direction side)
        {
            Vector2 tile = new Vector2(LinkColumn, LinkRow) + Unit(side);
            return RoomBuilder.Line("Enemy", "Stalfos", tile.X, tile.Y);
        }
    }
}
