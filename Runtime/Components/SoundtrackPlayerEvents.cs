using skner.Soundtrack.Models;
using System.Linq;
using UnityEngine;

namespace skner.Soundtrack.Components
{
    /// <summary>
    /// Exposes several methods that can be used to hook Unity Event callbacks.
    /// </summary>
    [RequireComponent(typeof(SoundtrackPlayer))]
    public class SoundtrackPlayerEvents : MonoBehaviour
    {

        private SoundtrackPlayer _soundtrackPlayer;

        private void Awake()
        {
            _soundtrackPlayer = GetComponent<SoundtrackPlayer>();
        }

        public void LoadSoundtrackClipIfNoClipIsLoaded(SoundtrackClip soundtrackClip)
        {
            if (_soundtrackPlayer.LoadedSoundtrackClip != null)
                _soundtrackPlayer.LoadSoundtrackClip(soundtrackClip);
        }

        public void LoadAndPlaySoundtrackClip(SoundtrackClip soundtrackClip)
        {
            _soundtrackPlayer.LoadSoundtrackClip(soundtrackClip);
            _soundtrackPlayer.PlaySoundtrack();
        }

        public void PlaySoundtrackIfNotPlaying()
        {
            var currentDspTime = AudioSettings.dspTime;
            foreach (SoundtrackChannel soundtrackChannel in _soundtrackPlayer.Channels)
            {
                if (!soundtrackChannel.Playback.IsPlaying)
                    soundtrackChannel.Playback.PlayAudioAsync(currentDspTime, 0).ConfigureAwait(false);
            }
        }

        public void SchedulePresetSoundtrackSequence(string soundtrackSequenceName)
        {
            if (_soundtrackPlayer.LoadedSoundtrackClip == null)
            {
                Debug.LogWarning("Cannot schedule jump if no SoundtrackClip is loaded.");
                return;
            }

            var matchingSoundtrackSequence = _soundtrackPlayer.LoadedSoundtrackClip.SoundtrackSequences.Where(soundtrackJump => soundtrackJump.Name == soundtrackSequenceName).ToList();

            if (matchingSoundtrackSequence.Count == 0)
            {
                Debug.LogWarning($"No matching {nameof(SoundtrackSequence)} with name {soundtrackSequenceName} was found.");
                return;
            }


            if (matchingSoundtrackSequence.Count >= 2)
            {
                Debug.LogWarning($"Multiple {nameof(SoundtrackSequence)}s found with name {soundtrackSequenceName}. Ensure names on preset {nameof(SoundtrackSequence)}s are unique.");
                return;
            }

            var soundtrackSequence = matchingSoundtrackSequence.Single();
            foreach (SoundtrackChannel soundtrackChannel in _soundtrackPlayer.Channels)
            {
                soundtrackChannel.Scheduler.ScheduleSoundtrackSequence(soundtrackSequence);
            }
        }

    }
}
