using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using CSE_3902_Project;

namespace Audio
{
    // Owns the game's music and sound effects. The music loops from the moment it starts, and the mute switch
    // turns only the music off; sound effects always play. Anything can ask for a sound effect by name (Sound)
    internal sealed class AudioManager : IDisposable
    {
        // Well under the sound effects, so they stand out over it (the music file is much louder than they are)
        private const float MusicVolume = 0.3f;

        // While Link is low on hearts the music is faster and higher, a little over two semitones (1 is an octave)
        private const float LowHealthMusicPitch = 0.2f;

        private readonly Dictionary<Sound, SoundEffect> soundEffects = [];
        private SoundEffectInstance music;

        // The warning beep, repeated for the first few seconds that Link is low on hearts
        private const float LowHealthBeepSeconds = 3f;
        private SoundEffectInstance lowHealthBeep;
        private bool alarmOn;
        private float beepTimeLeft;

        public static AudioManager Instance { get; } = new AudioManager();

        public bool IsMuted { get; private set; }

        // Told of every request for sound (its name and, if it has one, its argument), so the tests can hear what the
        // game asked for without a sound card; the game itself leaves it empty
        public Action<string, object> Listener { get; set; }

        private AudioManager()
        {
        }

        public void LoadAllSounds(ContentManager content)
        {
            music = content.Load<SoundEffect>(ContentNames.Music).CreateInstance();
            music.IsLooped = true;
            music.Volume = MusicVolume;

            foreach (KeyValuePair<Sound, string> sound in ContentNames.SoundEffects)
                soundEffects[sound.Key] = content.Load<SoundEffect>(sound.Value);

            lowHealthBeep = soundEffects[Sound.LowHealth].CreateInstance();
            lowHealthBeep.IsLooped = true;
        }

        // Plays the sound once, over anything else playing; does nothing if the sounds haven't been loaded
        public void Play(Sound sound)
        {
            Listener?.Invoke(nameof(Play), sound);
            if (soundEffects.TryGetValue(sound, out SoundEffect soundEffect))
                soundEffect.Play();
        }

        // Starts the music from the beginning if it isn't playing, so the reset key doesn't restart it
        public void PlayMusic()
        {
            Listener?.Invoke(nameof(PlayMusic), null);
            if (music != null && music.State != SoundState.Playing)
                music.Play();
        }

        // For the game over and win screens, which have their own sounds
        public void StopMusic()
        {
            Listener?.Invoke(nameof(StopMusic), null);
            music?.Stop();
        }

        // Called every frame. While the alarm is on the music is faster and higher, and the beep sounds for its first
        // few seconds only, however long Link stays low; it sounds again the next time the alarm comes on
        public void SetLowHealthAlarm(bool on, GameTime gameTime)
        {
            Listener?.Invoke(nameof(SetLowHealthAlarm), on);
            float pitch = on ? LowHealthMusicPitch : 0f;
            if (music != null && music.Pitch != pitch)
                music.Pitch = pitch;

            if (lowHealthBeep == null)
                return;

            if (!on)
            {
                alarmOn = false;
                StopBeep();
                return;
            }

            if (!alarmOn)
            {
                alarmOn = true;
                beepTimeLeft = LowHealthBeepSeconds;
                lowHealthBeep.Play();
                return;
            }

            beepTimeLeft -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (beepTimeLeft <= 0)
                StopBeep();
        }

        private void StopBeep()
        {
            if (lowHealthBeep.State == SoundState.Playing)
                lowHealthBeep.Stop();
        }

        public void ToggleMute()
        {
            Listener?.Invoke(nameof(ToggleMute), null);
            IsMuted = !IsMuted;

            if (music != null)
                music.Volume = IsMuted ? 0f : MusicVolume;
        }

        public void Dispose()
        {
            music?.Dispose();
            lowHealthBeep?.Dispose();
        }
    }
}