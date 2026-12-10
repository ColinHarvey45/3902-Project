using Microsoft.Xna.Framework.Input;
using Player;
using Tests.Support;
using Xunit;

namespace Tests.Specs.Projectiles
{
    // The Old Man's fires stay calm until Link attacks him, with any weapon; then they shoot at him. Coming back into
    // the room, he finds them calm again
    public sealed class OldManFireSpecs
    {
        private const int ThreeSeconds = 180; // frames
        private const int MostFrames = 300;
        private const int StartingHearts = 3;
        private const int GoesOffOnFrame = 60; // a bomb placed on the first frame

        // Counted from the frame before the swing: it reaches him on the first frame, and the fires shoot on the next
        private const int FiresShootOnFrame = 2;

        // One fire in the middle of the floor and the Old Man below it, where Link (just inside the bottom door, where
        // he starts) can reach him with his sword
        private static readonly string[] OneFire =
            [.. CollisionsRooms.WalledIn, "Block,FireBlock,5.5,3", "Npc,OldMan,5.5,5"];

        // The Old Man between two fires, as in his room
        private static readonly string[] TwoFires =
            [.. CollisionsRooms.WalledIn, "Block,FireBlock,2.5,2", "Npc,OldMan,5.5,2", "Block,FireBlock,8.5,2"];

        // The key, and what it fires
        public static TheoryData<Keys, string> Weapons { get; } = new() { { Keys.D1, "Arrow" }, { Keys.D2, "Boomerang" } };

        [Fact]
        public void TheFiresDontShootUntilTheOldManIsAttacked()
        {
            using TestGame game = TestGame.InRoom(TwoFires);
            game.PutLinkAt(5.5f, 3.5f).Face(Direction.Up);

            game.Step(ThreeSeconds);

            Assert.Equal(0, game.CountFlying("Fireball"));
        }

        [Fact]
        public void HittingTheOldManWithTheSwordMakesBothFiresShootAtOnce()
        {
            using TestGame game = TestGame.InRoom(TwoFires);
            CollisionsLaunches fireballs = CollisionsLaunches.Watch(game, "Fireball");
            int before = game.Frame;

            game.PutLinkAt(5.5f, 3.5f).Face(Direction.Up).Press(Keys.Z);

            int[] bothAtOnce = [before + FiresShootOnFrame, before + FiresShootOnFrame];
            Assert.Equal(bothAtOnce, fireballs.Frames);
        }

        // Any of his weapons will do, arrows and the boomerang included, which fly on past the Old Man
        [Theory]
        [MemberData(nameof(Weapons))]
        [Trait("WillChange", "NesItemRules")]
        public void AnArrowOrTheBoomerangSetsTheFiresOffToo(Keys weapon, string label)
        {
            using TestGame game = TestGame.InRoom(OneFire);
            game.GiveBow().GiveBoomerang().Face(Direction.Up).Press(weapon);

            game.StepUntil(() => game.CountFlying("Fireball") > 0, MostFrames);

            Assert.Equal(1, game.CountFlying(label));
        }

        [Fact]
        public void ABombGoingOffNextToTheOldManSetsTheFiresOffToo()
        {
            using TestGame game = TestGame.InRoom(OneFire);
            CollisionsLaunches fireballs = CollisionsLaunches.Watch(game, "Fireball");
            int before = game.Frame;

            game.GiveBombs(1).PutLinkAt(4.5f, 6).Face(Direction.Up).Press(Keys.D3).Step(GoesOffOnFrame);

            Assert.Equal(before + GoesOffOnFrame + 1, fireballs.Frames[0]);
        }

        // As in the NES, coming back into the room after attacking the Old Man, Link finds the fires calm again
        [Fact]
        public void TheFiresAreCalmAgainWhenLinkComesBack()
        {
            using TestGame game = TestGame.InRoom(OneFire);
            game.Face(Direction.Up).Press(Keys.Z);

            game.JumpTo("Room01_Entrance").JumpTo(SpecRoom.DefaultName).WaitForRoomToAppear();
            game.PutLinkAt(0, 0).Step(ThreeSeconds);

            Assert.Equal(0, game.CountFlying("Fireball"));
            Assert.Equal(StartingHearts, game.Link.Health);
        }
    }
}
