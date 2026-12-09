using System.Collections.Generic;
using System.Linq;
using Audio;

namespace Tests.Support
{
    // Every request the game makes of the sound, in order, with the frame it was made on: sounds played, the music
    // started and stopped, the low-hearts alarm and the mute switch. Nothing plays in the tests (the sounds are
    // never loaded), so this is how a spec hears the game. A TestGame hands Hear to AudioManager.Listener
    internal sealed class SoundLog
    {
        private readonly List<SoundRequest> requests = [];

        // The frame being run, set by TestGame before each one; 0 while the game is being set up
        public int Frame { get; set; }

        public IReadOnlyList<SoundRequest> Requests => requests;

        // Whether the low-hearts alarm was last asked to be on (the game asks every frame)
        public bool AlarmOn { get; private set; }

        // Only the sounds played, in order
        public IEnumerable<Sound> SoundsPlayed =>
            requests.Where(request => request.Name == nameof(AudioManager.Play))
                .Select(request => (Sound)request.Argument);

        public void Hear(string name, object argument)
        {
            requests.Add(new SoundRequest(Frame, name, argument));

            if (name == nameof(AudioManager.SetLowHealthAlarm))
                AlarmOn = (bool)argument;
        }

        public bool Played(Sound sound)
        {
            return CountPlayed(sound) > 0;
        }

        public int CountPlayed(Sound sound)
        {
            return CountPlayedSince(0, sound);
        }

        // Where the log is up to, so a spec can ask about only what comes after (see PlayedSince). Clear forgets marks
        public int Mark()
        {
            return requests.Count;
        }

        public bool PlayedSince(int mark, Sound sound)
        {
            return CountPlayedSince(mark, sound) > 0;
        }

        public int CountPlayedSince(int mark, Sound sound)
        {
            return requests.Skip(mark).Count(request => request.IsPlay(sound));
        }

        // How many times the game asked for, e.g., nameof(AudioManager.StopMusic)
        public int CountRequests(string name)
        {
            return requests.Count(request => request.Name == name);
        }

        public IEnumerable<SoundRequest> InFrame(int frame)
        {
            return requests.Where(request => request.Frame == frame);
        }

        public void Clear()
        {
            requests.Clear();
        }
    }
}
