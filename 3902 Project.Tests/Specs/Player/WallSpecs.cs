using Microsoft.Xna.Framework;
using Player;
using Rooms;
using Tests.Support;
using Xunit;
using static Tests.Support.PlayerDirections;

namespace Tests.Specs.Player
{
    // Link can't walk into the walls: he keeps walking on the spot with the edge of his hitbox against the wall's face,
    // which is the edge of the floor. His picture overlaps the wall a little, as his hitbox is 8 pixels in from it
    public sealed class WallSpecs
    {
        // Away from the door gaps, which are in the middle of each wall
        private const float NearCorner = 1;

        // Far more than it takes to cross the floor
        private const int LongWalk = 300; // frames

        [Theory]
        [InlineData("Up")]
        [InlineData("Down")]
        [InlineData("Left")]
        [InlineData("Right")]
        public void WalkingIntoAWallStopsLinkWithHisHitboxAgainstIt(string walking)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            game.PutLinkAt(NearCorner, NearCorner);

            game.Hold(MoveKey(Way(walking))).Step(LongWalk);

            Assert.Equal(0, GapToTheWall(game.LinkBox(), Way(walking)));
            Assert.Equal("Walking", game.LinkState);
        }

        // Only the way he walks: across it he stays where he started
        [Theory]
        [InlineData("Up")]
        [InlineData("Down")]
        [InlineData("Left")]
        [InlineData("Right")]
        public void AWallDoesNotSlideLinkAlongIt(string walking)
        {
            using TestGame game = PlayerKit.InClosedRoom();
            Vector2 start = game.PutLinkAt(NearCorner, NearCorner).Link.Position;

            game.Hold(MoveKey(Way(walking))).Step(LongWalk);

            Vector2 across = Across(Way(walking));
            Assert.Equal(Vector2.Dot(start, across), Vector2.Dot(game.Link.Position, across));
        }

        private static int GapToTheWall(Rectangle box, Direction wall)
        {
            Rectangle floor = RoomLayout.FloorBounds;
            return wall switch
            {
                Direction.Up => box.Top - floor.Top,
                Direction.Down => floor.Bottom - box.Bottom,
                Direction.Left => box.Left - floor.Left,
                _ => floor.Right - box.Right
            };
        }
    }
}
