using System.Linq;
using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Collisions
{
    // The order the collisions are sorted out in each frame matters: Link's weapons hit enemies first, and anything
    // they kill is gone before it can touch him; and a weapon that isn't a blast hits one enemy a frame
    public sealed class CombatOrderSpecs
    {
        private const int StartingHearts = 3;
        private const int MostFrames = 300;

        // A Stalfos on the tile to the right of Link's: it overlaps him by half a tile, and his sword reaches it
        private static readonly string[] StalfosOverlappingLink = [.. CollisionsRooms.WalledIn, "Enemy,Stalfos,6,3"];
        private const float LinkColumn = 5.5f;
        private const float Row = 3;

        // Two Stalfos, one a quarter of a tile below the other, both in reach of Link's sword from (5, 3)
        private static readonly string[] TwoStalfos =
            [.. CollisionsRooms.WalledIn, "Enemy,Stalfos,6,3", "Enemy,Stalfos,6,3.25"];

        [Fact]
        public void AnEnemyTheSwordKillsCantHurtLinkInTheSameFrame()
        {
            using TestGame game = TestGame.InRoom(StalfosOverlappingLink);
            game.PutLinkAt(LinkColumn, Row).Face(Direction.Right);

            game.Hold(Keys.Z).Step();

            Assert.True(game.Room.IsCleared);
            Assert.Equal(StartingHearts, game.Link.Health);
            Assert.False(game.Sounds.Played(Sound.LinkHurt));
        }

        // The same Stalfos, left alone, hurts him
        [Fact]
        public void AnEnemyTheSwordMissesHurtsLink()
        {
            using TestGame game = TestGame.InRoom(StalfosOverlappingLink);
            game.PutLinkAt(LinkColumn, Row).Face(Direction.Left);

            game.Hold(Keys.Z).Step();

            Assert.False(game.Room.IsCleared);
            Assert.Equal(StartingHearts - 1, game.Link.Health);
        }

        // The sword hits the first enemy it touches in the room's order, and the next one on the frame after
        [Fact]
        public void TheSwordHitsOneEnemyAFrame()
        {
            using TestGame game = TestGame.InRoom(TwoStalfos);
            CollisionsEnemy[] stalfos = [.. CollisionsEnemy.All(game)];
            game.PutLinkAt(5, Row).Face(Direction.Right);

            game.Hold(Keys.Z).Step();
            Assert.False(stalfos[0].IsInRoom);
            Assert.True(stalfos[1].IsInRoom);

            game.Step();
            Assert.False(stalfos[1].IsInRoom);
            Assert.Equal(1, game.SoundsInFrame(game.Frame).Count(sound => sound == Sound.EnemyDie));
        }

        // It is gone in the frame it hurts the enemy, and never hits anything else
        [Fact]
        [Trait("WillChange", "NesItemRules")]
        public void AnArrowThatHitsAnEnemyIsUsedUpThatFrame()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Enemy,Aquamentus,5,2.5"]);
            CollisionsEnemy aquamentus = CollisionsEnemy.At(game, 0);
            game.GiveBow().PutLinkAt(0, Row).Face(Direction.Right).Press(Keys.D1);
            CollisionsFlight arrow = CollisionsFlight.Newest(game, "Arrow");

            game.StepUntil(() => !arrow.IsFlying, MostFrames);

            Assert.True(aquamentus.IsFlashing);
            Assert.Contains(Sound.BossHit, game.SoundsInFrame(arrow.GoneOnFrame.Value));
        }
    }
}
