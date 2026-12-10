using System.Linq;
using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Player
{
    // A Wallmaster catching Link holds him: as in the NES he can't walk, swing his sword or use items until it lets go,
    // which it does when it has carried him back to the entrance, or when he leaves the room. He starts by the bottom
    // wall, so one soon comes out along it and catches him (see PlayerKit)
    public sealed class HeldSpecs
    {
        private const string Wallmaster = "Enemy,Wallmaster,0,0";
        private const int StartingHearts = 3;

        // Long enough for the Wallmaster to come out and reach him, or to carry him off
        private const int AFewSeconds = 600; // frames

        // Fewer than it takes to carry him off
        private const int AFewFrames = 10;

        public static TheoryData<Keys> MoveKeys { get; } = new() { Keys.W, Keys.A, Keys.S, Keys.D };
        public static TheoryData<Keys> SwordKeys { get; } = new() { Keys.Z, Keys.N };
        public static TheoryData<Keys> ItemKeys { get; } = new() { Keys.D1, Keys.D2, Keys.D3, Keys.X, Keys.B };

        [Fact]
        public void AWallmasterCatchesLinkWithoutHurtingHim()
        {
            using TestGame game = CaughtByAWallmaster();

            Assert.Equal("Held", game.LinkState);
            Assert.Equal(StartingHearts, game.Link.Health);
            Assert.Equal("Healthy", game.LinkHealth());
        }

        [Theory]
        [MemberData(nameof(MoveKeys))]
        public void TheMoveKeysDoNotTurnOrWalkLinkWhileHeIsHeld(Keys key)
        {
            using TestGame game = CaughtByAWallmaster();
            Direction facing = game.Facing;

            game.Hold(key).Step(AFewFrames);

            Assert.Equal(facing, game.Facing);
            Assert.Equal("Held", game.LinkState);
        }

        [Theory]
        [MemberData(nameof(SwordKeys))]
        public void LinkCanNotSwingHisSwordWhileHeIsHeld(Keys key)
        {
            using TestGame game = CaughtByAWallmaster();
            int mark = game.Sounds.Mark();

            game.Press(key);

            Assert.Empty(game.Flying());
            Assert.False(game.Sounds.PlayedSince(mark, Sound.SwordSlash));
        }

        [Theory]
        [MemberData(nameof(ItemKeys))]
        public void LinkCanNotUseItemsWhileHeIsHeld(Keys key)
        {
            using TestGame game = CaughtByAWallmaster();
            int soundsBefore = game.Sounds.SoundsPlayed.Count();

            game.Press(key);

            Assert.Empty(game.Flying());
            Assert.Equal(soundsBefore, game.Sounds.SoundsPlayed.Count());
        }

        // Back just inside the entrance's bottom door, and free to walk again
        [Fact]
        public void TheWallmasterTakesLinkBackToTheEntranceAndLetsGo()
        {
            using TestGame game = CaughtByAWallmaster();

            game.StepUntil(() => game.Room.Name == "Room01_Entrance", AFewSeconds);

            Assert.Equal(RoomLayout.EntryPosition(Direction.Down), game.Link.Position);
            Assert.Equal("Standing", game.LinkState);
            Assert.Equal("Walking", game.Hold(Keys.W).Step().LinkState);
        }

        [Fact]
        public void LeavingTheRoomFreesLink()
        {
            using TestGame game = CaughtByAWallmaster();

            game.Press(Keys.P);

            Assert.NotEqual(SpecRoom.DefaultName, game.Room.Name);
            Assert.Equal("Standing", game.LinkState);
        }

        // Only the testing key: nothing else can reach him while he is held
        [Fact]
        public void TheHurtKeyStillHurtsLinkWhileHeIsHeld()
        {
            using TestGame game = CaughtByAWallmaster();

            game.Press(Keys.E);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.Equal("Held", game.LinkState);
        }

        private static TestGame CaughtByAWallmaster()
        {
            TestGame game = PlayerKit.InClosedRoomWithKit(Wallmaster);
            try
            {
                return game.StepUntil(() => game.LinkState == "Held", AFewSeconds);
            }
            catch
            {
                game.Dispose();
                throw;
            }
        }
    }
}
