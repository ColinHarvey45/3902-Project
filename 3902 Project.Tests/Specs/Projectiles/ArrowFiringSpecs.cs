using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // Firing arrows: the keys that do it, the sound, and only one every half second. Link has found the bow in each,
    // with rupees to pay for the arrows (see ItemRulesSpecs for what happens without them)
    [Trait("WillChange", "NesItemRules")]
    public sealed class ArrowFiringSpecs
    {
        private const float Column = 5.5f;
        private const float Row = 3;

        // Half a second, counted down from the frame the last arrow was fired: on the 30th frame after it, Link can
        // fire again
        private const int FramesBetweenArrows = 30;

        // A sword swing lasts a fifth of a second, and Link can't use an item until it is over
        private const int SwingFrames = 12;

        // Each key that fires an arrow, and whether it needs the arrow in Link's B slot
        public static TheoryData<Keys, bool> FiringKeys { get; } = new()
        {
            { Keys.D1, false }, { Keys.NumPad1, false }, { Keys.X, true }, { Keys.B, true }
        };

        // How many frames after the first arrow the key is pressed again, and how many arrows have been fired then
        public static TheoryData<int, int> SecondPress { get; } = new()
        {
            { FramesBetweenArrows - 1, 1 }, { FramesBetweenArrows, 2 }
        };

        [Theory]
        [MemberData(nameof(FiringKeys))]
        public void EachArrowKeyFiresOneArrowWithTheArrowSound(Keys key, bool fromTheBSlot)
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBow();
            game.PutLinkAt(Column, Row).Face(Direction.Up);
            if (fromTheBSlot)
                game.Equip(SecondaryItem.Arrow);

            game.Press(key);

            Assert.Equal(1, game.CountFlying("Arrow"));
            Assert.Equal(1, game.Sounds.CountPlayed(Sound.ArrowBoomerang));
        }

        [Theory]
        [MemberData(nameof(SecondPress))]
        public void AnotherArrowCanOnlyBeFiredHalfASecondAfterTheLast(int framesLater, int arrowsFired)
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBow();
            game.PutLinkAt(Column, Row).Face(Direction.Left);

            // Pressed on the first frame, then again framesLater frames on (a press takes two frames)
            game.Press(Keys.D1).Step(framesLater - 2).Press(Keys.D1);

            Assert.Equal(arrowsFired, game.Sounds.CountPlayed(Sound.ArrowBoomerang));
        }

        [Fact]
        public void LinkCantFireAnArrowWhileHeSwingsHisSword()
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn).GiveBow();
            game.PutLinkAt(Column, Row).Face(Direction.Right);

            game.Press(Keys.Z).Press(Keys.D1);
            Assert.Equal(0, game.CountFlying("Arrow"));

            game.Step(SwingFrames).Press(Keys.D1);
            Assert.Equal(1, game.CountFlying("Arrow"));
        }
    }
}
