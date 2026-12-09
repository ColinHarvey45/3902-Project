using Audio;
using static System.FormattableString;

namespace Tests.Support
{
    // One request the game made of the sound (AudioManager): its name (Play, PlayMusic, StopMusic, SetLowHealthAlarm
    // or ToggleMute), what it was asked for (the Sound played, whether the alarm is on, or nothing), and the frame
    internal sealed record SoundRequest(int Frame, string Name, object Argument)
    {
        public bool IsPlay(Sound sound)
        {
            return Name == nameof(AudioManager.Play) && Argument is Sound played && played == sound;
        }

        public bool IsAlarm => Name == nameof(AudioManager.SetLowHealthAlarm);

        // As the snapshots show it, e.g. Play(SwordSlash) or PlayMusic
        public override string ToString()
        {
            return Argument is null ? Name : Invariant($"{Name}({Argument})");
        }
    }
}
