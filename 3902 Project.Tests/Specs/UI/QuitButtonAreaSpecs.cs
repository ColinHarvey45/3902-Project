using Microsoft.Xna.Framework;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.UI
{
    // Where the QUIT button can be clicked: the whole of its box, and not a pixel outside it
    public sealed class QuitButtonAreaSpecs
    {
        // In window pixels: 16 in from the right and 8 down, with room for four letters 32 pixels wide and 8 pixels
        // round them
        private const int ButtonLeft = 864;
        private const int ButtonTop = 8;
        private const int ButtonWidth = 144;
        private const int ButtonHeight = 48;
        private const int ButtonRight = ButtonLeft + ButtonWidth;
        private const int ButtonBottom = ButtonTop + ButtonHeight;

        // Where the mouse clicks, and whether that quits
        public static TheoryData<int, int, bool> Clicks { get; } = new()
        {
            { ButtonLeft, ButtonTop, true },
            { ButtonRight - 1, ButtonBottom - 1, true },
            { ButtonLeft - 1, ButtonTop, false },
            { ButtonLeft, ButtonTop - 1, false },
            { ButtonRight, ButtonBottom - 1, false },
            { ButtonRight - 1, ButtonBottom, false }
        };

        [Fact]
        public void TheButtonIsInTheTopRightCornerOfTheWindow()
        {
            Assert.Equal(new Rectangle(ButtonLeft, ButtonTop, ButtonWidth, ButtonHeight), PrivateReads.QuitButtonArea());
        }

        [Theory]
        [MemberData(nameof(Clicks))]
        public void OnlyAClickInsideTheButtonsBoxQuits(int x, int y, bool quits)
        {
            using TestGame game = TestGame.Start();

            game.IntoState(Paused).ClickLeftAt(new Point(x, y));

            Assert.Equal(quits ? 1 : 0, game.QuitRequests);
        }
    }
}
