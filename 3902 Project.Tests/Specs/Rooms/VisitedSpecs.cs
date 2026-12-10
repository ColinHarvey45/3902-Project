using System.Linq;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Each room remembers whether Link has been in it (the maps show the rooms he has visited): from the moment he
    // is in it, however he got there, until the game starts again
    public sealed class VisitedSpecs
    {
        private const int ThreePresses = 3;

        // Far longer than Link takes to walk out past the edge of the room through an open doorway
        private const int FramesWalkingIntoIt = 60;

        private const string Entrance = "Room01_Entrance";
        private const string KeeseRoom = "Room02_KeeseWest";
        private const string StalfosRoom = "Room03_StalfosEast";
        private const string MapRoom = "Room10_Map";
        private const string BladeTrapRoom = "Room15_BladeTraps";
        private const string BowPassage = "Room16_BowPassage";

        // Room 15's stairs (a floor tile)
        private const float StairsColumn = 6, StairsRow = 3;

        [Fact]
        public void AtTheStartOnlyTheEntranceHasBeenVisited()
        {
            using TestGame game = TestGame.Start();

            Assert.Equal([Entrance], Visited(game));
        }

        [Fact]
        public void ARoomIsVisitedOnceLinkIsInItNotWhileTheScreenScrolls()
        {
            using TestGame game = TestGame.Start();

            game.PutLinkInDoorway(Direction.Left).Hold(Keys.Left)
                .StepUntil(() => game.State == "RoomTransition", FramesWalkingIntoIt).ReleaseAll();
            Assert.False(game.RoomNamed(KeeseRoom).Visited);

            game.StepUntil(() => game.State == "Playing", FramesWalkingIntoIt);
            Assert.Equal([Entrance, KeeseRoom], Visited(game));
        }

        [Fact]
        public void JumpingStraightToARoomMarksOnlyThatRoom()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(MapRoom);

            Assert.Equal([Entrance, MapRoom], Visited(game));
        }

        [Fact]
        public void PressingPMarksEveryRoomItPassesThrough()
        {
            using TestGame game = TestGame.Start();

            game.Type([.. Enumerable.Repeat(Keys.P, ThreePresses)]);

            Assert.Equal([Entrance, KeeseRoom, StalfosRoom, "Room04_StalfosNorth"], Visited(game));
        }

        [Fact]
        public void TheStairsMarkTheUndergroundPassageVisited()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(BladeTrapRoom).PutLinkAt(StairsColumn, StairsRow).Step();

            Assert.Equal([Entrance, BladeTrapRoom, BowPassage], Visited(game));
        }

        [Fact]
        public void ARoomStaysVisitedAfterLinkLeavesIt()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(StalfosRoom).JumpTo(Entrance);

            Assert.True(game.RoomNamed(StalfosRoom).Visited);
        }

        [Fact]
        public void StartingAgainForgetsEveryRoomVisited()
        {
            using TestGame game = TestGame.Start();
            game.Type([.. Enumerable.Repeat(Keys.P, ThreePresses)]);

            game.Press(Keys.R);

            Assert.Equal([Entrance], Visited(game));
        }

        private static string[] Visited(TestGame game)
        {
            return [.. game.Rooms.AllRooms.Where(room => room.Visited).Select(room => room.Name)];
        }
    }
}
