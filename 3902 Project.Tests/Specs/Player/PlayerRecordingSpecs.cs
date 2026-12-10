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

        // Recorded from the game as it was before the refactor, for each way Link starts facing
        public static TheoryData<string, string> Recorded { get; } = new()
        {
            { "Up", "87A101497F01D204D7E074F50A5DEDEE4D7C8DF5323ABA8C771CACB13CA91CB4" },
            { "Down", "55A41C29B8B0662FCF09FDDE9198617E0F2B3E50F0C7BDF37724A2FF0A9A3025" },
            { "Left", "39ABF6B8B5D77D6A5EB6DC886B9D65E57B51F1743EA402B486B68FA6428BB62C" },
            { "Right", "21A9925ACF9BBA49D9B00C11436EF93EB8DB40C3979A399367D0255F0DA9D665" }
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
