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
    // Z or N swings the sword: Link stands still for a fifth of a second, deaf to the move and item keys, while his
    // swing (an invisible projectile, a tile in front of him) hits whatever is there
    public sealed class SwordSwingSpecs
    {
        // He is attacking in the frame the key goes down and the 10 after; in the next he stands (or charges) again
        private const int SwingFrames = 11;

        // The swing's hitbox: 12 x 12 sheet pixels, a whole tile in front of his top-left corner (not centred on him)
        private const int SwingSize = 48; // pixels

        private const float MiddleColumn = 5;
        private const float MiddleRow = 3;

        public static TheoryData<Keys> SwordKeys { get; } = new() { Keys.Z, Keys.N };
        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };
        public static TheoryData<Keys> ItemKeys { get; } = new() { Keys.D1, Keys.D2, Keys.D3, Keys.X };

        [Theory]
        [MemberData(nameof(SwordKeys))]
        public void TheSwordKeySwingsTheSwordWithASlash(Keys key)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            int mark = game.Sounds.Mark();

            game.Hold(key).Step();

            Assert.Equal("Attacking", game.LinkState);
            Assert.Equal(["SwordSwing"], game.Flying());
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.SwordSlash));
        }

        [Theory]
        [MemberData(nameof(SwordKeys))]
        public void TheSwingLastsElevenFrames(Keys key)
        {
            using TestGame game = PlayerKit.InClosedRoom();

            game.Press(key).Step(SwingFrames - 2);
            Assert.Equal("Attacking", game.LinkState);
            Assert.Equal(["SwordSwing"], game.Flying());

            game.Step();
            Assert.Equal("Standing", game.LinkState);
            Assert.Empty(game.Flying());
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void TheSwingsHitboxIsATileInFrontOfLinksTopLeftCorner(string facing)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(MiddleColumn, MiddleRow).Face(Way(facing));

            game.Press(Keys.Z);

            Vector2 corner = game.Link.Position + Unit(Way(facing)) * RoomLayout.TileSize;
            Assert.Equal(new Rectangle(corner.ToPoint(), new Point(SwingSize)), game.BoxOf("SwordSwing"));
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void TheMoveKeysNeitherMoveNorTurnLinkDuringTheSwing(string way)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Direction facing = Back(Way(way));
            Vector2 start = game.PutLinkAt(MiddleColumn, MiddleRow).Face(facing).Link.Position;

            game.Hold(Keys.Z).Step().Release(Keys.Z).Hold(MoveKey(Way(way))).Step(SwingFrames - 1);

            Assert.Equal(start, game.Link.Position);
            Assert.Equal(facing, game.Facing);
            Assert.Equal("Attacking", game.LinkState);
        }

        // The frame after the swing stands him still; the move key walks him from the one after that
        [Fact]
        public void AMoveKeyHeldThroughTheSwingOnlyWalksLinkTheFrameAfterHeStandsAgain()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Vector2 start = game.PutLinkAt(MiddleColumn, MiddleRow).Link.Position;

            game.Hold(Keys.Z).Step().Release(Keys.Z).Hold(Keys.D).Step(SwingFrames);
            Assert.Equal(start, game.Link.Position);
            Assert.Equal("Standing", game.LinkState);

            game.Step();
            Assert.Equal("Walking", game.LinkState);
            Assert.NotEqual(start, game.Link.Position);
        }

        [Theory]
        [MemberData(nameof(ItemKeys))]
        public void TheItemKeysDoNothingDuringTheSwing(Keys key)
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(MiddleColumn, MiddleRow).Equip(SecondaryItem.Bomb);
            int mark = game.Sounds.Mark();

            game.Hold(Keys.Z).Step().Release(Keys.Z).Press(key);

            Assert.Equal(["SwordSwing"], game.Flying());
            Assert.False(game.Sounds.PlayedSince(mark, Sound.ArrowBoomerang));
            Assert.False(game.Sounds.PlayedSince(mark, Sound.BombDrop));
        }

        [Fact]
        public void PressingTheSwordKeyAgainDuringTheSwingDoesNotSwingAgain()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            int mark = game.Sounds.Mark();

            game.Press(Keys.Z).Press(Keys.Z).Press(Keys.N);

            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.SwordSlash));
            Assert.Equal(1, game.CountFlying("SwordSwing"));
        }

        [Fact]
        public void LinkCanSwingAgainAsSoonAsTheSwingIsOver()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            int mark = game.Sounds.Mark();

            game.Press(Keys.Z).Step(SwingFrames - 1).Press(Keys.Z);

            Assert.Equal(2, game.Sounds.CountPlayedSince(mark, Sound.SwordSlash));
            Assert.Equal("Attacking", game.LinkState);
        }
    }
}
