using CSE_3902_Project;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // Being hurt only makes Link flash: he goes on walking, and can swing his sword, while he flashes. An enemy that
    // touches him knocks him back the opposite way to how he faces, not away from the enemy
    public sealed class HurtWhileActingSpecs
    {
        private const int StartingHearts = 3;
        private const int Knockback = 4; // pixels

        private const float MiddleColumn = 5;
        private const float MiddleRow = 3;
        private const int WalkFrames = 10;

        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };

        [Fact]
        public void LinkCanWalkWhileHeFlashes()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Vector2 start = game.PutLinkAt(MiddleColumn, MiddleRow).Link.Position;

            game.Press(Keys.E).Hold(Keys.D).Step(WalkFrames);

            Vector2 knockedBack = -Unit(Direction.Down) * Knockback;
            Vector2 walked = Unit(Direction.Right) * GameSettings.LinkWalkSpeed * WalkFrames;
            Assert.Equal(start + knockedBack + walked, game.Link.Position);
            Assert.Equal("Damaged", game.LinkHealth());
        }

        [Fact]
        public void LinkCanSwingHisSwordWhileHeFlashes()
        {
            using TestGame game = PlayerKit.InClosedRoom();

            game.Press(Keys.E).Press(Keys.Z);

            Assert.Equal("Attacking", game.LinkState);
            Assert.Equal("Damaged", game.LinkHealth());
        }

        // Knocked back as the frame begins, then he takes his step: 4 back and 3 on
        [Fact]
        public void AHitWhileWalkingKnocksLinkBackAndHeWalksOn()
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Vector2 start = game.PutLinkAt(MiddleColumn, MiddleRow).Link.Position;

            game.Hold(Keys.D).Step(WalkFrames - 1).Hold(Keys.E).Step();

            float along = GameSettings.LinkWalkSpeed * WalkFrames - Knockback;
            Assert.Equal(start + Unit(Direction.Right) * along, game.Link.Position);
            Assert.Equal("Walking", game.LinkState);
        }

        // A Stalfos appearing right on top of him, half a tile behind his back
        [Theory]
        [MemberData(nameof(Ways))]
        public void AnEnemyBehindLinkKnocksHimBackwardsIntoIt(string facing)
        {
            const float HalfATile = 0.5f;
            Vector2 behind = new Vector2(MiddleColumn, MiddleRow) - Unit(Way(facing)) * HalfATile;
            SpecRoom room = new(SpecRoom.DefaultName, [RoomBuilder.Line("Enemy", "Stalfos", behind.X, behind.Y)]);
            using TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, room).JumpTo(SpecRoom.DefaultName);
            Vector2 start = game.PutLinkAt(MiddleColumn, MiddleRow).Face(Way(facing)).Link.Position;

            game.WaitForRoomToAppear();

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.Equal(start - Unit(Way(facing)) * Knockback, game.Link.Position);
        }
    }
}
