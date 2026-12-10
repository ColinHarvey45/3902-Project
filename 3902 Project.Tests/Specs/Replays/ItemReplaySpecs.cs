using CSE_3902_Project;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Replays
{
    // Ten seconds in every room of Link using everything he has: arrows, the boomerang and bombs from their own keys
    // and from his B slot, the inventory screen to choose it, and a spin attack. Each digest was recorded from the
    // game before the refactor, then again once Link's items followed the NES's rules: he has found the bow (with
    // rupees for the arrows), the boomerang and bombs, and bombs, found first, are in his B slot
    public sealed class ItemReplaySpecs
    {
        // A different run of random choices from the walk-and-sword replays'
        private const int Seed = 3;

        // Bombs for the bomb key and the B slot, which they go into as the first item he finds
        private const int Bombs = 4;

        // Each move: the keys held down, and for how many frames; ten seconds in all. The sword is held long enough
        // to charge it, and let go for the spin
        private static readonly (Keys[] Keys, int Frames)[] Script =
        [
            ([], 10), ([Keys.D1], 1), ([], 40), ([Keys.W], 30), ([Keys.D1], 1), ([], 35), ([Keys.D2], 1), ([], 60),
            ([Keys.A], 30), ([Keys.D3], 1), ([], 80), ([Keys.D], 40), ([Keys.X], 1), ([], 80),
            ([Keys.F], 1), ([Keys.Right], 1), ([Keys.G], 1), ([Keys.F], 1), ([Keys.B], 1), ([], 30),
            ([Keys.Z], 70), ([], 50), ([Keys.NumPad2], 1), ([], 34)
        ];

        // The room and the digest of its replay
        public static TheoryData<string, string> Replays { get; } = new()
        {
            { "Room00_Test", "574919DE2B876578055AE8E4696FA306199770052F395E1342DF125D8FDD1041" },
            { "Room01_Entrance", "33EF9C578433394E84A5C35CFA314883757B94F033F739B2608187839DBD62B3" },
            { "Room02_KeeseWest", "6C52D8DF792B278D961339A7B0B432593BD1C205456D854D44E344B5A6D01552" },
            { "Room03_StalfosEast", "53F675041CF262ADAA8F4DDA4A3EC406F785A4E5B4A9AAAEEDE0E0E3EE17C865" },
            { "Room04_StalfosNorth", "F516D18A75B79A3DA0FD5A065DE6DFCD2F4AF3B93169DB8CF993CF9FEDA8CCBB" },
            { "Room05_StalfosKey", "8903832E72B7FEBBB08C8EC661791653D041A9F77418F9FA0AC03EA281127014" },
            { "Room06_KeeseNorthWest", "4D3C65D83120178FF07B305A5847A68F0249473206F592CF96771F5B37C59C68" },
            { "Room07_Compass", "610AE4E356CB923C9C72A50E308B22ED65105FE3C9A91723ADDE51ED506B7E21" },
            { "Room08_MovableBlock", "13109A9C9597D3F1F1C24869A52CCF7C9F09BB7F875749A2DB3E469CDAE6EE32" },
            { "Room09_OldMan", "22948CF98842B2939ABE75A9F252FCC0CF7914A1C26CE92CBA69129C1B8B83C0" },
            { "Room10_Map", "3C653DD82879119B93F0CC0CB4755D22EE979E48633356288EF2B0CFA4097924" },
            { "Room11_Boomerang", "8A1B6FEEB2934781090BA0655467B235876DC246AA16599619BC1F3CCDF6CFAC" },
            { "Room12_Wallmasters", "ACECECB7349A71D64622DF6D1F7EB1DC30F8C413D4E38D077580B8510E077188" },
            { "Room13_WaterMaze", "35AC192BF876F0FC7AC1004F9E05308992B781703E2C9F91EE6DCD7D7B58A499" },
            { "Room14_GoriyaKey", "1371D35680DD7BAA90AAFDE28B328F9767A75CC41FCBFF7AA06EBF4799A8FF7D" },
            { "Room15_BladeTraps", "074C460E12C694568460BCF7F0FF984A0CA34B9FAE0DD0AB4BEC1C7491F920FD" },
            { "Room16_BowPassage", "878A41C8B145FC8D6D84ACF2A23DF85869175E3DA7146189FFA5F48AA2012F3A" },
            { "Room17_Aquamentus", "5158BB24299C0589F9AAC899B151035B2AB7ADA0E75E8AF9519E57E92740282B" },
            { "Room18_Triforce", "2B7175483C4A65A576A94F9636136AA92E56198545D0DBB22CCDF2EC209231B1" },
            { "Room19_BlueGoriyas", "E46363B16B1BF009D13E1BDE9F944B1BACA178AEDFE7066248AA19B567A7BFD5" }
        };

        [Theory]
        [MemberData(nameof(Replays))]
        [Trait("WillChange", "NesItemRules")]
        [Trait("WillChange", "SpinFollowsLink")]
        public void EveryRoomPlaysExactlyAsRecorded(string room, string digest)
        {
            Assert.Equal(digest, DigestOf(room));
        }

        // Link starts with every heart, as in the walk-and-sword replays
        private static string DigestOf(string room)
        {
            return StatesReplay.DigestOf(Seed, room, Script,
                game => game.SetHearts(GameSettings.MostHearts).GiveBombs(Bombs).GiveBow().GiveBoomerang());
        }
    }
}
