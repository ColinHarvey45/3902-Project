using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Player
{
    // Holding the sword key after the swing charges the sword: Link stands with it held out, deaf to the move and item
    // keys, for as long as the key is down. Letting go 0.7 seconds after the swing ended is a spin attack; letting go
    // sooner just puts the sword away
    public sealed class SwordChargeSpecs
    {
        // The swing is over (and the charge begins) in the twelfth frame the key is down
        private const int SwingFrames = 12;

        // Down for 53 frames, then up in the next, 42 frames (0.7 seconds) after the swing ended, spins
        private const int HeldToCharge = 53;

        // Longer than any charge
        private const int TenSeconds = 600; // frames

        private const float MiddleColumn = 5;
        private const float MiddleRow = 3;

        public static TheoryData<Keys> SwordKeys { get; } = new() { Keys.Z, Keys.N };

        private static readonly Keys[] ItemKeys = [Keys.D1, Keys.D2, Keys.D3, Keys.X];

        [Theory]
        [MemberData(nameof(SwordKeys))]
        public void HoldingTheSwordKeyPastTheSwingChargesTheSword(Keys key)
        {
            using TestGame game = PlayerKit.InClosedRoom();

            game.Hold(key).Step(SwingFrames);

            Assert.Equal("Charging", game.LinkState);
            Assert.Empty(game.Flying());
        }

        [Fact]
        public void LinkKeepsChargingForAsLongAsTheKeyIsDown()
        {
            using TestGame game = PlayerKit.InClosedRoom();

            game.Hold(Keys.Z).Step(TenSeconds);

            Assert.Equal("Charging", game.LinkState);
        }

        [Theory]
        [MemberData(nameof(SwordKeys))]
        public void LettingGoOnceChargedIsASpinAttackWithASecondSlash(Keys key)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(MiddleColumn, MiddleRow);
            int mark = game.Sounds.Mark();

            game.Hold(key).Step(HeldToCharge).Release(key).Step();

            Assert.Equal("Spinning", game.LinkState);
            Assert.Equal(["SpinSwing", "SwordWave"], game.Flying());
            Assert.Equal(2, game.Sounds.CountPlayedSince(mark, Sound.SwordSlash));
        }

        [Theory]
        [MemberData(nameof(SwordKeys))]
        public void LettingGoAFrameTooSoonJustPutsTheSwordAway(Keys key)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            int mark = game.Sounds.Mark();

            game.Hold(key).Step(HeldToCharge - 1).Release(key).Step();

            Assert.Equal("Standing", game.LinkState);
            Assert.Empty(game.Flying());
            Assert.Equal(1, game.Sounds.CountPlayedSince(mark, Sound.SwordSlash));
        }

        [Fact]
        public void TheMoveKeysNeitherMoveNorTurnLinkWhileHeCharges()
        {
            const int Frames = 30;
            using TestGame game = PlayerKit.InClosedRoom();
            Vector2 start = game.PutLinkAt(MiddleColumn, MiddleRow).Link.Position;

            game.Hold(Keys.Z).Step(SwingFrames).Hold(Keys.D).Step(Frames);

            Assert.Equal(start, game.Link.Position);
            Assert.Equal(Direction.Down, game.Facing);
            Assert.Equal("Charging", game.LinkState);
        }

        [Fact]
        public void TheItemKeysDoNothingWhileLinkCharges()
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            int mark = game.Sounds.Mark();

            game.Hold(Keys.Z).Step(SwingFrames).Type(ItemKeys);

            Assert.Empty(game.Flying());
            Assert.False(game.Sounds.PlayedSince(mark, Sound.ArrowBoomerang));
            Assert.False(game.Sounds.PlayedSince(mark, Sound.BombDrop));
        }
    }
}
