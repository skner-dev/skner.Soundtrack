using skner.Soundtrack.Components;
using skner.Soundtrack.Interfaces;
using skner.Soundtrack.Models;
using System.Threading.Tasks;
using UnityEngine;

namespace skner.Soundtrack.Modules
{
    /// <summary>
    /// A container for the <see cref="SoundtrackChannel"/>'s <see cref="AudioSource"/>s.
    /// <para></para>
    /// Allows smooth transitions within the same clip, by leveraging two audio sources.
    /// </summary>
    public class AudioSourceContainer : ISoundtrackChannelModule
    {

        private readonly AudioSource _primaryAudioSource;
        private readonly AudioSource _secondaryAudioSource;

        private bool _usingPrimaryAudioSource = true;
        internal AudioSource CurrentAudioSource => _usingPrimaryAudioSource ? _primaryAudioSource : _secondaryAudioSource;
        internal AudioSource StandingByAudioSource => _usingPrimaryAudioSource ? _secondaryAudioSource : _primaryAudioSource;

        public bool IsAudioClipLoaded { get; private set; }

        public float Volume { get; set; } = 1f;
        internal float MainVolumeMultiplier { get; set; } = 0f;
        internal float CurrentVolumeBlendMultiplier { get; set; } = 1f;
        internal float StandingByVolumeBlendMultiplier { get; set; } = 0f;

        internal AudioSourceContainer(AudioSource primaryAudioSource, AudioSource secondaryAudioSource)
        {
            _primaryAudioSource = primaryAudioSource;
            _secondaryAudioSource = secondaryAudioSource;
        }

        void ISoundtrackChannelModule.LoadSoundtrackLayer(SoundtrackLayer soundtrackLayer)
        {
            if (soundtrackLayer.AudioClip == null) return;

            _primaryAudioSource.clip = soundtrackLayer.AudioClip;
            _secondaryAudioSource.clip = soundtrackLayer.AudioClip;

            PrepareForPlaybackAsync(soundtrackLayer.StartOffsetSamples).ConfigureAwait(false);
        }

        void ISoundtrackChannelModule.Update(SoundtrackFrameContext soundtrackFrameContext)
        {
            CurrentAudioSource.volume = Volume * MainVolumeMultiplier * CurrentVolumeBlendMultiplier;
            StandingByAudioSource.volume = Volume * MainVolumeMultiplier * StandingByVolumeBlendMultiplier;
        }

        internal void SwitchAudioSourcePolarity()
        {
            _usingPrimaryAudioSource = !_usingPrimaryAudioSource;
        }

        /// <summary>
        /// Smoothly adjusts the volume of the audio source over the provided <paramref name="duration"/>.
        /// </summary>
        /// <param name="targetVolume"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        internal async Task AdjustVolumeOvertimeAsync(float targetVolume, float duration)
        {
            float interpolation = 0f;
            while (interpolation < 1f)
            {
                interpolation += Time.deltaTime / duration;
                MainVolumeMultiplier = Mathf.Lerp(MainVolumeMultiplier, targetVolume, interpolation);
                await Task.Yield();
            }
        }

        private async Task PrepareForPlaybackAsync(int startOffsetSamples)
        {
            ResetFlags(startOffsetSamples);
            await WarmupAsync(startOffsetSamples);

            IsAudioClipLoaded = true;
        }

        private void ResetFlags(int startOffsetSamples)
        {
            _usingPrimaryAudioSource = true;
            _primaryAudioSource.loop = false;
            _primaryAudioSource.playOnAwake = false;
            _secondaryAudioSource.loop = false;
            _secondaryAudioSource.playOnAwake = false;

            IsAudioClipLoaded = false;

            _primaryAudioSource.timeSamples = startOffsetSamples;
            _secondaryAudioSource.timeSamples = startOffsetSamples;
        }

        private async Task WarmupAsync(int startOffsetSamples)
        {
            _primaryAudioSource.mute = true;
            _secondaryAudioSource.mute = true;
            _primaryAudioSource.Play();
            _secondaryAudioSource.Play();
            await Task.Delay(1);
            _primaryAudioSource.Stop();
            _secondaryAudioSource.Stop();
            _primaryAudioSource.timeSamples = startOffsetSamples;
            _secondaryAudioSource.timeSamples = startOffsetSamples;
            _primaryAudioSource.mute = false;
            _secondaryAudioSource.mute = false;
        }

    }
}
