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
        private const string StalfosAlone = "450933674C6E934BD549E7C33A6435BA767BC7AB258FF12B71C2E2149CCE6DED";
        private const string ZolAlone = "5DDC92F8BBC4B320FFB6F42D9566D4DA78E7825E592B1F3D62EB31D3498553E3";
        private const string GelAlone = "4FAEB56744978E104665FF7116365B3F724096BF012B67B25B3BEBB17C054271";
        private const string KeeseAlone = "B835A1CE1144FE3E2655E377AC47D625411C0CB6D397F91FCF5CA4D2DA0D1FB7";
        private const string GoriyaAlone = "60B2084F45B65026531FCD3F47B6C9596E1C83C609C5F8ABD802572AE937E271";
        private const string BlueGoriyaAlone = "3038FC37958789C997CE248B264A466F6823F3B55630C1123827977B15D45308";
        private const string WallmasterAlone = "0C6CA1C045AC59470B3C6B022897390151620288B4F82BFCA5D9562879E3ABB8";
        private const string BladeTrapAlone = "982D2C661A4FC5A43FFECDFD53E1F6D4DC04B967DE1B7F77D48564EFE5C8C1E4";
        private const string AquamentusAlone = "93230CB8F160BAAFDE04EBE8E9F4A9073329AFFCCC0C39380233C96BCA631608";
        private const string Room02KeeseWest = "0A162A72602BCD42291CDB1764BF844E280E0C96D27F1ED24D1438749B788707";
        private const string Room03StalfosEast = "A9E8F87E2860E2298D422EA630B8868490BD8CEB40036F15EB7C56F4E224DF1D";
        private const string Room05StalfosKey = "CC45CCB26BD385AFD10FE53C99B42DA5792E0D0ADE3C12C257AE8E94E3704808";
        private const string Room08MovableBlock = "F6D48D9ADC61FC2F1CD79CCF035AD323A3780B7C9D38889EF3AC04735D964E64";
        private const string Room10Map = "E3E4454962C24222F049A5557D4FDDE42E90D825EC670A0E4C6FF69BDDE16AD1";
        private const string Room11Boomerang = "8CCF4EC3230F0D327404B72758A61187BB4590D9D2140B9384645804C627587D";
        private const string Room12Wallmasters = "326D62D144BCD37EACBC752B3DD2D2D53964695A32DF2EDF99696E34174F8630";
        private const string Room15BladeTraps = "B5E23DD913D9424FB12624DFBC571FD50DB1373B5FAADF782F4D392089ABF3DD";
        private const string Room17Aquamentus = "2371829A9E5E19363D04E3949BA5B61F81F80121D1CBD5DEDE3DBCDC9CA78E0F";
        private const string Room19BlueGoriyas = "4E93A36D0B33A47E7FC1DC630549AB33C42C83CD5FB7F54ACF18C7B1F9BF7412";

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

        [Theory]
        [MemberData(nameof(Alone))]
        public void TenSecondsOfEachKindAloneAreExactlyAsRecorded(string kind, float column, float row, string digest)
        {
            using TestGame game = EnemiesArena.Alone(kind, column, row).PutLinkOutOfReach();
            RunLog log = new(game);

            game.Step(TenSeconds);

            Assert.Equal(digest, log.Digest());
        }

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
