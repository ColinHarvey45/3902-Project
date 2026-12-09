using System;
using System.Collections.Generic;
using System.IO;

namespace Tests.Support
{
    // Puts the rooms a spec has written into the folder the game loads its rooms from (next to the tests), for as
    // long as one TestGame lasts, so the reset key reloads them too. Their names start with "Spec", which sorts after
    // every real room ("Room..."), so the real rooms keep their places in the O / P order. Any left behind by a run
    // that was stopped half way are cleared out first
    internal sealed class SpecRoomFiles : IDisposable
    {
        private const string Prefix = "Spec";
        private const string Extension = ".csv";

        // Where GameStateMachine looks for the dungeon's rooms
        private static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Levels", "Dungeon1");

        public SpecRoomFiles(IReadOnlyList<SpecRoom> rooms)
        {
            DeleteAll();

            foreach (SpecRoom room in rooms)
                File.WriteAllLines(PathOf(room.Name), room.Lines);
        }

        public void Dispose()
        {
            DeleteAll();
        }

        private static void DeleteAll()
        {
            foreach (string file in Directory.GetFiles(Folder, Prefix + "*" + Extension))
                File.Delete(file);
        }

        private static string PathOf(string name)
        {
            if (!name.StartsWith(Prefix, StringComparison.Ordinal))
                throw new ArgumentException($"A spec's room has to be called {Prefix}..., not {name}", nameof(name));

            return Path.Combine(Folder, name + Extension);
        }
    }
}
