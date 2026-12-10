using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework;
using Rooms;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Enemies
{
    // Gels and Zols move in hops with rests between, each hop a random way. A Gel darts exactly one tile, fast, rests a
    // moment and shakes its picture while it waits; a Zol creeps a pixel a frame for a second and rests longer
    public sealed class HopperSpecs
    {
        private const float Column = 6;
        private const float Row = 3;

        // Ten seconds of watching, at 60 frames a second
        private const int WatchFrames = 600;

        // A Gel's hop: 4 pixels a frame for 16 frames, a tile. Its rests: 0.05 to 0.4 seconds
        private const float GelSpeed = 4; // pixels per frame
        private const int GelHopFrames = RoomLayout.TileSize / (int)GelSpeed;
        private const int GelShortestRest = 3; // frames
        private const int GelLongestRest = 24; // frames

        // A Zol's hop: a pixel a frame for a second. Its rests: 0.75 to 1.5 seconds
        private const float ZolSpeed = 1; // pixels per frame
        private const int ZolHopFrames = 60;
        private const int ZolShortestRest = 45; // frames
        private const int ZolLongestRest = 90; // frames

        // A Gel's picture is drawn 3 sheet pixels in from its tile's corner, so its blob is in the middle of the
        // tile; while it rests it shifts one sheet pixel right every other pair of frames
        private static readonly Vector2 BlobInMiddle = new(12, 12); // pixels
        private static readonly Vector2 Shake = new(4, 0); // pixels

        [Fact]
        public void AGelHopsExactlyOneTileAtATimeFourPixelsAFrame()
        {
            Vector2[] track = Watch("Gel");

            Assert.All(Hops(track), hop => Assert.Equal(GelHopFrames, hop.Frames));
            Assert.All(EnemiesTracks.Moves(track), move => Assert.True(IsStill(move) || IsStraight(move, GelSpeed)));
        }

        [Fact]
        public void AGelRestsForBetweenAtwentiethAndTwoFifthsOfASecond()
        {
            (bool Moving, int Frames)[] rests = [.. EnemiesTracks.WholeRuns(Watch("Gel")).Where(run => !run.Moving)];

            Assert.NotEmpty(rests);
            Assert.All(rests, rest => Assert.InRange(rest.Frames, GelShortestRest, GelLongestRest));
        }

        [Fact]
        public void AZolCreepsAPixelAFrameForASecondAtATime()
        {
            Vector2[] track = Watch("Zol");

            Assert.All(Hops(track), hop => Assert.Equal(ZolHopFrames, hop.Frames));
            Assert.All(EnemiesTracks.Moves(track), move => Assert.True(IsStill(move) || IsStraight(move, ZolSpeed)));
        }

        [Fact]
        public void AZolRestsForBetweenThreeQuartersAndOneAndAHalfSeconds()
        {
            (bool Moving, int Frames)[] rests = [.. EnemiesTracks.WholeRuns(Watch("Zol")).Where(run => !run.Moving)];

            Assert.NotEmpty(rests);
            Assert.All(rests, rest => Assert.InRange(rest.Frames, ZolShortestRest, ZolLongestRest));
        }

        // Frame by frame through its rests: in the middle on the first, shifted on the second and third, back on the
        // fourth and fifth, and so on; and on the last, as it gets ready to hop, back in the middle
        [Fact]
        public void AGelsPictureShakesFromSideToSideWhileItRestsButItsHitboxStaysPut()
        {
            using TestGame game = EnemiesArena.Alone("Gel", Column, Row).PutLinkOutOfReach();
            IEnemy gel = game.TheEnemy();
            (Vector2 At, Rectangle Box, Vector2 Picture)[] frames = game.Record(WatchFrames,
                () => (EnemiesProbe.PositionOf(gel), EnemiesProbe.HitboxOf(gel), EnemiesProbe.PictureOffsetOf(gel)));
            bool Resting(int frame) => frames[frame].At == frames[frame - 1].At;

            int framesRested = 0;
            for (int frame = 1; frame < WatchFrames; frame++)
            {
                framesRested = Resting(frame) ? framesRested + 1 : 0;
                bool shaken = Resting(frame) && Resting(frame + 1) && IsShaken(framesRested);

                Assert.Equal(BlobInMiddle + (shaken ? Shake : Vector2.Zero), frames[frame].Picture);
                Assert.True(!Resting(frame) || frames[frame].Box == frames[frame - 1].Box);
            }
        }

        [Fact]
        public void AZolsPictureNeverShakes()
        {
            using TestGame game = EnemiesArena.Alone("Zol", Column, Row).PutLinkOutOfReach();
            IEnemy zol = game.TheEnemy();

            Vector2[] pictures = game.Record(WatchFrames, () => EnemiesProbe.PictureOffsetOf(zol));

            Assert.All(pictures, picture => Assert.Equal(Vector2.Zero, picture));
        }

        // Shaken on its second and third frames of rest, sixth and seventh, and so on (but not on its last)
        private static bool IsShaken(int framesRested) => framesRested / 2 % 2 == 1;

        private static Vector2[] Watch(string kind)
        {
            using TestGame game = EnemiesArena.Alone(kind, Column, Row).PutLinkOutOfReach();
            return game.Track(game.TheEnemy(), WatchFrames);
        }

        private static (bool Moving, int Frames)[] Hops(Vector2[] track) =>
            [.. EnemiesTracks.WholeRuns(track).Where(run => run.Moving)];

        private static bool IsStill(Vector2 move) => move == Vector2.Zero;

        private static bool IsStraight(Vector2 move, float speed) =>
            (move.X == 0 && System.Math.Abs(move.Y) == speed) || (move.Y == 0 && System.Math.Abs(move.X) == speed);
    }
}
