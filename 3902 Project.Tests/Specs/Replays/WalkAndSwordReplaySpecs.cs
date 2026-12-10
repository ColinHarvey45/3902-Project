using System.Linq;
using CSE_3902_Project;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Replays
{
    // Ten seconds in every room, with two seeds, of Link walking about, swinging his sword (never long enough to
    // charge it), pausing and getting hurt, but never using an item, so the rules about items that are to change
    // leave these alone. Each digest was recorded from the game before the refactor
    public sealed class WalkAndSwordReplaySpecs
    {
        // Seed 1 plays the script as it is written, and seed 2 plays it mirrored, left for right, so that a room
        // with nothing random in it still gets two different replays
        private const int MirroredSeed = 2;

        // Each move: the keys held down, and for how many frames; ten seconds in all
        private static readonly (Keys[] Keys, int Frames)[] Script =
        [
            ([], 20), ([Keys.W], 45), ([Keys.Z], 1), ([], 20), ([Keys.A], 40), ([Keys.Z], 1), ([], 20),
            ([Keys.S], 25), ([Keys.D], 70), ([Keys.Z], 1), ([], 15), ([Keys.W, Keys.D], 30),
            ([Keys.Space], 1), ([], 30), ([Keys.Space], 1), ([Keys.Up], 30), ([Keys.Left], 1), ([Keys.Z], 1),
            ([], 20), ([Keys.Down], 40), ([Keys.E], 1), ([], 30), ([Keys.Right], 45), ([Keys.N], 1), ([], 10),
            ([Keys.Z], 1), ([], 30), ([Keys.Up, Keys.Left], 40), ([Keys.S], 30)
        ];

        private static readonly (Keys[] Keys, int Frames)[] MirroredScript =
            [.. Script.Select(move => (move.Keys.Select(Mirrored).ToArray(), move.Frames))];

        // The room, the seed, and the digest of the replay
        public static TheoryData<string, int, string> Replays { get; } = new()
        {
            { "Room01_Entrance", 1, "384867DC550892018BCC1DCFF7C40158F6C5B2033AD34EB7C4AE84B94E2CDFE8" },
            { "Room02_KeeseWest", 1, "86D87A1C26B13A22B25B6A7E1180655FFD2B123EBAA0F1EB5C0A4E690C5BE501" },
            { "Room03_StalfosEast", 1, "546D8E4D715D7814D05A4C4F7B40A70FF4C0228DA31455DAAF0485D418F1C1B2" },
            { "Room04_StalfosNorth", 1, "A0F62C49ACD6472866971F0C4EB474D8127057C09EC4C1E17447DC67577E59AD" },
            { "Room05_StalfosKey", 1, "E4A4820A2F4331945FD6DBC56DA1E86F823AA8927A362FBCB4687DD8D4900789" },
            { "Room06_KeeseNorthWest", 1, "A65601AA6711AE1FE718089B8972D96915B0DBE180ABB86B686C02C2BB732653" },
            { "Room07_Compass", 1, "1BBF2E518F81C59AC8F3AEF3544E5E2153A6FA1A89929CA267CE629413E60B65" },
            { "Room08_MovableBlock", 1, "DAB039F1A4197AFB4F9E46CBE2B42216BFFCF03B4B74FD9AFC4FEC29BDEB149A" },
            { "Room09_OldMan", 1, "D8A67786DF81F2FC4C8B5A69EEE8E38C8D79A5B754BC9DCC7DC24E8526E163CD" },
            { "Room10_Map", 1, "B899E82A62F77E1AEC56FCD8E164B137EAF8B9C6A91BB2FF4820D21FDC2FD22A" },
            { "Room11_Boomerang", 1, "6464BA4DB7EE8F6FA8D6BB6B03E8067EA1CB28A933BAA020E6CDE364BB38456B" },
            { "Room12_Wallmasters", 1, "3B5FA2FA8487C4AAD381BE43EF016AFBBF6057BE05B6F6336EE6BAA5DA89673D" },
            { "Room13_WaterMaze", 1, "4C173697AA09C2983E2A8E1F975ECA48A33BFEC56AFCD343E0F3911C8CF77B82" },
            { "Room14_GoriyaKey", 1, "5C00E095ACD9E308E1E04203608E70D191CBE9F9CD1D0ECA23726C3119A2FEA8" },
            { "Room15_BladeTraps", 1, "E942B2D0B6C354A2841A03C01E690D2ED1281ED22932F75213F91C8BAD1C67D7" },
            { "Room16_BowPassage", 1, "81B7994A5BB0A6150344BF3B08570CDDC671A837D77BE24E7BFE33FE66E6C766" },
            { "Room17_Aquamentus", 1, "39FC38027A034C75C64B3311C332764A18B033363EFCEC5BD7C9DF44F7B50987" },
            { "Room18_Triforce", 1, "3BF21E32C003524BEFBB95E0F8A44B299A354ECAC3CC4E127CC4589FC05A4644" },
            { "Room19_BlueGoriyas", 1, "32187355C625F93E69F64B1D62189FD64F5E09B78A35E19B1680665591C86562" },
            { "Room01_Entrance", 2, "438D89157FEE72D33243217FCB0569CB93A91C07EE14282640A0132609EBA13D" },
            { "Room02_KeeseWest", 2, "C4816C83BFA9BA76FEDDF06F7D11E493E97E336328A37FA090E1D2D1DDBEDACD" },
            { "Room03_StalfosEast", 2, "1ACBC10ECB4292A11CF64C820753010D9E108D505B0A88B81EAFD0BBA19F3C98" },
            { "Room04_StalfosNorth", 2, "610CF7EAAAEB5AA03C1F914DF161EEEF391921C33F0A866AF3637ED60558D875" },
            { "Room05_StalfosKey", 2, "DDB8E3DE0342D4D7A77F5B0CCF3A5DC785BF4146DD3C5A152232585018218BCC" },
            { "Room06_KeeseNorthWest", 2, "82E7E94F2A67E0F785302BBBF7922FED660C744C68EE4D707648757D107AA6E0" },
            { "Room07_Compass", 2, "992BC6869FC8D28A08AD2BDE78C74966C5BBBDE613A12E4CD2E96342D189459B" },
            { "Room08_MovableBlock", 2, "C5F463F97CD187CC1C0C2F0E028988A3C9D8ADAEDC6961D889DE94A65F5825A0" },
            { "Room09_OldMan", 2, "C5FCE999235B26D94786FDA8CADE1B42568029EF35FC90DD088BEB3E66B3CEFD" },
            { "Room10_Map", 2, "5BD7B330331495FF6042F3A3EAE1C316A029D9FFFDDCC04AC9D37545303820E7" },
            { "Room11_Boomerang", 2, "E5E4A09C76D906575E95721E4F0BA74B678F5EC8204D2BEA77807571E94B6982" },
            { "Room12_Wallmasters", 2, "7348B484B217042BE2D0DEEDA43220D6C6087129FCEEB45F3D271CC8CB64816F" },
            { "Room13_WaterMaze", 2, "345344B25DD49AECF15B89AE817DBC513E2B3DB13A592C75E6A10DBE4D876429" },
            { "Room14_GoriyaKey", 2, "F7C1CF6BCF9DA28CC697D9CD303E6318A12E1DAB8A0227F382BAFC2AD0CD941E" },
            { "Room15_BladeTraps", 2, "5D6C6DAEDAFFA16FCD71C28ED547D169782846BB93B86DB9C9808257CD24DB66" },
            { "Room16_BowPassage", 2, "766919E70261D70EAD91293663F14249A5490EB3905441734C55973FECA566AD" },
            { "Room17_Aquamentus", 2, "360DAD0E3AC859730B39F498A0CE10817E54550944190C9CA1BF39FE8DF703C6" },
            { "Room18_Triforce", 2, "3BF21E32C003524BEFBB95E0F8A44B299A354ECAC3CC4E127CC4589FC05A4644" },
            { "Room19_BlueGoriyas", 2, "187936CC22505DEB14FF0ABB8E56CB04CDB00224106E844BEFFFC0BE28A0FF33" }
        };

        // The test room's replays: Link picks up the bow on the way, which is to count as finding it
        public static TheoryData<int, string> TestRoomReplays { get; } = new()
        {
            { 1, "70E57D2FB8658918B3AB61B479FA1C4375C37F7F8654626CC9ADAE583E22974E" },
            { 2, "D0FE59F6D40644097BF49293AAF222D548C0DD5BD0C98A44B3CF1B4529136490" }
        };

        [Theory]
        [MemberData(nameof(Replays))]
        public void EveryRoomPlaysExactlyAsRecorded(string room, int seed, string digest)
        {
            Assert.Equal(digest, DigestOf(room, seed));
        }

        [Theory]
        [MemberData(nameof(TestRoomReplays))]
        [Trait("WillChange", "NesItemRules")]
        public void TheTestRoomPlaysExactlyAsRecorded(int seed, string digest)
        {
            Assert.Equal(digest, DigestOf("Room00_Test", seed));
        }

        // Link starts with every heart, so most replays last the whole ten seconds. The B slot is set to what it
        // starts with, so these digests don't depend on how the game starts it
        private static string DigestOf(string room, int seed)
        {
            return StatesReplay.DigestOf(seed, room, seed == MirroredSeed ? MirroredScript : Script,
                game => game.SetHearts(GameSettings.MostHearts).Equip(SecondaryItem.Bomb));
        }

        private static Keys Mirrored(Keys key)
        {
            return key switch
            {
                Keys.A => Keys.D,
                Keys.D => Keys.A,
                Keys.Left => Keys.Right,
                Keys.Right => Keys.Left,
                _ => key
            };
        }
    }
}
