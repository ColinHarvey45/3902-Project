using System;
using System.Collections.Generic;
using System.IO;
using Audio;
using Interfaces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Player;
using Projectiles;
using Rooms;
using UI;

namespace GameStates
{
    // Which state the game is in (playing, paused, choosing an item, scrolling between rooms, game over or won),
    // and what those states share: Link, the dungeon's rooms, the HUD and the text writer.
    // Reset builds the dungeon afresh, which is how the game starts, and how it starts again after Link dies or wins.
    // window is the game window, where the mouse can click; quit is what the menus' QUIT button does
    internal sealed class GameStateMachine(Rectangle window, ICommand quit)
    {
        private const int DungeonLevel = 1;

        // The room Link starts in; the test room and the rest are a click away (see PlayingState)
        private const string StartRoom = "Room01_Entrance";

        // The NES beeps a warning once Link is down to this many hearts
        private const int LowHealthHearts = 1;

        private static readonly RasterizerState ClipToScissor = new() { ScissorTestEnable = true };

        // One CSV file per room, copied next to the game when it is built; see Rooms/RoomLoader.cs
        private static readonly string RoomFolder = Path.Combine(AppContext.BaseDirectory, "Levels", "Dungeon1");

        // The states that last as long as the dungeon does; the others are made each time the game switches to them
        private IGameState playing;
        private IGameState paused;
        private IGameState itemSelection;

        public IGameState Current { get; private set; }

        public IPlayer Link { get; private set; }
        public RoomManager Rooms { get; private set; }
        public Hud Hud { get; private set; }
        public TextRenderer Text { get; } = new();

        // Closes the game; the menus' QUIT button runs it
        public ICommand Quit { get; } = quit;

        // Every room as it is in its file, Link at the entrance with full hearts and nothing picked up, and playing
        public void Reset()
        {
            ProjectileManager projectiles = new();

            Link = new Link(RoomLayout.EntryPosition(Direction.Down), projectiles);
            Rooms = new RoomManager(Link, new RoomLoader(projectiles).LoadAll(RoomFolder), projectiles, StartRoom);
            Hud = new Hud(Link, Rooms, DungeonLevel);

            playing = new PlayingState(this, window);
            paused = new PausedState(this);
            itemSelection = new ItemSelectionState(this);

            ChangeTo(playing);

            // From the beginning after the game over or win screen stopped it; carries on if it is still playing
            AudioManager.Instance.PlayMusic();
        }

        public void Play() => ChangeTo(playing);
        public void Pause() => ChangeTo(paused);
        public void OpenItemSelection() => ChangeTo(itemSelection);

        // Link has walked out of the room through the doorway in the given wall
        public void ScrollToNextRoom(Direction side) => ChangeTo(new RoomTransitionState(this, side));

        public void GameOver() => ChangeTo(new GameOverState(this));
        public void Win() => ChangeTo(new WinState(this));

        public void Update(GameTime gameTime)
        {
            Current.Update(gameTime);
            Hud.Update();

            // As in the NES, a warning beep while Link is down to his last heart, but not on the other screens
            bool lowOnHearts = Link.Health is > 0 and <= LowHealthHearts;
            AudioManager.Instance.SetLowHealthAlarm(lowOnHearts && (Current == playing || Current.SoundsLowHealthAlarm), gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            BeginStateBatch(spriteBatch);
            Current.Draw(spriteBatch);
            spriteBatch.End();
        }

        // For a state that draws things moved and cut off, like the rooms sliding by in a scroll: each layer is
        // drawn moved by its offset and cut off outside clip, in a batch of its own. The batch the states draw
        // into is ended first and begun again after, so the state can carry on drawing into it
        public static void DrawClipped(SpriteBatch spriteBatch, Rectangle clip,
            IEnumerable<(Vector2 Offset, Action<SpriteBatch> Draw)> layers)
        {
            spriteBatch.End();
            spriteBatch.GraphicsDevice.ScissorRectangle = clip;
            foreach ((Vector2 offset, Action<SpriteBatch> draw) in layers)
            {
                spriteBatch.Begin(samplerState: SamplerState.PointClamp, rasterizerState: ClipToScissor,
                    transformMatrix: Matrix.CreateTranslation(offset.X, offset.Y, 0));
                draw(spriteBatch);
                spriteBatch.End();
            }

            BeginStateBatch(spriteBatch);
        }

        // The game as it stands: the room with everything in it, and the HUD above
        public void DrawDungeon(SpriteBatch spriteBatch)
        {
            Rooms.Draw(spriteBatch);
            Hud.Draw(spriteBatch);
        }

        private static void BeginStateBatch(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        }

        private void ChangeTo(IGameState state)
        {
            Current = state;
            state.Enter();
        }
    }
}