using System.Linq;
using Audio;
using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // Who a bomb's blast hurts: every enemy in it, by 4, all in the frame it goes off, and Link too if he hasn't got
    // clear of it, as the instructor asked
    public sealed class BombBlastSpecs
    {
        // Counted from the frame before it is placed: placed on the first frame, it goes off on the 60th
        private const int GoesOffOnFrame = 60;
        private const int BlastDamage = 4;
        private const int AquamentusHealth = 6;
        private const int StartingHearts = 3;

        // Two Stalfos boxed in either side of the tile the bomb goes on, at (5, 2), and a third boxed in on its own
        // further along, out of the blast. Link puts the bomb down from the gap below
        private static readonly string[] ThreeStalfos =
        [
            .. CollisionsRooms.WalledIn,
            "Floor,............",
            "Floor,....QQQ.Q...",
            "Floor,...Q...Q.Q..",
            "Floor,....Q.Q.Q...",
            "Floor,............",
            "Floor,............",
            "Floor,............",
            "Enemy,Stalfos,4,2", "Enemy,Stalfos,6,2", "Enemy,Stalfos,8,2"
        ];

        // How many frames Link walks away (left) after putting a bomb down on his right, and whether it hurts him:
        // his hitbox has to be 24 pixels further left to be clear of the blast, which at 3 pixels a frame takes 8
        public static TheoryData<int, bool> WalkingAway { get; } = new() { { 0, true }, { 7, true }, { 8, false } };

        [Fact]
        public void TheBlastKillsEveryEnemyInItAtOnce()
        {
            using TestGame game = TestGame.InRoom(ThreeStalfos);
            CollisionsEnemy[] stalfos = [.. CollisionsEnemy.All(game)];
            int before = game.Frame;
            game.GiveBombs(1).PutLinkAt(5, 3).Face(Direction.Up).Hold(Keys.D3).Step().Release(Keys.D3);

            game.Step(GoesOffOnFrame - 1);

            Assert.False(stalfos[0].IsInRoom);
            Assert.False(stalfos[1].IsInRoom);
            Assert.True(stalfos[2].IsInRoom);
            Assert.Equal(2, game.SoundsInFrame(before + GoesOffOnFrame).Count(sound => sound == Sound.EnemyDie));
        }

        [Fact]
        public void TheBlastTakesFourHealthOffAquamentus()
        {
            using TestGame game = TestGame.InRoom([.. CollisionsRooms.WalledIn, "Enemy,Aquamentus,5,0.5"]);
            CollisionsEnemy aquamentus = CollisionsEnemy.At(game, 0);
            int before = game.Frame;
            game.GiveBombs(1).PutLinkAt(5, 3).Face(Direction.Up).Hold(Keys.D3).Step().Release(Keys.D3);

            game.Step(GoesOffOnFrame - 1);

            Assert.Equal(AquamentusHealth - BlastDamage, aquamentus.HitPoints);
            Assert.Contains(Sound.BossHit, game.SoundsInFrame(before + GoesOffOnFrame));
        }

        [Theory]
        [MemberData(nameof(WalkingAway))]
        public void LinksOwnBombHurtsHimUnlessHeHasGotClearOfIt(int framesWalkingAway, bool hurt)
        {
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            game.GiveBombs(1).PutLinkAt(5.5f, 3).Face(Direction.Right).Hold(Keys.D3).Step().Release(Keys.D3);

            game.Hold(Keys.Left).Step(framesWalkingAway).Release(Keys.Left).Step(GoesOffOnFrame);

            Assert.Equal(hurt ? StartingHearts - 1 : StartingHearts, game.Link.Health);
            Assert.Equal(hurt, game.Sounds.Played(Sound.LinkHurt));
        }

        // He flashes after the first frame of it, so the rest of the blast can't hurt him again
        [Fact]
        public void TheBlastHurtsLinkOnlyOnce()
        {
            const int BlastFrames = 18;
            using TestGame game = TestGame.InRoom(CollisionsRooms.WalledIn);
            int before = game.Frame;
            game.GiveBombs(1).PutLinkAt(5.5f, 3).Face(Direction.Right).Hold(Keys.D3).Step().Release(Keys.D3);

            game.Step(GoesOffOnFrame + BlastFrames);

            Assert.Equal(StartingHearts - 1, game.Link.Health);
            Assert.Contains(Sound.LinkHurt, game.SoundsInFrame(before + GoesOffOnFrame));
            Assert.Equal(1, game.Sounds.CountPlayed(Sound.LinkHurt));
        }
    }
}
