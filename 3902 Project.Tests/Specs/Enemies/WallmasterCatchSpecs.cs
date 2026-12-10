using System.Linq;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // A Wallmaster that touches Link catches him instead of hurting him: it holds him where it is, against the wall,
    // and he can't walk, swing his sword or use items; a second later he is back at the entrance. Link standing just
    // inside the bottom doorway, where he starts, is by the bottom wall, so one comes out along it and into him
    public sealed class WallmasterCatchSpecs
    {
        // Where its line puts it doesn't matter
        private const float Column = 7.5f;
        private const float Row = 2;

        // Far longer than one takes to come out and reach him
        private const int MostFramesToCatch = 1800;

        // A second, at 60 frames a second
        private const int CarryFrames = 60;

        private const string Entrance = "Room01_Entrance";
        private const string SomewhereElse = "Room02_KeeseWest";

        [Fact]
        public void AWallmasterThatTouchesLinkCatchesHimWithoutHurtingHim()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row);
            int hearts = game.Link.Health;

            game.StepUntil(() => EnemiesProbe.IsHoldingLink(game.TheEnemy()), MostFramesToCatch);

            Assert.Equal("Held", game.LinkState);
            Assert.Equal(hearts, game.Link.Health);
            Assert.False(game.Sounds.Played(Sound.LinkHurt));
        }

        [Fact]
        public void ACaughtLinkIsHeldWhereTheWallmasterIsAndCantWalkSwingOrUseItems()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row).GiveBombs(1);
            IEnemy wallmaster = game.TheEnemy();
            game.StepUntil(() => EnemiesProbe.IsHoldingLink(wallmaster), MostFramesToCatch).Step();
            int mark = game.Sounds.Mark();

            game.Hold(Keys.Left).Step().Press(Keys.Z).Press(Keys.D1).Press(Keys.D3).ReleaseAll();

            Assert.Equal(EnemiesProbe.PositionOf(wallmaster), game.Link.Position);
            Assert.Equal("Held", game.LinkState);
            Assert.DoesNotContain(game.Sounds.Requests.Skip(mark), request => request.Name == nameof(AudioManager.Play));
        }

        [Fact]
        public void ASecondAfterItCatchesHimLinkIsBackAtTheEntranceUnhurt()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row);
            int hearts = game.Link.Health;
            game.StepUntil(() => EnemiesProbe.IsHoldingLink(game.TheEnemy()), MostFramesToCatch);
            int caught = game.Frame;

            game.StepUntil(() => game.Room.Name == Entrance, CarryFrames + 1);

            Assert.Equal(CarryFrames, game.Frame - caught);
            Assert.Equal(RoomLayout.EntryPosition(Direction.Down), game.Link.Position);
            Assert.Equal(hearts, game.Link.Health);
            Assert.Equal("Standing", game.LinkState);
            Assert.Equal("Playing", game.State);
        }

        [Fact]
        public void LeavingTheRoomWhileCaughtLetsLinkGoAndSendsTheWallmasterBackIntoTheWall()
        {
            using TestGame game = EnemiesArena.Alone("Wallmaster", Column, Row);
            IEnemy wallmaster = game.TheEnemy();
            game.StepUntil(() => EnemiesProbe.IsHoldingLink(wallmaster), MostFramesToCatch);

            game.JumpTo(SomewhereElse);

            Assert.Equal("Standing", game.LinkState);
            Assert.True(EnemiesProbe.IsHidden(wallmaster));
            Assert.False(EnemiesProbe.IsHoldingLink(wallmaster));
        }
    }
}
