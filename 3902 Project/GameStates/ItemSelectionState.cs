using Commands;
using Input;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Player;
using UI;

namespace GameStates
{
    // The inventory screen, where Link chooses the item for his B slot while the game stands still: the arrow keys
    // move the highlight, G equips the highlighted item, and the inventory key goes back to playing
    internal sealed class ItemSelectionState : IGameState
    {
        private readonly InventorySelection selection;
        private readonly InventoryScreen screen;
        private readonly KeyboardController keyboard = new();
        private readonly QuitButton quitButton;

        public ItemSelectionState(GameStateMachine game)
        {
            selection = new InventorySelection(game.Link);
            screen = new InventoryScreen(game.Link, game.Rooms, game.Hud, selection);
            quitButton = new QuitButton(game.Text, game.Quit);

            keyboard.RegisterCommand(Keys.F, new ResumeCommand(game));
            keyboard.RegisterCommand(Keys.Up, new InventoryMoveSelectionCommand(selection, Direction.Up));
            keyboard.RegisterCommand(Keys.Down, new InventoryMoveSelectionCommand(selection, Direction.Down));
            keyboard.RegisterCommand(Keys.Left, new InventoryMoveSelectionCommand(selection, Direction.Left));
            keyboard.RegisterCommand(Keys.Right, new InventoryMoveSelectionCommand(selection, Direction.Right));
            keyboard.RegisterCommand(Keys.G, new InventoryEquipItemCommand(selection));
        }

        // The highlight starts on the item Link has equipped
        public void Enter()
        {
            selection.Open();
            keyboard.IgnoreHeldInput();
            quitButton.IgnoreHeldInput();
        }

        public void Update(GameTime gameTime)
        {
            keyboard.Update();
            quitButton.Update();
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            screen.Draw(spriteBatch);
            quitButton.Draw(spriteBatch);
        }
    }
}