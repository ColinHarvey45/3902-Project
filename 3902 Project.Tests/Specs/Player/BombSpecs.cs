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
    // 3 drops a bomb on the tile in front of Link, using one up. It does nothing for a second, then explodes: a blast
    // two tiles square that hurts everything in it, Link too, for as long as the smoke lasts. Link has picked up a
    // pack of four bombs (see PlayerKit)
    public sealed class BombSpecs
    {
        private const float LinkColumn = 5;
        private const float LinkRow = 3;

        private const int BombsInTheKit = 4;

        // It explodes in its 60th frame, counting the one it was dropped in, and the smoke clears 18 frames later
        private const int FuseFrames = 60;
        private const int SmokeFrames = 18;

        private const int BlastSize = 2 * RoomLayout.TileSize;

        // The blast's corner from the corner of the tile in front of Link: the bomb sits 16 pixels in from the tile's
        // left and 4 down, and the blast is centred on its smoke, which is drawn 16 pixels left of it
        private static readonly Point BlastFromTile = new(-32, -28);

        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };

        [Fact]
        public void DroppingABombUsesOneUpWithTheDropSound()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            int mark = game.Sounds.Mark();

            game.Press(Keys.D3);

            Assert.Equal(["Bomb"], game.Flying());
            Assert.Equal(BombsInTheKit - 1, game.Bombs());
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.BombDrop));
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void TheBlastIsCentredJustInFrontOfLink(string facing)
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow).Face(Way(facing));
            Vector2 tileInFront = game.Link.Position + Unit(Way(facing)) * RoomLayout.TileSize;

            game.Press(Keys.D3).Step(FuseFrames - 2);

            Rectangle expected = new(tileInFront.ToPoint() + BlastFromTile, new Point(BlastSize));
            Assert.Equal([expected], game.BoxesOf("Bomb"));
        }

        [Fact]
        public void TheBombDoesNothingForASecondThenExplodes()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);
            int mark = game.Sounds.Mark();

            game.Press(Keys.D3).Step(FuseFrames - 3);
            Assert.Empty(game.BoxesOf("Bomb"));
            Assert.False(game.Sounds.PlayedSince(mark, Sound.BombBlow));

            game.Step();
            Assert.Single(game.BoxesOf("Bomb"));
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.BombBlow));
        }

        [Fact]
        public void TheBlastLastsUntilTheSmokeClears()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);

            game.Press(Keys.D3).Step(FuseFrames + SmokeFrames - 3);
            Assert.Single(game.BoxesOf("Bomb"));

            game.Step();
            Assert.Empty(game.Flying());
        }

        [Fact]
        public void WithNoBombsNothingIsDropped()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            int mark = game.Sounds.Mark();

            game.Press(Keys.D3);

            Assert.Empty(game.Flying());
            Assert.Equal(0, game.Bombs());
            Assert.False(game.Sounds.PlayedSince(mark, Sound.BombDrop));
        }

        // As many as he has, one after another; there is no wait between bombs
        [Fact]
        public void LinkCanDropEveryBombHeHasThenNoMore()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(LinkColumn, LinkRow);
            int mark = game.Sounds.Mark();

            game.Type(Keys.D3, Keys.D3, Keys.D3, Keys.D3, Keys.D3);

            Assert.Equal(BombsInTheKit, game.CountFlying("Bomb"));
            Assert.Equal(0, game.Bombs());
            Assert.Equal(BombsInTheKit, game.Sounds.CountPlayedSince(mark, Sound.BombDrop));
        }
    }
}
