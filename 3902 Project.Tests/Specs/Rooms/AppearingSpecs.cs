using System.Collections.Generic;
using System.Linq;
using CSE_3902_Project;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.Rooms
{
    // As in the NES, each time Link comes into a room its enemies, the Old Man and his fires appear from puffs of
    // smoke for half a second; meanwhile the room shows no enemies or NPCs, nothing can touch them (the fires are
    // still solid) and the room isn't cleared. Wallmasters hiding in the walls don't appear. Coming back, and
    // leaving before the smoke clears, are in AppearingAgainSpecs
    public sealed class AppearingSpecs
    {
        private const int PuffFrames = 30; // half a second
        private const int NoPuff = 0;
        private const int FramesPartWay = 10;

        private const string StalfosRoom = "Room03_StalfosEast";
        private const string OldMansRoom = "Room09_OldMan";
        private const int StalfosInRoomThree = 5;

        // A floor tile one of room 3's Stalfos starts on; and in room 9, the columns of the left fire and the Old
        // Man, the row they stand on, and the row below them
        private const float StalfosColumn = 6, StalfosRow = 1;
        private const float FireColumn = 2.5f, OldManColumn = 5.5f, TheirRow = 2, BelowThemRow = 3;

        // Each room, and how long its puffs of smoke last when Link comes in: none in a room with nobody to appear,
        // or only Wallmasters hiding in the walls
        public static TheoryData<string, int> PuffsByRoom { get; } = new()
        {
            { "Room00_Test", PuffFrames }, { "Room01_Entrance", NoPuff },
            { "Room02_KeeseWest", PuffFrames }, { "Room03_StalfosEast", PuffFrames },
            { "Room04_StalfosNorth", PuffFrames }, { "Room05_StalfosKey", PuffFrames },
            { "Room06_KeeseNorthWest", PuffFrames }, { "Room07_Compass", PuffFrames },
            { "Room08_MovableBlock", PuffFrames }, { "Room09_OldMan", PuffFrames },
            { "Room10_Map", PuffFrames }, { "Room11_Boomerang", PuffFrames },
            { "Room12_Wallmasters", NoPuff }, { "Room13_WaterMaze", PuffFrames },
            { "Room14_GoriyaKey", PuffFrames }, { "Room15_BladeTraps", PuffFrames },
            { "Room16_BowPassage", PuffFrames }, { "Room17_Aquamentus", PuffFrames },
            { "Room18_Triforce", NoPuff }, { "Room19_BlueGoriyas", PuffFrames }
        };

        [Theory]
        [MemberData(nameof(PuffsByRoom))]
        public void ComingIntoARoomItsEnemiesAppearFromSmokeForHalfASecond(string room, int frames)
        {
            using TestGame game = TestGame.Start();
            int start = game.JumpTo(room).Frame;

            Assert.Equal(frames, game.WaitForRoomToAppear().Frame - start);
        }

        [Fact]
        public void WhileTheSmokeLastsTheRoomShowsNoEnemiesAndIsntCleared()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(StalfosRoom).Step(PuffFrames - 1);
            Assert.Empty(game.Room.Enemies);
            Assert.False(game.Room.IsCleared);

            game.Step();
            Assert.Equal(StalfosInRoomThree, game.Room.Enemies.Count);
        }

        [Fact]
        public void TheOldManAppearsFromTheSmokeToo()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(OldMansRoom).Step(PuffFrames - 1);
            Assert.Empty(game.Room.Npcs);

            game.Step();
            Assert.Equal(["OldMan"], game.Room.Npcs.Select(npc => Labels.Of(npc)));
        }

        [Fact]
        public void TheEnemiesWaitWhereTheyAreUntilTheSmokeClears()
        {
            using TestGame game = TestGame.Start();
            Rectangle[] before = Hitboxes(game.RoomNamed(StalfosRoom).Enemies);

            game.JumpTo(StalfosRoom).WaitForRoomToAppear();

            Assert.Equal(before, Hitboxes(game.Room.Enemies));
        }

        [Fact]
        public void NothingHurtsLinkWhileTheEnemiesAppear()
        {
            using TestGame game = TestGame.Start();
            int hearts = game.Link.Health;

            game.JumpTo(StalfosRoom).PutLinkAt(StalfosColumn, StalfosRow).Step(PuffFrames - 1);

            Assert.Equal(hearts, game.Link.Health);
        }

        [Fact]
        public void TheOldMansFiresAreSolidWhileTheyAppear()
        {
            using TestGame game = TestGame.Start();
            float fireBottom = RoomLayout.TilePosition(FireColumn, TheirRow).Y + RoomLayout.TileSize;

            game.JumpTo(OldMansRoom).PutLinkAt(FireColumn, BelowThemRow).Hold(Keys.Up).Step(FramesPartWay);

            Assert.Equal(fireBottom, game.Link.Collider.GetCollider().Top);
        }

        [Fact]
        public void LinkCanWalkThroughWhereTheOldManStandsWhileHeAppears()
        {
            using TestGame game = TestGame.Start();
            Vector2 start = game.JumpTo(OldMansRoom).PutLinkAt(OldManColumn, BelowThemRow).Link.Position;

            game.Hold(Keys.Up).Step(FramesPartWay);

            Vector2 walked = Direction.Up.ToVector() * GameSettings.LinkWalkSpeed * FramesPartWay;
            Assert.Equal(start + walked, game.Link.Position);
        }

        private static Rectangle[] Hitboxes(IEnumerable<IEnemy> enemies)
        {
            return [.. enemies.Select(enemy => enemy.Collider.GetCollider())];
        }
    }
}
