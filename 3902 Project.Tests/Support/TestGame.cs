using System;
using System.Collections.Generic;
using System.Linq;
using Audio;
using CSE_3902_Project;
using GameStates;
using Input;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;
using Tests.Support.Probe;
using UI;

namespace Tests.Support
{
    // The whole game, run headless (no window, pictures or sound) and seeded, one frame at a time, with a fake
    // keyboard and mouse and every sound it asks for written down. Specs play it as a player would (Hold, Press,
    // and the clicks in MouseActions) and read it back through the accessors here. Always create one with `using`,
    // so the real keyboard, mouse and sound are put back afterwards. Setting up a spec: LinkSetup and Navigation
    internal sealed class TestGame : IDisposable
    {
        // Any fixed seed does; a spec that wants a different run of random choices passes its own
        public const int DefaultSeed = 1;

        // The game window as Game1 sizes it: the HUD above one room
        public static readonly Rectangle Window =
            new(0, 0, RoomLayout.Bounds.Width, Hud.Height + RoomLayout.Bounds.Height);

        private readonly SpecRoomFiles specRooms;
        private readonly QuitRecorder quit = new();
        private readonly GameClock clock = new();
        private readonly List<Action> frameWatchers = [];
        private readonly KeyboardController globalKeys;

        private TestGame(int seed, IReadOnlyList<SpecRoom> rooms)
        {
            specRooms = new SpecRoomFiles(rooms);
            try
            {
                GlobalKeys.Unmute();
                GameRandom.Reseed(seed);
                Input.Install();
                AudioManager.Instance.Listener = Sounds.Hear;

                Machine = new GameStateMachine(Window, quit);
                Machine.Reset();
                globalKeys = GlobalKeys.Create(Machine, quit);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        // The dungeon as it starts: Link just inside the entrance, playing
        public static TestGame Start(int seed = DefaultSeed) => new(seed, []);

        // The dungeon with the spec's own rooms added; Link still starts in the entrance (see Navigation.JumpTo)
        public static TestGame WithRooms(int seed, params SpecRoom[] rooms) => new(seed, rooms);

        // Link in a room made of these lines (see SpecRoom), once its enemies have appeared. He stands where he
        // starts the game, just inside the bottom doorway, unless the spec moves him (see LinkSetup.PutLinkAt)
        public static TestGame InRoom(params string[] lines) => InRoom(DefaultSeed, lines);

        public static TestGame InRoom(int seed, params string[] lines)
        {
            TestGame game = new(seed, [new SpecRoom(SpecRoom.DefaultName, lines)]);
            game.JumpTo(SpecRoom.DefaultName).WaitForRoomToAppear();
            return game;
        }

        public FakeInput Input { get; } = new();
        public SoundLog Sounds { get; } = new();
        public GameStateMachine Machine { get; }

        // How many frames have been run; the snapshots and the sound log count with it
        public int Frame { get; private set; }

        public int QuitRequests => quit.Times;
        public IPlayer Link => Machine.Link;
        public RoomManager Rooms => Machine.Rooms;
        public Room Room => Machine.Rooms.CurrentRoom;
        public Room RoomNamed(string name) => Machine.Rooms.AllRooms.Single(room => room.Name == name);

        // Everything flying in the room: Link's sword swings and weapons, and the enemies' boomerangs and fireballs
        public IReadOnlyList<IProjectile> Projectiles => PrivateReads.Projectiles(Machine.Rooms).ActiveProjectiles;

        // The game state's fixed label (see Probe/Labels), e.g. Playing, Paused or RoomTransition
        public string State => Labels.Of(Machine.Current);

        // Link's own class, for what IPlayer doesn't say: which way he faces, and what he is doing (e.g. Walking)
        public Player.Link LinkBody => (Player.Link)Machine.Link;
        public Direction Facing => LinkBody.Facing;
        public string LinkState => Labels.Of(LinkBody.State);

        public TestGame Step(int frames = 1)
        {
            for (int i = 0; i < frames; i++)
                StepOneFrame();

            return this;
        }

        // Called after every frame from now on, e.g. to take a snapshot (see Probe/RunLog)
        public void AfterEachFrame(Action watcher) => frameWatchers.Add(watcher);

        // Held from the next frame on, until released
        public TestGame Hold(params Keys[] keys)
        {
            Input.Hold(keys);
            return this;
        }

        public TestGame Release(params Keys[] keys)
        {
            Input.Release(keys);
            return this;
        }

        public TestGame ReleaseAll()
        {
            Input.ReleaseAll();
            return this;
        }

        // Two frames: the keys down for one, then up for one, so pressing the same key twice in a row counts twice
        public TestGame Press(params Keys[] keys) => Hold(keys).Step().Release(keys).Step();

        // Each key pressed in turn, e.g. a cheat code
        public TestGame Type(params Keys[] keys)
        {
            foreach (Keys key in keys)
                Press(key);

            return this;
        }

        public void Dispose()
        {
            AudioManager.Instance.Listener = null;
            FakeInput.Uninstall();
            GlobalKeys.Unmute();
            specRooms.Dispose();
        }

        private void StepOneFrame()
        {
            Frame++;
            Sounds.Frame = Frame;

            // In Game1's order: the keys that work everywhere, then the current state
            globalKeys.Update();
            Machine.Update(clock.Tick());

            foreach (Action watcher in frameWatchers)
                watcher();
        }
    }
}
