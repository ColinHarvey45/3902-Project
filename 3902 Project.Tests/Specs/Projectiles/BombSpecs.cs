using System;
using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // A bomb goes on the floor tile in front of Link, burns for a second and goes off: a blast two tiles square for
    // three tenths of a second. Each one uses up one of his bombs
    public sealed class BombSpecs
    {
        private const float Column = 5.5f;
        private const float Row = 3;

        // Counted from the frame before it is placed: placed on the first frame, it goes off on the 60th (a second)
        // and is gone 18 frames later
        private const int GoesOffOnFrame = 60;
        private const int GoneOnFrame = 78;
        private const int MostFrames = 300;

        // The blast is two tiles square; it is centred this far below the middle of the tile the bomb is on, as
        // the bomb sits a little way down its tile
        private const int BlastSize = 128; // pixels
        private const int BlastBelowTheMiddle = 4; // pixels

        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };

        [Theory]
        [MemberData(nameof(Ways))]
        public void TheBlastIsTwoTilesSquareRoundTheTileInFrontOfLink(string way)
        {
            Direction direction = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            game.GiveBombs(1).PutLinkAt(Column, Row).Face(direction).Press(Keys.D3);

            CollisionsFlight bomb = CollisionsFlight.Newest(game, "Bomb");
            game.StepUntil(() => bomb.HasHitbox, MostFrames);

            Vector2 inFront = new Vector2(Column, Row) + direction.ToVector();
            Point middle = CollisionsProbe.Tile(inFront.X, inFront.Y).Center + new Point(0, BlastBelowTheMiddle);
            Assert.Equal(new Rectangle(middle.X - BlastSize / 2, middle.Y - BlastSize / 2, BlastSize, BlastSize), bomb.LastBox);
        }

        [Fact]
        public void ItHasNoHitboxUntilItGoesOffASecondLaterWithABang()
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            int before = game.Frame;
            game.GiveBombs(1).PutLinkAt(Column, Row).Face(Direction.Up).Hold(Keys.D3).Step();

            CollisionsFlight bomb = CollisionsFlight.Newest(game, "Bomb").FollowUntilGone(MostFrames);

            Assert.Equal(before + GoesOffOnFrame, bomb.FirstFrameWithHitbox);
            Assert.Equal(before + GoneOnFrame, bomb.GoneOnFrame);
            Assert.Contains(Sound.BombDrop, game.SoundsInFrame(before + 1));
            Assert.Contains(Sound.BombBlow, game.SoundsInFrame(before + GoesOffOnFrame));
            Assert.Equal(1, game.Sounds.CountPlayed(Sound.BombBlow));
        }

        [Fact]
        public void EachBombUsesOneUpAndSeveralCanBeOutAtOnce()
        {
            const int Bombs = 2;
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            game.GiveBombs(Bombs).PutLinkAt(Column, Row).Face(Direction.Up);

            game.Press(Keys.D3);
            Assert.Equal(Bombs - 1, game.Link.Inventory.Bombs);

            game.Face(Direction.Down).Press(Keys.D3);
            Assert.Equal(0, game.Link.Inventory.Bombs);
            Assert.Equal(Bombs, game.CountFlying("Bomb"));
            Assert.Equal(Bombs, game.Sounds.CountPlayed(Sound.BombDrop));
        }

        [Fact]
        public void WithNoBombsLeftNothingIsPlaced()
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            game.PutLinkAt(Column, Row).Face(Direction.Up);

            game.Press(Keys.D3);

            Assert.Equal(0, game.CountFlying("Bomb"));
            Assert.False(game.Sounds.Played(Sound.BombDrop));
        }

        // A bomb doesn't block anything, and nothing stops it, not even the wall it is put down against
        [Fact]
        public void ABombPutDownAgainstAWallStillGoesOff()
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            int before = game.Frame;
            game.GiveBombs(1).PutLinkAt(2, 0).Face(Direction.Up).Press(Keys.D3);

            CollisionsFlight bomb = CollisionsFlight.Newest(game, "Bomb").FollowUntilGone(MostFrames);

            Assert.Equal(before + GoesOffOnFrame, bomb.FirstFrameWithHitbox);
            Assert.Equal(before + GoneOnFrame, bomb.GoneOnFrame);
        }
    }
}
