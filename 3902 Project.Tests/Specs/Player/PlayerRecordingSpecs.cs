using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // Everything Link can do, one after another, recorded frame by frame (see Probe/RunLog): walking, a sword swing,
    // a spin attack and its wave, an arrow, the boomerang there and back, and a bomb he walks away from. Any change at
    // all to what happens, however small, changes the digest. He has picked up the kit (see PlayerKit), so the digests
    // will change once picking up the bow and the boomerang does something, and arrows cost a rupee
    public sealed class PlayerRecordingSpecs
    {
        private const float MiddleColumn = 5;
        private const float MiddleRow = 3;

        private const int WalkFrames = 10;
        private const int SwingFrames = 12;
        private const int HeldToCharge = 53;

        // The spin's 24 frames, and the one he stands up in, which ignores the keys
        private const int SpinAndStandFrames = 25;
        private const int FourSeconds = 240; // frames, enough for the boomerang to come back and the bomb to go off

        // Recorded from the game as it was before the refactor, for each way Link starts facing, and again once arrows
        // cost a rupee and the B slot took the first item he found
        public static TheoryData<string, string> Recorded { get; } = new()
        {
            { "Up", "D5EFC7917BB9843C7AE0A8B5FB2EE1B495CC337E4D9D64B923D678056BDEF749" },
            { "Down", "A32E126A3262535BE6A8C0818F908CDE91DE2F81B5FE484BE7C56B2B9456A576" },
            { "Left", "6E2AB53DBBACC4A50FB249368A1A1D246E1D26E83AD34C8B2C922AA31550069A" },
            { "Right", "3E6D4C83F098FC0824D4AE94C919602F3AEE0C427580674DB0C74DA6FA1E3F4C" }
        };

        [Theory]
        [MemberData(nameof(Recorded))]
        [Trait("WillChange", "NesItemRules")]
        public void EverythingLinkDoesPlaysExactlyAsRecorded(string facing, string digest)
        {
            using TestGame game = PlayerKit.InClosedRoomWithKit();
            game.PutLinkAt(MiddleColumn, MiddleRow).Face(Way(facing));
            RunLog log = new(game);

            WalkSwingAndSpin(game, MoveKey(Way(facing)));
            UseEveryItemAndWalkAway(game, MoveKey(Back(Way(facing))));

            Assert.Equal(digest, log.Digest());
        }

        private static void WalkSwingAndSpin(TestGame game, Keys forward)
        {
            game.Hold(forward).Step(WalkFrames).Release(forward);
            game.Press(Keys.Z).Step(SwingFrames);
            game.Hold(Keys.N).Step(HeldToCharge).Release(Keys.N).Step(SpinAndStandFrames);
        }

        private static void UseEveryItemAndWalkAway(TestGame game, Keys back)
        {
            game.Press(Keys.D1).Press(Keys.D2).Press(Keys.D3);
            game.Hold(back).Step(WalkFrames).Release(back).Step(FourSeconds);
        }
    }
}
