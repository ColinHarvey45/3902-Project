using Commands;
using Input;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Player;
using Rooms;

namespace GameStates
{
    // Link playing through the dungeon: everything moves, and his keys (and the mouse's room switching) work.
    // The game moves on to another state when he walks out through a doorway, runs out of hearts or picks up the triforce
    internal sealed class PlayingState : IGameState
    {
        private readonly GameStateMachine game;
        private readonly KeyboardController keyboard = new();
        private readonly MouseController mouse;
        private readonly CheatCodeController cheats = new();
        private readonly IController[] controllers;

        // window is where the mouse can click
        public PlayingState(GameStateMachine game, Rectangle window)
        {
            this.game = game;
            mouse = new MouseController(window);
            controllers = [keyboard, mouse, cheats];

            RegisterLinkCommands(game.Link);
            RegisterRoomCommands(game.Rooms);

            keyboard.RegisterCommand(Keys.Space, new PauseCommand(game));
            keyboard.RegisterCommand(Keys.F, new OpenItemSelectionCommand(game));

            // Cheat code (the Konami code): up up down down left right left right refills Link's hearts
            // typed with the arrows keys or with WASD
            ICommand refillHearts = new RefillHeartsCommand(game.Link);
            cheats.RegisterCode(
                [Keys.Up, Keys.Up, Keys.Down, Keys.Down, Keys.Left, Keys.Right, Keys.Left, Keys.Right], 
                refillHearts);
            cheats.RegisterCode([Keys.W, Keys.W, Keys.S, Keys.S, Keys.A, Keys.D, Keys.A, Keys.D],
                refillHearts);
        }

        // As in the NES, the low-hearts warning beeps while Link is playing
        public bool SoundsLowHealthAlarm => true;

        public void Enter()
        {
            foreach (IController controller in controllers)
                controller.IgnoreHeldInput();
        }

        public void Update(GameTime gameTime)
        {
            foreach (IController controller in controllers)
                controller.Update();

            // A key may have switched to another state (paused, say), and then nothing more happens here this frame
            if (game.Current != this)
                return;

            game.Rooms.Update(gameTime);

            if (game.Link.Health == 0)
                game.GameOver();
            else if (game.Link.Inventory.HasTriforce)
                game.Win();
            else if (game.Rooms.DoorwayLinkLeftBy is Direction side)
                game.ScrollToNextRoom(side);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            game.DrawDungeon(spriteBatch);
        }

        private void RegisterLinkCommands(IPlayer link)
        {
            // Registered in priority order: if several are held, the first one listed wins
            RegisterHeld(new LinkMoveCommand(link, Direction.Up), Keys.W, Keys.Up);
            RegisterHeld(new LinkMoveCommand(link, Direction.Down), Keys.S, Keys.Down);
            RegisterHeld(new LinkMoveCommand(link, Direction.Left), Keys.A, Keys.Left);
            RegisterHeld(new LinkMoveCommand(link, Direction.Right), Keys.D, Keys.Right);

            RegisterPressed(new LinkSwordAttackCommand(link), Keys.Z, Keys.N);

            // Holding the sword key after the swing charges the sword, and letting go charged is a spin attack
            RegisterHeld(new LinkHoldSwordCommand(link), Keys.Z, Keys.N);

            RegisterPressed(new LinkUseItemCommand(link, SecondaryItem.Arrow), Keys.D1, Keys.NumPad1);
            RegisterPressed(new LinkUseItemCommand(link, SecondaryItem.Boomerang), Keys.D2, Keys.NumPad2);
            RegisterPressed(new LinkUseItemCommand(link, SecondaryItem.Bomb), Keys.D3, Keys.NumPad3);

            // Uses the item in the B slot, which is chosen on the inventory screen
            RegisterPressed(new LinkUseEquippedItemCommand(link), Keys.X, Keys.B);

            RegisterPressed(new LinkTakeDamageCommand(link), Keys.E);
        }

        // The same command on each of keys, run once per press
        private void RegisterPressed(ICommand command, params Keys[] keys)
        {
            foreach (Keys key in keys)
                keyboard.RegisterCommand(key, command);
        }

        // The same command on each of keys, run every frame the key is held, in the order registered
        private void RegisterHeld(ICommand command, params Keys[] keys)
        {
            foreach (Keys key in keys)
                keyboard.RegisterHeldCommand(key, command);
        }

        // Jumps straight to another room, in file order: right click or P goes to the next room, left click or O
        // to the previous one. This is how to get to the test room, which is just before the entrance
        private void RegisterRoomCommands(RoomManager rooms)
        {
            ICommand nextRoom = new NextRoomCommand(rooms);
            ICommand previousRoom = new PreviousRoomCommand(rooms);

            keyboard.RegisterCommand(Keys.P, nextRoom);
            keyboard.RegisterCommand(Keys.O, previousRoom);
            mouse.RegisterRightClick(nextRoom);
            mouse.RegisterLeftClick(previousRoom);
        }
    }
}