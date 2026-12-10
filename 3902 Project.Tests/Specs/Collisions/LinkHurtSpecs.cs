using System;
using Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // An enemy touching Link hurts him: a heart, the hurt sound, and a knock 4 pixels back the opposite way to how he
    // faces. He then flashes for a second, during which nothing hurts him. A Wallmaster catches him instead
    public sealed class LinkHurtSpecs
    {
        private const int StartingHearts = 3;
        private const int Knockback = 4; // pixels
        private const int FlashFrames = 60; // a second
        private const int MostFrames = 600;

        // A Stalfos on the tile to the right of Link's, which overlaps his by half a tile
        private static readonly string[] StalfosBesideLink = [.. CollisionsRooms.WalledIn, "Enemy,Stalfos,6,3"];
        private const float LinkColumn = 5.5f;
        private const float Row = 3;

        public static TheoryData<string> Ways { get; } = new() { "Up", "Down", "Left", "Right" };

        [Fact]
        public void TouchingAnEnemyHurtsLink()
        {
            using TestGame game = TestGame.InRoom(StalfosBesideLink);
            game.PutLinkAt(LinkColumn, Row);

            game.Step();

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.Equal("Damaged", game.LinkHealthLabel());
            Assert.Contains(Sound.LinkHurt, game.SoundsInFrame(game.Frame));
        }

        [Theory]
        [MemberData(nameof(Ways))]
        public void AHitKnocksLinkBackTheOppositeWayToHowHeFaces(string way)
        {
            Direction facing = Enum.Parse<Direction>(way);
            using TestGame game = TestGame.InRoom(StalfosBesideLink);
            Vector2 start = game.PutLinkAt(LinkColumn, Row).Face(facing).Link.Position;

            game.Step();

            Assert.Equal(start - facing.ToVector() * Knockback, game.Link.Position);
        }

        // Kept on the Stalfos every frame, he is hurt on the first, then not again until he has stopped flashing
        [Fact]
        public void LinkCantBeHurtAgainForASecond()
        {
            using TestGame game = TestGame.InRoom(StalfosBesideLink);
            CollisionsEnemy stalfos = CollisionsEnemy.At(game, 0);
            int[] hearts = new int[FlashFrames + 2];

            for (int frame = 1; frame < hearts.Length; frame++)
            {
                game.PutLinkHitboxAt(stalfos.Box.Location).Step();
                hearts[frame] = game.Link.Health;
            }

            Assert.Equal(StartingHearts - 1, hearts[1]);
            Assert.Equal(StartingHearts - 1, hearts[FlashFrames]);
            Assert.Equal(StartingHearts - 2, hearts[FlashFrames + 1]);
        }

        // Blade Traps can't be hurt, but they hurt Link like any other enemy
        [Fact]
        public void ABladeTrapShootingIntoLinkHurtsHim()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Enemy,BladeTrap,0,3"]);
            CollisionsEnemy trap = CollisionsEnemy.At(game, 0);
            game.PutLinkAt(5, Row);

            game.StepUntil(() => game.Link.Health < StartingHearts, MostFrames);

            Assert.True(trap.Box.Intersects(game.LinkHitbox()));
        }

        // As in the NES, a Wallmaster doesn't hurt Link: it catches him, and he can't do anything while it holds him
        [Fact]
        public void AWallmasterCatchesLinkInsteadOfHurtingHim()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Enemy,Wallmaster,0,0"]);
            CollisionsEnemy wallmaster = CollisionsEnemy.At(game, 0);
            game.PutLinkAt(0, Row);

            game.StepUntil(() => wallmaster.IsHoldingLink, MostFrames);

            Assert.Equal(StartingHearts, game.Link.Health);
            Assert.Equal("Held", game.LinkState);
            Assert.False(game.Sounds.Played(Sound.LinkHurt));
        }

        // A Goriya's boomerang hurts Link like a touch, and turns back to the Goriya, which catches it
        [Fact]
        public void AGoriyasBoomerangHurtsLinkAndFliesBackToIt()
        {
            const int FramesOut = 20;
            const float CatchDistance = 8; // pixels
            const float MostPixelsAFrame = 5;
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Enemy,Goriya,5.5,3"]);
            CollisionsEnemy goriya = CollisionsEnemy.At(game, 0);
            game.PutLinkAt(0, 0).StepUntil(() => game.CountFlying("Boomerang") > 0, MostFrames);
            CollisionsFlight boomerang = CollisionsFlight.Newest(game, "Boomerang");

            game.Step(FramesOut).PutLinkHitboxAt(boomerang.LastBox.Location).Step();
            Assert.Equal(StartingHearts - 1, game.Link.Health);

            boomerang.FollowUntilGone(MostFrames);
            float distance = Vector2.Distance(boomerang.LastBox.Center.ToVector2(), goriya.Box.Center.ToVector2());
            Assert.InRange(distance, 0, CatchDistance + MostPixelsAFrame);
        }
    }
}
