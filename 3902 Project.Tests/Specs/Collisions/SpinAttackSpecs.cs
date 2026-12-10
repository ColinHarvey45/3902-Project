using System;
using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // The spin attack's hitbox: 40 x 40 sheet pixels round Link's middle, for 0.4 seconds, hurting each enemy in it by
    // 2 and knocking it a tile away from him. Link charges his sword in the entrance and lets go of it in a room of
    // Goriyas once they have appeared, so they are exactly where the room file puts them when the spin starts
    public sealed class SpinAttackSpecs
    {
        private const string Room = "SpecSpin";
        private const float LinkColumn = 5.5f;
        private const float LinkRow = 3;
        private const int GoriyaHealth = 3;
        private const int SpinDamage = 2;
        private const int SpinFrames = 24; // 0.4 seconds
        private const int HitboxSize = 160; // pixels
        private const int Knockback = 64; // pixels: a tile
        private const int KnockbackFrames = 8; // at 8 pixels a frame
        private const int Wandered = 1; // pixels: a Goriya walks a pixel in the frame the spin starts

        // Where a Goriya is, in tiles from Link's: all round him
        public static TheoryData<int, int> AllRound { get; } = new()
        {
            { -1, -1 }, { 0, -1 }, { 1, -1 }, { -1, 0 }, { 1, 0 }, { -1, 1 }, { 0, 1 }, { 1, 1 }
        };

        // Everything round Link is hurt, and knocked a tile straight back along whichever way it mostly is from him
        // (for one at a corner, that depends on the pixel it has just walked)
        [Theory]
        [MemberData(nameof(AllRound))]
        public void TheSpinHurtsAnEnemyAllRoundLinkAndKnocksItAway(int across, int down)
        {
            using TestGame game = SpinAmong(Goriya(across, down));
            CollisionsEnemy goriya = CollisionsEnemy.At(game, 0);
            Rectangle start = goriya.Box;

            game.LetGoOfSword().Step(KnockbackFrames);

            Vector2 moved = (goriya.Box.Location - start.Location).ToVector2();
            Assert.Equal(GoriyaHealth - SpinDamage, goriya.HitPoints);
            Assert.InRange(moved.Length(), Knockback - Wandered, Knockback + Wandered);
            Assert.InRange(Math.Min(Math.Abs(moved.X), Math.Abs(moved.Y)), 0, Wandered);
            Assert.True(Vector2.Dot(moved, new Vector2(across, down)) > 0);
        }

        // Two tiles away is out of reach (Link faces up, so the wave flies off the other way)
        [Fact]
        public void AnEnemyTwoTilesAwayIsOutOfReach()
        {
            using TestGame game = SpinAmong(Goriya(2, 0), Goriya(0, 2));

            game.LetGoOfSword().Step(SpinFrames);

            Assert.All(CollisionsEnemy.All(game), goriya => Assert.Equal(GoriyaHealth, goriya.HitPoints));
        }

        [Fact]
        public void TheSpinHitboxIsFortySheetPixelsSquareRoundLinksMiddle()
        {
            using TestGame game = SpinAmong();
            Point middle = game.LinkHitbox().Center;

            game.LetGoOfSword();

            Rectangle spin = CollisionsFlight.Newest(game, "SpinSwing").FirstBox;
            Assert.Equal(new Rectangle(middle.X - HitboxSize / 2, middle.Y - HitboxSize / 2, HitboxSize, HitboxSize), spin);
        }

        // Each enemy is hit once, as it then flashes for longer than the spin lasts, and only one is hit each frame:
        // the next one in the room's order is hit on the frame after
        [Fact]
        public void TheSpinHitsOneEnemyAFrameAndEachOnlyOnce()
        {
            using TestGame game = SpinAmong(Goriya(-1, 0), Goriya(1, 0));
            CollisionsEnemy left = CollisionsEnemy.At(game, 0);
            CollisionsEnemy right = CollisionsEnemy.At(game, 1);

            game.LetGoOfSword();
            Assert.Equal(GoriyaHealth - SpinDamage, left.HitPoints);
            Assert.Equal(GoriyaHealth, right.HitPoints);

            game.Step(SpinFrames);
            Assert.Equal(GoriyaHealth - SpinDamage, left.HitPoints);
            Assert.Equal(GoriyaHealth - SpinDamage, right.HitPoints);
            Assert.Equal(2, game.Sounds.CountPlayed(Sound.EnemyHit));
        }

        // The spin lasts 0.4 seconds; the frame after its hitbox has gone, Link stands again
        [Fact]
        public void TheSpinLastsFourTenthsOfASecond()
        {
            using TestGame game = SpinAmong();
            game.LetGoOfSword();
            CollisionsFlight spin = CollisionsFlight.Newest(game, "SpinSwing");

            spin.FollowUntilGone(SpinFrames + 1);
            Assert.Equal(spin.StartFrame + SpinFrames - 1, spin.GoneOnFrame);
            Assert.Equal("Spinning", game.LinkState);

            game.Step();
            Assert.Equal("Standing", game.LinkState);
        }

        // Later the hitbox will follow Link if he is knocked back mid-spin; for now it stays where the spin started
        [Fact]
        [Trait("WillChange", "SpinFollowsLink")]
        public void TheSpinHitboxStaysWhereTheSpinStartedIfLinkIsKnockedBack()
        {
            using TestGame game = SpinAmong();
            game.LetGoOfSword();
            CollisionsFlight spin = CollisionsFlight.Newest(game, "SpinSwing");

            game.Press(Keys.E);

            Assert.True(spin.IsFlying);
            Assert.Equal(spin.FirstBox, spin.LastBox);
            Assert.NotEqual(spin.LastBox.Center, game.LinkHitbox().Center);
        }

        private static string Goriya(int across, int down)
        {
            return RoomBuilder.Line("Enemy", "Goriya", LinkColumn + across, LinkRow + down);
        }

        // Link, his sword charged, in the middle of a room of these enemies, facing up, once they have appeared
        private static TestGame SpinAmong(params string[] enemies)
        {
            TestGame game = TestGame.WithRooms(TestGame.DefaultSeed, new SpecRoom(Room, [.. CollisionsRooms.WalledIn, .. enemies]));
            game.ChargeSword().JumpTo(Room).PutLinkAt(LinkColumn, LinkRow).Face(Direction.Up).WaitForRoomToAppear();
            return game;
        }
    }
}
