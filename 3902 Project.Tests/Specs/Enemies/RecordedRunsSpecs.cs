using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.Enemies
{
    // Whole runs, frame by frame, recorded from the game as it was before the refactor (see Probe/RunLog): any
    // change to what the enemies do in them, however small, changes the digest. Each kind alone in an empty room for
    // ten seconds, with Link out of reach in the gap in the bottom wall; and five seconds of each of the dungeon's
    // rooms with enemies, with Link standing where he came in at the entrance
    public sealed class RecordedRunsSpecs
    {
        private const int TenSeconds = 600; // frames
        private const int FiveSeconds = 300; // frames

        // Floor tiles: the middle of the floor; a Blade Trap in the top-left corner; Aquamentus where he is in his room
        private const float Column = 6;
        private const float Row = 3;
        private const float Corner = 0;
        private const float BossColumn = 7.5f;
        private const float BossRow = 2;

        // The digests, recorded from the game as it was before the refactor (seed 1)
        private const string StalfosAlone = "8E0930A33805B43A10611FBAE7C1EC2582A5EC88E382924156C0590F5C211820";
        private const string ZolAlone = "E78C88F6AA3BAB01BB5F733E4DDB27626F0E4689275F500F4A7DC9114FF5C374";
        private const string GelAlone = "00BEEAF7363D7E69769EE33D3AEE36946438F199BF4C8384093293683210DF04";
        private const string KeeseAlone = "A71EDEB329F8E5BDD54E8FDBCDC6247652BE0246F426600DADD950CCD355CFF4";
        private const string GoriyaAlone = "475C4759723CB71BC4D60957CB6BAE5C04A30F4568A34BE56247D01DBBFBE9B3";
        private const string BlueGoriyaAlone = "6974C3348D883B81F5988C86C8ABB5EEF8E50576AEF20AB3C7A7089C902B0DD4";
        private const string WallmasterAlone = "48C17C7CC8AFAACBABEFEC1C342E094E924DD8ECF11FDCC67E41539237E5B117";
        private const string BladeTrapAlone = "83DD88F83A98476724657B1C6D9A84419721548C5DBC32C17A0A1A09D9BF602A";
        private const string AquamentusAlone = "87FE05288C65818E7C94B2F48B0B3258152D2452C824EBFDE6E3948D7D5DDFD5";
        private const string Room02KeeseWest = "56427A38360643CF81598CAFABA705F2A274857E6D999EE2A2CB53B18C08798A";
        private const string Room03StalfosEast = "D253AE07FE067939E381FBF14DAC27A7A9CC31389F2A4158D60F4D6C4C692B0A";
        private const string Room05StalfosKey = "13EC81412E8CF9A8911DA89A85BFB699969CB59D287F9D9753B5F1D0599A9F8A";
        private const string Room08MovableBlock = "2DEBFAFCE952236D2B58738C3307168D1C1061F62B5EF3B8EF48727B859AED37";
        private const string Room10Map = "198F4B60CE8C6747486FAABF34CA50E1EE8BB54850E388DF7F7854C2DD54A3FB";
        private const string Room11Boomerang = "384E41E6C6FE1024978209B9F2388E55363B4DCD86D085A3DEE495242D2B8FD8";
        private const string Room12Wallmasters = "C3D3C1F9A896F6FCA9523736D845CCC9CA004F3390F951C417CE6B6189884D70";
        private const string Room15BladeTraps = "4510D6F569009820A54264F2835FD39C5E8FB02DB662D4E2C71C5A4F79DDCA45";
        private const string Room17Aquamentus = "59276D1FB6ACF24BC67E2356C3D673E5DA46753A2C43D56DA3E88B28F6360ADA";
        private const string Room19BlueGoriyas = "FA553B3AC05AD7A7CE645033B935D804F099AF1203B69EAB58F689F72534565F";

        public static TheoryData<string, float, float, string> Alone { get; } = new()
        {
            { "Stalfos", Column, Row, StalfosAlone },
            { "Zol", Column, Row, ZolAlone },
            { "Gel", Column, Row, GelAlone },
            { "Keese", Column, Row, KeeseAlone },
            { "Goriya", Column, Row, GoriyaAlone },
            { "BlueGoriya", Column, Row, BlueGoriyaAlone },
            { "Wallmaster", Column, Row, WallmasterAlone },
            { "BladeTrap", Corner, Corner, BladeTrapAlone },
            { "Aquamentus", BossColumn, BossRow, AquamentusAlone }
        };

        public static TheoryData<string, string> DungeonRooms { get; } = new()
        {
            { "Room02_KeeseWest", Room02KeeseWest },
            { "Room03_StalfosEast", Room03StalfosEast },
            { "Room05_StalfosKey", Room05StalfosKey },
            { "Room08_MovableBlock", Room08MovableBlock },
            { "Room10_Map", Room10Map },
            { "Room11_Boomerang", Room11Boomerang },
            { "Room12_Wallmasters", Room12Wallmasters },
            { "Room15_BladeTraps", Room15BladeTraps },
            { "Room17_Aquamentus", Room17Aquamentus },
            { "Room19_BlueGoriyas", Room19BlueGoriyas }
        };

        // Each snapshot shows Link's B slot, which the NES item rules start empty, so these were re-recorded with them
        [Trait("WillChange", "NesItemRules")]
        [Theory]
        [MemberData(nameof(Alone))]
        public void TenSecondsOfEachKindAloneAreExactlyAsRecorded(string kind, float column, float row, string digest)
        {
            using TestGame game = EnemiesArena.Alone(kind, column, row).PutLinkOutOfReach();
            RunLog log = new(game);

            game.Step(TenSeconds);

            Assert.Equal(digest, log.Digest());
        }

        // Each snapshot shows Link's B slot, which the NES item rules start empty, so these were re-recorded with them
        [Trait("WillChange", "NesItemRules")]
        [Theory]
        [MemberData(nameof(DungeonRooms))]
        public void FiveSecondsOfEachRoomWithEnemiesAreExactlyAsRecorded(string room, string digest)
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(room).WaitForRoomToAppear();
            RunLog log = new(game);

            game.Step(FiveSeconds);

            Assert.Equal(digest, log.Digest());
        }
    }
}
