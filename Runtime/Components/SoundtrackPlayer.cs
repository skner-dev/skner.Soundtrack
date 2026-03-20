using skner.Soundtrack.Models;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace skner.Soundtrack.Components
{
    /// <summary>
    /// The main component responsible for playing and managing a <see cref="SoundtrackClip"/>. 
    /// <para></para>
    /// It contains a set number of <see cref="SoundtrackChannel"/>s, which encapsulate and manage each <see cref="SoundtrackLayer"/>.
    /// </summary>
    public class SoundtrackPlayer : MonoBehaviour
    {

        public SoundtrackClip LoadedSoundtrackClip { get; private set; }

        private List<SoundtrackChannel> _soundtrackChannels = new();

        /// <summary>
        /// Get a read only copy of the <see cref="SoundtrackChannel"/>s held in this <see cref="SoundtrackPlayer"/>.
        /// </summary>
        /// <remarks>
        /// Adding or removing channels to the returned collection will <b>not</b> affect the container's internal list.
        /// </remarks>
        public IReadOnlyCollection<SoundtrackChannel> Channels { get; private set; }

        public SoundtrackChannel MainSoundtrackChannel { get; private set; }

        private void Awake()
        {
            Initialize();
        }

        internal void Initialize()
        {
            _soundtrackChannels = GetComponentsInChildren<SoundtrackChannel>().ToList();
            Channels = _soundtrackChannels.AsReadOnly();
            MainSoundtrackChannel = _soundtrackChannels.FirstOrDefault();
        }

        /// <summary>
        /// A centralized control to run the update cycle for all the channels in a deterministic manner.
        /// </summary>
        internal void Update()
        {
            GenerateChannelSnapshots(AudioSettings.dspTime);
            TickChannelModules();
            DispatchChannelEvents();
        }

        private void GenerateChannelSnapshots(double currentDspTime)
        {
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.GenerateInternalSoundtrackFrameContext(currentDspTime, LoadedSoundtrackClip);
            }
        }

        private void TickChannelModules()
        {
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.TickChannelModules();
            }
        }

        private void DispatchChannelEvents()
        {
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.DispatchEvent();
            }
        }

        public void LoadSoundtrackClip(SoundtrackClip soundtrackClip)
        {
            LoadedSoundtrackClip = soundtrackClip;
            LoadSoundtrackLayers(soundtrackClip.SoundtrackLayers);
        }

        private void LoadSoundtrackLayers(List<SoundtrackLayer> soundtrackLayers)
        {
            for (int i = 0; i < soundtrackLayers.Count; i++)
            {
                var soundtrackLayer = soundtrackLayers[i];
                SoundtrackChannel indexedSoundtrackChannel = _soundtrackChannels.ElementAtOrDefault(i);

                if (indexedSoundtrackChannel == null)
                {
                    Debug.LogError($"Cannot load Soundtrack Layer #{i} because there are no available soundtrack channels. The Soundtrack playback will be broken or incomplete.");
                    continue;
                }

                indexedSoundtrackChannel.SoundtrackLayer = soundtrackLayer;
            }
        }

        public void PlaySoundtrack() => PlaySoundtrack(0, 0);

        public void PlaySoundtrack(int startSamples) => PlaySoundtrack(startSamples, 0);

        public void PlaySoundtrack(int startSamples, float delaySeconds)
        {
            var currentDspTime = AudioSettings.dspTime;
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.Playback.PlayAudioAsync(currentDspTime, startSamples, delaySeconds).ConfigureAwait(false);
            }
        }

        public void ResumeSoundtrack()
        {
            var currentDspTime = AudioSettings.dspTime;
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.Playback.ResumeAudioAsync(currentDspTime).ConfigureAwait(false);
            }
        }

        public void PauseSoundtrack()
        {
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.Playback.PauseAudioAsync().ConfigureAwait(false);
            }
        }

        public void StopSoundtrack()
        {
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.Playback.StopAudioAsync().ConfigureAwait(false);
            }
        }

        public void ScheduleSoundtrackSequence(SoundtrackSequence soundtrackSequence)
        {
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.Scheduler.ScheduleSoundtrackSequence(soundtrackSequence);
            }
        }

        public void ClearSoundtrackSequence()
        {
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.Scheduler.ClearSoundtrackSequence();
            }
        }

        public void SetLocalSamples(int localSamples)
        {
            foreach (var soundtrackChannel in _soundtrackChannels)
            {
                soundtrackChannel.Playback.SetAudioSamples(localSamples);
            }
        }

    }
}