using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Tests.Support.Probe;
using Xunit;

namespace Tests.Specs.Rooms
{
    // Room 12's Wallmasters, as the room sees them: one comes out of the wall as Link stands by it, catches him,
    // and a second later he is back just inside the entrance's bottom doorway. Leaving the room sends every
    // Wallmaster back into the walls, so coming back there is nothing to appear
    public sealed class WallmasterRoomSpecs
    {
        private const string Entrance = "Room01_Entrance";
        private const string WallmasterRoom = "Room12_Wallmasters";
        private const int Wallmasters = 8;

        // Link stands just inside the bottom doorway, by the wall, until one comes out of it and catches him
        private const int MostFramesToBeCaught = 600;

        // A Wallmaster drags Link for a second before he is taken away
        private const int CarryFrames = 60;

        [Fact]
        public void AWallmasterThatCatchesLinkCarriesHimBackToTheEntrance()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(WallmasterRoom).PutLinkJustInside(Direction.Down)
                .StepUntil(() => game.LinkState == "Held", MostFramesToBeCaught);
            int caught = game.Frame;

            game.StepUntil(() => game.Room.Name == Entrance, MostFramesToBeCaught);

            Assert.Equal(CarryFrames, game.Frame - caught);
            Assert.Equal(RoomLayout.EntryPosition(Direction.Down), game.Link.Position);
            Assert.NotEqual("Held", game.LinkState);
            Assert.True(game.RoomNamed(WallmasterRoom).Visited);
        }

        [Fact]
        public void CarriedOffLinkLeavesEveryWallmasterBackInTheWalls()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(WallmasterRoom).PutLinkJustInside(Direction.Down)
                .StepUntil(() => game.Room.Name == Entrance, MostFramesToBeCaught);

            AssertAllHidden(game);
        }

        [Fact]
        public void LeavingSendsTheWallmasterThatIsOutBackIntoTheWall()
        {
            using TestGame game = TestGame.Start();
            game.JumpTo(WallmasterRoom).PutLinkJustInside(Direction.Down)
                .StepUntil(() => Hiding(game).Any(wallmaster => !wallmaster.IsHidden), MostFramesToBeCaught);

            game.Press(Keys.P);
            AssertAllHidden(game);

            game.Press(Keys.O);
            Assert.False(PrivateReads.IsAppearing(game.Room));
        }

        private static IHidingEnemy[] Hiding(TestGame game)
        {
            return [.. game.RoomNamed(WallmasterRoom).Enemies.OfType<IHidingEnemy>()];
        }

        private static void AssertAllHidden(TestGame game)
        {
            IHidingEnemy[] wallmasters = Hiding(game);
            Assert.Equal(Wallmasters, wallmasters.Length);
            Assert.All(wallmasters, wallmaster => Assert.True(wallmaster.IsHidden));
        }
    }
}
