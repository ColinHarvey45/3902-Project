using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // Each time Link comes into a room, its enemies appear in puffs of smoke, half a second later, just where they
    // were; until then nothing can touch them. Wallmasters hiding in the walls stay hidden. Enemies keep their
    // health and their place while Link is away, and dead ones stay dead
    public sealed class AppearingSpecs
    {
        private const string Spec = "SpecAppearing";
        private const string SomewhereElse = "Room02_KeeseWest";

        // The smoke: three pictures in half a second
        private const int SmokeFrames = 30;

        private const float Column = 6;
        private const float Row = 3;

        // Beside the entrance's right-hand doorway, which leads to room 3 and its five Stalfos
        private const float EntranceDoorColumn = 11;
        private const float EntranceDoorRow = 3;
        private const string StalfosRoom = "Room03_StalfosEast";
        private const int MostFramesToScroll = 120;

        public static TheoryData<string, float, float> Kinds { get; } = new()
        {
            { "Stalfos", Column, Row }, { "Zol", Column, Row }, { "Gel", Column, Row }, { "Keese", Column, Row },
            { "Goriya", Column, Row }, { "BlueGoriya", Column, Row }, { "BladeTrap", Column, Row },
            { "Aquamentus", 7.5f, 2 }
        };

        [Fact]
        public void EnemiesAppearHalfASecondAfterLinkComesIntoTheirRoom()
        {
            using TestGame game = WithRoom(RoomBuilder.Line("Enemy", "Stalfos", Column, Row));

            int[] seen = game.JumpTo(Spec).Record(SmokeFrames, () => game.Enemies().Count);

            Assert.All(seen.Take(SmokeFrames), count => Assert.Equal(0, count));
            Assert.Equal(1, seen[^1]);
        }

        [Theory]
        [MemberData(nameof(Kinds))]
        public void AnEnemyAppearsJustWhereItsLinePutsIt(string kind, float column, float row)
        {
            using TestGame game = WithRoom(RoomBuilder.Line("Enemy", kind, column, row));

            game.JumpTo(Spec).WaitForRoomToAppear();

            Assert.Equal(RoomLayout.TilePosition(column, row), EnemiesProbe.PositionOf(game.TheEnemy()));
        }

        [Fact]
        public void NothingCanTouchAnEnemyOrBeTouchedByItWhileItAppears()
        {
            using TestGame game = WithRoom(RoomBuilder.Line("Enemy", "Goriya", Column, Row));
            int hearts = game.Link.Health;
            game.JumpTo(Spec).PutLinkAt(Column, Row);

            game.Hold(Keys.Z).Step(SmokeFrames - 1);

            Assert.Equal(hearts, game.Link.Health);
            Assert.False(game.Sounds.Played(Sound.EnemyHit));
            Assert.Empty(game.Enemies());
        }

        [Fact]
        public void EnemiesAppearInSmokeAgainEachTimeLinkComesBack()
        {
            using TestGame game = WithRoom(RoomBuilder.Line("Enemy", "Stalfos", Column, Row));
            game.JumpTo(Spec).WaitForRoomToAppear().JumpTo(SomewhereElse).WaitForRoomToAppear();

            int[] seen = game.JumpTo(Spec).Record(SmokeFrames, () => game.Enemies().Count);

            Assert.All(seen.Take(SmokeFrames), count => Assert.Equal(0, count));
            Assert.Equal(1, seen[^1]);
        }

        [Fact]
        public void AnEnemyKeepsItsHealthAndItsPlaceWhileLinkIsAway()
        {
            using TestGame game = WithRoom(RoomBuilder.Line("Enemy", "Goriya", Column, Row));
            IEnemy goriya = game.JumpTo(Spec).WaitForRoomToAppear().TheEnemy();
            game.SwingAt(goriya).WaitForLinkToStand();
            Vector2 left = EnemiesProbe.PositionOf(goriya);

            game.JumpTo(SomewhereElse).WaitForRoomToAppear().JumpTo(Spec).WaitForRoomToAppear();

            Assert.Same(goriya, game.TheEnemy());
            Assert.Equal(2, EnemiesProbe.HitPointsOf(goriya));
            Assert.Equal(left, EnemiesProbe.PositionOf(goriya));
        }

        [Fact]
        public void DeadEnemiesStayDead()
        {
            using TestGame game = WithRoom(RoomBuilder.Line("Enemy", "Stalfos", Column, Row));
            game.SwingAt(game.JumpTo(Spec).WaitForRoomToAppear().TheEnemy());

            game.JumpTo(SomewhereElse).WaitForRoomToAppear().JumpTo(Spec).Step(SmokeFrames);

            Assert.Empty(game.Enemies());
            Assert.True(game.Room.IsCleared);
        }

        [Fact]
        public void WallmastersHidingInTheWallsDontAppearInSmoke()
        {
            using TestGame game = WithRoom(RoomBuilder.Line("Enemy", "Wallmaster", Column, Row));

            game.JumpTo(Spec);

            Assert.True(EnemiesProbe.IsHidden(game.TheEnemy()));
        }

        // Walking right out of the entrance into room 3: the screen scrolls, and then the Stalfos appear
        [Fact]
        public void ComingInThroughADoorwayTheEnemiesAppearHalfASecondAfterTheScreenHasScrolled()
        {
            using TestGame game = TestGame.Start();
            game.PutLinkAt(EntranceDoorColumn, EntranceDoorRow).Hold(Keys.Right)
                .StepUntil(() => game.State == "RoomTransition", MostFramesToScroll).ReleaseAll()
                .StepUntil(() => game.State == "Playing", MostFramesToScroll);

            int[] seen = game.Record(SmokeFrames, () => game.Enemies().Count);

            Assert.Equal(StalfosRoom, game.Room.Name);
            Assert.All(seen.Take(SmokeFrames), count => Assert.Equal(0, count));
            Assert.Equal(5, seen[^1]);
        }

        private static TestGame WithRoom(params string[] lines) =>
            TestGame.WithRooms(TestGame.DefaultSeed, new SpecRoom(Spec, lines));
    }
}
