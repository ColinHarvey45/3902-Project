using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Tests.Support.Probe
{
    // A snapshot of every frame of a TestGame from the moment the log starts (that moment included), and a SHA-256
    // digest of them all. Two runs have the same digest only if the game did exactly the same thing in both, frame by
    // frame, so a spec can pin down a whole play-through with one string
    internal sealed class RunLog
    {
        private readonly List<string> snapshots = [];

        public RunLog(TestGame game)
        {
            ArgumentNullException.ThrowIfNull(game);

            snapshots.Add(Snapshot.Of(game));
            game.AfterEachFrame(() => snapshots.Add(Snapshot.Of(game)));
        }

        public IReadOnlyList<string> Snapshots => snapshots;

        // Every snapshot, a blank line between each, as the digest reads them; worth writing to a file to see what
        // changed when a digest does
        public string Text => string.Join("\n\n", snapshots);

        // 64 hexadecimal digits
        public string Digest()
        {
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Text)));
        }

        // Where two runs first differ (an index into Snapshots), or -1 if they don't, for finding what changed
        public int FirstDifference(RunLog other)
        {
            ArgumentNullException.ThrowIfNull(other);

            int shorter = Math.Min(snapshots.Count, other.snapshots.Count);
            for (int i = 0; i < shorter; i++)
            {
                if (snapshots[i] != other.snapshots[i])
                    return i;
            }

            return snapshots.Count == other.snapshots.Count ? -1 : shorter;
        }
    }
}
