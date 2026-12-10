using CSE_3902_Project;
using Microsoft.Xna.Framework.Input;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Replays
{
    // Ten seconds in every room of Link using everything he has: arrows, the boomerang and bombs from their own keys
    // and from his B slot, the inventory screen to choose it, and a spin attack. Each digest was recorded from the
    // game before the refactor. The item rules (see the WillChange trait) and the spin are both to change, and either
    // change will change these
    public sealed class ItemReplaySpecs
    {
        // A different run of random choices from the walk-and-sword replays'
        private const int Seed = 3;

        // Bombs for the bomb key and the B slot, which starts with bombs in it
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
            { "Room00_Test", "886868B8408016516F3EE55322E856E96AC5A409116565FE0C2FB613B9FFB656" },
            { "Room01_Entrance", "1C2706F352AE4F6444F84459B8DB9CAA02BDD45CC73D1B94059F2CF372D5ED36" },
            { "Room02_KeeseWest", "A8ED770A59575EDBC6870173D66659ADE12F4042350D4F64D6E02CFAAFEDC712" },
            { "Room03_StalfosEast", "7A2E3E02B3F5BBEFC09F9B340F5BDC156A082DC90D9DD06AB705E5F070C62964" },
            { "Room04_StalfosNorth", "EB73E31711EFECBC972501B3C3253D280F8E37CA4D6B8172E3400E5C1C2FB02B" },
            { "Room05_StalfosKey", "B1BFC5A60DA3DB9279AA68160FDA1E082F5192CAB88AA00AED31C9E043A25598" },
            { "Room06_KeeseNorthWest", "29B35B01A59FD3C26C19E8FA9A7F42296DC722B7E846155E65E8AF3CC9998932" },
            { "Room07_Compass", "4389F76915BA2178A33A60A90CC7CA337F52A42DEF3DBC7BE0234D87DE70854E" },
            { "Room08_MovableBlock", "0D557C35430520816BB0DDCC8134E6BE3A54E35C3638B5F829BB035900FCB387" },
            { "Room09_OldMan", "7DF6CF7B2730026ADBA9ED2C9E84A38C34DF57BB34EFC767C797B75EA10579C6" },
            { "Room10_Map", "F0EFC3A3E07F3AE64C53657350CE39F20731E592DE4BDA0F35175980C8B35417" },
            { "Room11_Boomerang", "584E5F8471D63BC076791D59DBAE339C6DDDF5AE92A3BC7C21B796059F7B441C" },
            { "Room12_Wallmasters", "EDEF67234E33098D544E442F60797A0118F9B1D2AC3E7065E761684D3C34F091" },
            { "Room13_WaterMaze", "27E3A834162853682D86B3F3CACBBDBB0DBCFCAAE68F736C2A92E58B9414D735" },
            { "Room14_GoriyaKey", "D430485C6A8F7C584BD911429480CBBC9A8B7CC2E931D91CA7F38175B28CB170" },
            { "Room15_BladeTraps", "BF032E30AA7C7682C6A545A9DB0431B2A39319FDE62EAD042F8E3D6339A2FD22" },
            { "Room16_BowPassage", "0C2B0C9CA72C8E262D2994D72620B1D6C71445534520150433F76CF3935BD3BD" },
            { "Room17_Aquamentus", "37C31C47FD5D1C26FA6F43E78F4897B84B7F30C5EC8C611F9F71019CDE1CD6C5" },
            { "Room18_Triforce", "B7438E8B3BDBB87FF415549242686B5E03609626E0AFCED6B6985830F591F9B7" },
            { "Room19_BlueGoriyas", "BD3C7DE2B0FBFF30C614CA6EFA866BB6B84AFCED6BDD0CAC2751B680A6925FAA" }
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
                game => game.SetHearts(GameSettings.MostHearts).GiveBombs(Bombs));
        }
    }
}
