using Commands;
using Input;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using UI;

namespace GameStates
{
    // The game stands still with PAUSED over the room until the pause key is pressed again
    internal sealed class PausedState : IGameState
    {
        private static readonly string[] Message = ["PAUSED"];

        private readonly GameStateMachine game;
        private readonly KeyboardController keyboard = new();
        private readonly QuitButton quitButton;

        public PausedState(GameStateMachine game)
        {
            this.game = game;
            quitButton = new QuitButton(game.Text, game.Quit);
            keyboard.RegisterCommand(Keys.Space, new ResumeCommand(game));
        }

        public void Enter()
        {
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
            game.DrawDungeon(spriteBatch);
            game.Text.DrawMessage(spriteBatch, Message, Color.White);
            quitButton.Draw(spriteBatch);
        }
    }
}