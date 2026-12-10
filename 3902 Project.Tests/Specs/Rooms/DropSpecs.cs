using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.Rooms
{
    // What dying enemies leave: an enemy carrying a key (one Stalfos in room 3, one in room 13) keeps it hidden
    // until it dies, then drops it where it died, and drops nothing else; and whatever any enemy leaves lands on
    // clear floor, beside any block it died over
    public sealed class DropSpecs
    {
        // Far longer than the burst of light a dying enemy leaves, after which its drop appears
        private const int BurstFrames = 30;

        // A square block on floor tile (5, 3), with a Keese carrying a key over it
        private const int BlockColumn = 5, BlockRow = 3;
        private static readonly string[] KeeseWithAKeyOverABlock =
            [.. RoomBuilder.FloorWith('Q', BlockColumn, BlockRow), "Enemy,Keese,5,3,Key"];

        // Each room with an enemy carrying a key, and that enemy's place in the room file's list of enemies
        public static TheoryData<string, int> KeyCarriers { get; } = new()
        {
            { "Room03_StalfosEast", 2 }, { "Room13_WaterMaze", 2 }
        };

        // Every room with enemies that can be killed (room 12's Wallmasters stay in the walls until Link walks by)
        public static TheoryData<string> RoomsWithEnemies { get; } = new()
        {
            "Room00_Test", "Room02_KeeseWest", "Room03_StalfosEast", "Room04_StalfosNorth", "Room05_StalfosKey",
            "Room06_KeeseNorthWest", "Room07_Compass", "Room08_MovableBlock", "Room10_Map", "Room11_Boomerang",
            "Room13_WaterMaze", "Room14_GoriyaKey", "Room16_BowPassage", "Room17_Aquamentus", "Room19_BlueGoriyas"
        };

        [Theory]
        [MemberData(nameof(KeyCarriers))]
        public void TheOtherEnemiesLeaveNoKey(string room, int carrier)
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(room).WaitForRoomToAppear();
            IEnemy keeper = game.Room.Enemies[carrier];

            foreach (IEnemy enemy in game.Room.Enemies.Where(each => each != keeper).ToList())
                game.Kill(enemy);
            game.Step(BurstFrames);

            Assert.DoesNotContain(game.Room.Items, item => Labels.Of(item) == "Key");
            Assert.Contains(keeper, game.Room.Enemies);
        }

        [Theory]
        [MemberData(nameof(KeyCarriers))]
        public void AnEnemysKeyIsHiddenUntilItDiesThenDroppedWhereItDied(string room, int carrier)
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(room).WaitForRoomToAppear();
            IEnemy keeper = game.Room.Enemies[carrier];
            Assert.DoesNotContain(game.Room.Items, item => Labels.Of(item) == "Key");

            Vector2 died = keeper.Collider.GetCollider().Center.ToVector2();
            game.Kill(keeper).Step(BurstFrames);

            IItem key = Assert.Single(game.Room.Items, item => Labels.Of(item) == "Key");
            Rectangle box = key.Collider.GetCollider();
            Assert.Equal(RoomsView.ClearSpotNear(game.Room, died, box.Size), box.Center.ToVector2());
            Assert.Single(game.Room.Items);
        }

        [Theory]
        [MemberData(nameof(RoomsWithEnemies))]
        public void EverythingTheEnemiesLeaveLiesOnClearFloor(string room)
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(room).WaitForRoomToAppear().KillEveryEnemy().Step(BurstFrames);

            Assert.All(game.Room.Items, item =>
                Assert.True(RoomsView.IsOnClearFloor(game.Room, item.Collider.GetCollider()), Labels.Of(item)));
        }

        // A Keese can fly over a block and die there; what it carries lands on the nearest clear floor beside it
        [Fact]
        public void AKeyDroppedOverABlockLandsBesideIt()
        {
            using TestGame game = TestGame.InRoom(KeeseWithAKeyOverABlock);
            IEnemy keese = game.Room.Enemies.Single();
            Vector2 died = keese.Collider.GetCollider().Center.ToVector2();

            game.Kill(keese).Step(BurstFrames);

            Rectangle key = Assert.Single(game.Room.Items).Collider.GetCollider();
            Assert.True(RoomsView.IsOnClearFloor(game.Room, key));
            Assert.Equal(RoomsView.ClearSpotNear(game.Room, died, key.Size), key.Center.ToVector2());
            Assert.NotEqual(died, key.Center.ToVector2());
        }
    }
}
