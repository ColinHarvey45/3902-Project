using System.Collections.Generic;
using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;
using static Tests.Support.StatesSetup;

namespace Tests.Specs.States
{
    // Walking out through a doorway with a room beyond it scrolls the screen to that room for a second, with no
    // keys working, and Link ends up just inside the doorway on the other side
    public sealed class RoomTransitionSpecs
    {
        // The scroll lasts a second: this many frames after the one Link walked out on
        private const int ScrollFrames = 60;

        private const int HeldFrames = 10;
        private const int TwoSeconds = 120; // frames
        private const int KeeseInWestRoom = 3;

        [Fact]
        public void WalkingOutThroughADoorwayScrollsToTheRoomBeyond()
        {
            using TestGame game = TestGame.Start();

            game.StartScrollingWest();

            Assert.Equal(RoomTransition, game.State);
        }

        [Fact]
        public void TheScrollTakesASecond()
        {
            using TestGame game = TestGame.Start();
            game.StartScrollingWest();
            int started = game.Frame;

            game.StepUntilPlaying();

            Assert.Equal(ScrollFrames, game.Frame - started);
        }

        [Fact]
        public void LinkEndsUpJustInsideTheDoorwayOnTheOtherSide()
        {
            using TestGame game = TestGame.Start();

            game.StartScrollingWest().StepUntilPlaying();

            Assert.Equal(WestOfEntrance, game.Room.Name);
            Assert.Equal(RoomLayout.EntryPosition(Direction.Right), game.Link.Position);
        }

        // The rooms slide along under him, so on screen he moves steadily from the left edge to the right side
        [Fact]
        public void LinkSlidesSteadilyAcrossTheScreen()
        {
            using TestGame game = TestGame.Start();
            game.StartScrollingWest();
            List<Vector2> positions = [game.Link.Position];

            while (game.State == RoomTransition)
                positions.Add(game.Step().Link.Position);

            for (int i = 1; i < positions.Count; i++)
            {
                Assert.True(positions[i].X > positions[i - 1].X, $"frame {i}");
                Assert.Equal(positions[0].Y, positions[i].Y);
            }
        }

        // The current room only changes at the end, which is also when the new room counts as visited
        [Fact]
        public void TheRoomChangesOnlyWhenTheScrollIsOver()
        {
            using TestGame game = TestGame.Start();
            game.StartScrollingWest().Step(ScrollFrames - 1);

            Assert.Equal(Entrance, game.Room.Name);
            Assert.False(game.RoomNamed(WestOfEntrance).Visited);

            game.Step();
            Assert.Equal(WestOfEntrance, game.Room.Name);
            Assert.True(game.RoomNamed(WestOfEntrance).Visited);
        }

        [Fact]
        public void TheNewRoomsEnemiesAppearOnlyOnceLinkIsIn()
        {
            using TestGame game = TestGame.Start();
            game.StartScrollingWest().StepUntilPlaying();

            Assert.Empty(game.Room.Enemies);

            game.WaitForRoomToAppear();
            Assert.Equal(KeeseInWestRoom, game.Room.Enemies.Count);
        }

        // Pause, the inventory, the sword and the room keys are all pressed (and let go) during the scroll
        [Fact]
        public void NoKeysWorkDuringTheScroll()
        {
            using TestGame game = TestGame.Start();
            game.StartScrollingWest();
            int mark = game.Sounds.Mark();

            game.Press(Keys.Space).Press(Keys.F).Press(Keys.Z).Press(Keys.P).StepUntilPlaying().Step(HeldFrames);

            Assert.Equal(Playing, game.State);
            Assert.Equal(WestOfEntrance, game.Room.Name);
            Assert.False(game.Sounds.PlayedSince(mark, Sound.SwordSlash));
        }

        // Space held down through the end of the scroll doesn't count as a press when playing starts again
        [Fact]
        public void AKeyHeldThroughTheScrollDoesNotCountAsAPressAfterIt()
        {
            using TestGame game = TestGame.Start();

            game.StartScrollingWest().Hold(Keys.Space).StepUntilPlaying().Step(HeldFrames);

            Assert.Equal(Playing, game.State);
        }

        // A walk key held all the way through walks him on into the new room as soon as the scroll is over
        [Fact]
        public void AWalkKeyHeldThroughTheScrollKeepsLinkWalking()
        {
            using TestGame game = TestGame.Start();

            game.StartScrollingWest().Hold(Keys.Left).StepUntilPlaying().Step(HeldFrames);

            Assert.True(game.Link.Position.X < RoomLayout.EntryPosition(Direction.Right).X);
            Assert.Equal(Direction.Left, game.Facing);
        }

        // The entrance's bottom doorway leads nowhere (there is no overworld), so Link stays in the entrance
        [Fact]
        public void ADoorwayWithNoRoomBeyondDoesNotScroll()
        {
            using TestGame game = TestGame.Start();

            game.Hold(Keys.Down).Step(TwoSeconds);

            Assert.Equal(Playing, game.State);
            Assert.Equal(Entrance, game.Room.Name);
        }
    }
}
