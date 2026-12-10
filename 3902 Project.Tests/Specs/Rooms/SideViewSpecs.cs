using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Rooms
{
    // A room seen from the side, like the underground passage: Link walks left and right along the bricks, goes up
    // and down only on a ladder (the top of one counts as ground), and falls 4 pixels a frame when nothing is under
    // him. These use the passage's own bricks and ladders, without its Keese
    public sealed class SideViewSpecs
    {
        private const float FallSpeed = 4; // pixels per frame
        private const float WalkSpeed = 3; // pixels per frame
        private const int Frames = 10;
        private const int LongEnough = 100; // frames

        // Floor tiles, counted as in any room: the top of the open space in the middle of the passage, and the
        // bricks under it
        private const float OpenColumn = 7, OpenRow = 1, BricksRow = 4;

        // The ladder on the right: its foot, standing on the bricks, and its top tile, level with the bricks
        private const float LadderColumn = 9, LadderFootRow = 6, LadderTopRow = 4;

        // Link's feet (the bottom of his hitbox) are this far below his top-left corner
        private const float FeetBelowHisTop = 56; // pixels

        // Room 16's Tiles lines, without its Keese and bow
        private static readonly string[] Passage =
        [
            "SideView",
            "Tiles,................", "Tiles,WWWLWWWWWWWWWWWW", "Tiles,WWWLWWWWWWWWWWWW", "Tiles,WWWLWWW.......WW",
            "Tiles,WWWLWWW.......WW", "Tiles,WWWLWWW.......WW", "Tiles,WWWLWWWWWWWLWWWW", "Tiles,WW.L.......L..WW",
            "Tiles,WW.L.......L..WW", "Tiles,WWWWWWWWWWWWWWWW", "Tiles,WWWWWWWWWWWWWWWW"
        ];

        [Fact]
        public void OffALadderLinkFallsFourPixelsAFrameUntilHeLandsOnTheBricks()
        {
            using TestGame game = TestGame.InRoom(Passage);
            Vector2 start = game.PutLinkAt(OpenColumn, OpenRow).Link.Position;

            game.Step();
            Assert.Equal(start + new Vector2(0, FallSpeed), game.Link.Position);

            game.Step(LongEnough);
            Assert.Equal(StandingOn(OpenColumn, BricksRow), game.Link.Position);
        }

        [Fact]
        public void OnTheBricksLinkWalksLeftAndRightButCantGoUp()
        {
            using TestGame game = TestGame.InRoom(Passage);
            Vector2 landed = game.PutLinkAt(OpenColumn, OpenRow).Step(LongEnough).Link.Position;

            game.Hold(Keys.Up).Step(Frames).ReleaseAll();
            Assert.Equal(landed, game.Link.Position);

            game.Hold(Keys.Right).Step(Frames);
            Assert.Equal(landed + new Vector2(WalkSpeed * Frames, 0), game.Link.Position);
        }

        [Fact]
        public void OnALadderLinkClimbsUpAndStaysWhereHeStops()
        {
            using TestGame game = TestGame.InRoom(Passage);
            Vector2 foot = game.PutLinkAt(LadderColumn, LadderFootRow).Link.Position;

            game.Hold(Keys.Up).Step(Frames).ReleaseAll().Step(Frames);

            Assert.Equal(foot - new Vector2(0, WalkSpeed * Frames), game.Link.Position);
        }

        // He can't climb past the top of a ladder: he stands on it
        [Fact]
        public void AtTheTopOfALadderLinkStandsOnIt()
        {
            using TestGame game = TestGame.InRoom(Passage);
            game.PutLinkAt(LadderColumn, LadderFootRow);

            game.Hold(Keys.Up).Step(LongEnough);

            Assert.Equal(StandingOn(LadderColumn, LadderTopRow), game.Link.Position);
        }

        // Where Link is as he stands on top of the floor tile at column, row
        private static Vector2 StandingOn(float column, float row)
        {
            return RoomLayout.TilePosition(column, row) - new Vector2(0, FeetBelowHisTop);
        }
    }
}
