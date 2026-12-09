using Audio;
using Commands;
using GameStates;
using Input;
using Interfaces;
using Microsoft.Xna.Framework.Input;

namespace Tests.Support
{
    // The keys that work whatever state the game is in, which Game1 holds rather than the game states, bound here the
    // same way for a TestGame: quit (Q or Escape), start again (R) and mute (M)
    internal static class GlobalKeys
    {
        public static KeyboardController Create(GameStateMachine game, ICommand quit)
        {
            KeyboardController keys = new();
            keys.RegisterCommand(Keys.Q, quit);
            keys.RegisterCommand(Keys.Escape, quit);
            keys.RegisterCommand(Keys.R, new ResetCommand(game));
            keys.RegisterCommand(Keys.M, new ToggleMuteCommand());
            return keys;
        }

        // The mute switch lives on the sound's singleton, so one spec's M key must not leave the next spec muted
        public static void Unmute()
        {
            if (AudioManager.Instance.IsMuted)
                AudioManager.Instance.ToggleMute();
        }
    }
}
