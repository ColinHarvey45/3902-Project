using System;
using Microsoft.Xna.Framework;

namespace Tests.Support
{
    // Game time moving forward one fixed frame at a time, as MonoGame's does at 60 frames a second. TestGame runs on
    // one; a spec can use its own to update something built on its own, like a room from RoomBuilder
    internal sealed class GameClock
    {
        // MonoGame's fixed step, exactly as it is in the game: 1/60 of a second, in 100-nanosecond ticks
        private const long FrameTicks = 166667;

        public static readonly TimeSpan FrameTime = TimeSpan.FromTicks(FrameTicks);

        public TimeSpan Total { get; private set; }

        // The time for the next frame
        public GameTime Tick()
        {
            Total += FrameTime;
            return new GameTime(Total, FrameTime);
        }
    }
}
