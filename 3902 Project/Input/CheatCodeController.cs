using System.Collections.Generic;
using System.Linq;
using Interfaces;
using Microsoft.Xna.Framework.Input;

namespace Input
{
    // Watches the keyboard for cheat codes: when the last keys pressed spell out a code, its command runs.
    // The keys still do whatever else they do (the arrow keys still move Link while a code is typed)
    internal sealed class CheatCodeController : IController
    {
        // Each code, and the command it runs
        private readonly List<(Keys[] Code, ICommand Command)> codes = [];

        // The last few keys pressed, oldest first; only as many as the longest code
        private readonly List<Keys> recentKeys = [];
        private int longestCode;

        private KeyboardState previousState;

        public void RegisterCode(Keys[] code, ICommand command)
        {
            codes.Add((code, command));

            if (code.Length > longestCode)
                longestCode = code.Length;
        }

        public void IgnoreHeldInput()
        {
            previousState = InputSource.ReadKeyboard();
        }

        public void Update()
        {
            KeyboardState currentState = InputSource.ReadKeyboard();

            foreach (Keys key in currentState.GetPressedKeys())
            {
                if (previousState.IsKeyUp(key))
                    OnKeyPressed(key);
            }

            previousState = currentState;
        }

        // Remembers the key, then runs the command for any code the recent keys now end with
        private void OnKeyPressed(Keys key)
        {
            recentKeys.Add(key);
            if (recentKeys.Count > longestCode)
                recentKeys.RemoveAt(0);

            foreach ((Keys[] code, ICommand command) in codes)
            {
                if (recentKeys.Count >= code.Length && recentKeys.Skip(recentKeys.Count - code.Length).SequenceEqual(code))
                {
                    command.Execute();
                    recentKeys.Clear();
                    return;
                }
            }
        }
    }
}