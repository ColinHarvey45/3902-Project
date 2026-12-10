using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Player
{
    // As in the NES, the low-hearts alarm is on while Link is down to his last heart, and only then
    public sealed class LowHeartsSpecs
    {
        private const int LastHeart = 1;

        // His start tile in a spec room, and the tile above it
        private const float StartColumn = 5.5f;
        private const float TileAboveStart = 5;

        // Long enough to walk up onto the heart above him
        private const int WalkFrames = 10;

        public static TheoryData<int, bool> AlarmForHearts { get; } = new()
        {
            { 1, true }, { 2, false }, { 3, false }, { 4, false }, { 5, false }, { 6, false }
        };

        [Theory]
        [MemberData(nameof(AlarmForHearts))]
        public void TheAlarmIsOnlyOnAtOneHeart(int hearts, bool alarm)
        {
            using TestGame game = PlayerKit.InClosedRoom();

            game.SetHearts(hearts).Step();

            Assert.Equal(alarm, game.Sounds.AlarmOn);
        }

        [Fact]
        public void TheAlarmComesOnWhenAHitLeavesLinkOneHeart()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.SetHearts(LastHeart + 1).Step();
            Assert.False(game.Sounds.AlarmOn);

            game.Press(Keys.E);

            Assert.True(game.Sounds.AlarmOn);
        }

        [Fact]
        public void TheAlarmGoesOffWhenLinkPicksUpAHeart()
        {
            string heartAboveLink = RoomBuilder.Line("Item", "Heart", StartColumn, TileAboveStart);
            using TestGame game = PlayerKit.InClosedRoom(heartAboveLink);
            game.SetHearts(LastHeart).Step();
            Assert.True(game.Sounds.AlarmOn);

            game.Hold(Keys.W).Step(WalkFrames);

            Assert.Equal(LastHeart + 1, game.Link.Health);
            Assert.False(game.Sounds.AlarmOn);
        }

        // There is no alarm on the game over screen
        [Fact]
        public void TheAlarmGoesOffWhenLinkLosesHisLastHeart()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.SetHearts(LastHeart).Step();

            game.Press(Keys.E);

            Assert.Equal("GameOver", game.State);
            Assert.False(game.Sounds.AlarmOn);
        }
    }
}
