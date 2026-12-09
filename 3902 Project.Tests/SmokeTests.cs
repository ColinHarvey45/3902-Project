using CSE_3902_Project;
using GameStates;
using Input;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

// The game's singletons and its random numbers are shared, so tests must run one at a time
[assembly: Parallelization(Mode = ParallelMode.None)]

namespace Tests
{
    // Spike: the whole game runs headless (no window, textures or sound card), seeded, for ten seconds
    public sealed class SmokeTests
    {
        private static readonly Rectangle Window = new(0, 0, 1024, 928);
        private static readonly System.TimeSpan Frame = System.TimeSpan.FromTicks(166667);

        [Fact]
        public void EveryRoomLoadsAndTheGameRunsForTenSeconds()
        {
            GameRandom.Reseed(1);
            InputSource.ReadKeyboard = () => default(KeyboardState);
            InputSource.ReadMouse = () => default(MouseState);

            GameStateMachine game = new(Window, new NothingCommand());
            game.Reset();

            System.TimeSpan total = System.TimeSpan.Zero;
            for (int i = 0; i < 600; i++)
            {
                total += Frame;
                game.Update(new GameTime(total, Frame));
            }

            Assert.Equal(20, game.Rooms.AllRooms.Count);
            Assert.Equal("Room01_Entrance", game.Rooms.CurrentRoom.Name);
            Assert.Equal(3, game.Link.Health);
        }

        private sealed class NothingCommand : ICommand
        {
            public void Execute()
            {
            }
        }
    }
}
