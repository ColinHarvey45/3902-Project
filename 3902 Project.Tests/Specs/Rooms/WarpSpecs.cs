using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // The stairs in room 15 lead down to the underground passage, onto the top of its ladder, and climbing off the
    // top of the ladder leads back onto the stairs. Link goes once his middle is on them, with the stairs sound,
    // and only by stepping onto them: having come up onto the stairs he has to walk off and back on to go down
    public sealed class WarpSpecs
    {
        private const string BladeTrapRoom = "Room15_BladeTraps";
        private const string BowPassage = "Room16_BowPassage";

        // Room 15's stairs, the tile above the top of the passage's left ladder (floor tiles; the passage has no
        // walls, so it is above the floor), and the floor tile below room 15's block that only goes up
        private const float StairsColumn = 6, StairsRow = 3;
        private const float LadderTopColumn = 1, LadderTopRow = -1, AboveTheLadderRow = -2;
        private const float BelowTheBlockColumn = 4, BelowTheBlockRow = 4;

        // Walking right from the tile left of the stairs, Link's edge is on them after 3 frames and his middle
        // after 11 (he walks 3 pixels a frame)
        private const int FramesUntilHisMiddleIsOnThem = 11;

        // Long enough to walk a few tiles, or to push a block for half a second and follow it as it slides
        private const int MostFramesToWalk = 60;
        private const int MostFramesToPush = 200;

        // Down and back up again
        private const int TwoTrips = 2;

        // A spec room's warp, from its floor tile (2, 2) to the tile (3.5, 4.5) of another spec room
        private const float SpecStairsColumn = 2, SpecStairsRow = 2, SpecLandingColumn = 3.5f, SpecLandingRow = 4.5f;
        private static readonly string[] StairsToSpecTo = ["Warp,2,2,SpecTo,3.5,4.5"];
        private static readonly string[] NoLines = [];

        [Fact]
        public void OnlyTheStairsAndTheLadderTopLeadToOtherRooms()
        {
            using TestGame game = TestGame.Start();

            string[] withWarps = [.. game.Rooms.AllRooms.Where(room => RoomsView.Warps(room).Count > 0).Select(room => room.Name)];
            Assert.Equal([BladeTrapRoom, BowPassage], withWarps);
            Assert.Equal((Tile(StairsColumn, StairsRow), BowPassage, RoomLayout.TilePosition(LadderTopColumn, LadderTopRow)),
                RoomsView.Warps(game.RoomNamed(BladeTrapRoom)).Single());
            Assert.Equal((Tile(LadderTopColumn, AboveTheLadderRow), BladeTrapRoom, RoomLayout.TilePosition(StairsColumn, StairsRow)),
                RoomsView.Warps(game.RoomNamed(BowPassage)).Single());
        }

        [Fact]
        public void SteppingOntoTheStairsTakesLinkDownOntoTheLadderTop()
        {
            using TestGame game = TestGame.Start();

            game.JumpTo(BladeTrapRoom).PutLinkAt(StairsColumn, StairsRow).Step();

            Assert.Equal(BowPassage, game.Room.Name);
            Assert.Equal(RoomLayout.TilePosition(LadderTopColumn, LadderTopRow), game.Link.Position);
            Assert.Contains(game.Sounds.InFrame(game.Frame), request => request.IsPlay(Sound.Stairs));
        }

        [Fact]
        public void OnlyLinksMiddleOnTheStairsTakesHimDown()
        {
            using TestGame game = TestGame.Start();
            Rectangle stairs = Tile(StairsColumn, StairsRow);

            game.JumpTo(BladeTrapRoom).PutLinkAt(StairsColumn - 1, StairsRow).Hold(Keys.Right)
                .Step(FramesUntilHisMiddleIsOnThem - 1);
            Assert.Equal(BladeTrapRoom, game.Room.Name);
            Assert.True(game.Link.Collider.GetCollider().Intersects(stairs));

            game.Step();
            Assert.Equal(BowPassage, game.Room.Name);
        }

        [Fact]
        public void ClimbingOffTheTopOfTheLadderTakesLinkBackOntoTheStairsAndHeStaysThere()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(BladeTrapRoom).PutLinkAt(StairsColumn, StairsRow).Step();

            game.Hold(Keys.Up).StepUntil(() => game.Room.Name == BladeTrapRoom, MostFramesToWalk).ReleaseAll();
            Assert.Equal(RoomLayout.TilePosition(StairsColumn, StairsRow), game.Link.Position);

            game.Step(MostFramesToWalk);
            Assert.Equal(BladeTrapRoom, game.Room.Name);
            Assert.Equal(TwoTrips, game.Sounds.CountPlayed(Sound.Stairs));
        }

        [Fact]
        public void WalkingOffTheStairsAndBackOnTakesLinkDownAgain()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(BladeTrapRoom).PutLinkAt(StairsColumn, StairsRow).Step();
            game.Hold(Keys.Up).StepUntil(() => game.Room.Name == BladeTrapRoom, MostFramesToWalk).ReleaseAll();

            game.Hold(Keys.Left).Step(FramesUntilHisMiddleIsOnThem).ReleaseAll();
            game.Hold(Keys.Right).StepUntil(() => game.Room.Name == BowPassage, MostFramesToWalk);

            Assert.Equal(RoomLayout.TilePosition(LadderTopColumn, LadderTopRow), game.Link.Position);
        }

        // As in the NES: the leftmost block of the diamond goes up, and the way to the stairs is open
        [Fact]
        public void PushingRoomFifteensBlockUpOpensTheWayToTheStairs()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(BladeTrapRoom).WaitForRoomToAppear().PutLinkAt(BelowTheBlockColumn, BelowTheBlockRow);

            game.Hold(Keys.Up).StepUntil(() => PushableBlock(game).HasMoved, MostFramesToPush).ReleaseAll();
            game.Hold(Keys.Right).StepUntil(() => game.Room.Name == BowPassage, MostFramesToWalk);

            Assert.True(game.Sounds.Played(Sound.Secret));
        }

        [Fact]
        public void RoomFifteensBlockOnlyGoesUp()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(BladeTrapRoom).WaitForRoomToAppear().PutLinkAt(BelowTheBlockColumn - 1, StairsRow);

            game.Hold(Keys.Right).Step(MostFramesToPush);

            Assert.False(PushableBlock(game).HasMoved);
        }

        [Fact]
        public void AWarpLineTakesLinkToTheTileItNamesInTheRoomItNames()
        {
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, new SpecRoom("SpecFrom", StairsToSpecTo),
                new SpecRoom("SpecTo", NoLines));

            game.JumpTo("SpecFrom").PutLinkAt(SpecStairsColumn, SpecStairsRow).Step();

            Assert.Equal("SpecTo", game.Room.Name);
            Assert.Equal(RoomLayout.TilePosition(SpecLandingColumn, SpecLandingRow), game.Link.Position);
        }

        private static IPushableBlock PushableBlock(TestGame game)
        {
            return game.Room.Blocks.OfType<IPushableBlock>().Single();
        }

        private static Rectangle Tile(float column, float row)
        {
            Point corner = RoomLayout.TilePosition(column, row).ToPoint();
            return new Rectangle(corner.X, corner.Y, RoomLayout.TileSize, RoomLayout.TileSize);
        }
    }
}
