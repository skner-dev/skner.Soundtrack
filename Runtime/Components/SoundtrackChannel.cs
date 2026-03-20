using skner.Soundtrack.Interfaces;
using skner.Soundtrack.Models;
using skner.Soundtrack.Modules;
using skner.Soundtrack.Services;
using System;
using UnityEngine;
using UnityEngine.Audio;

namespace skner.Soundtrack.Components
{
    /// <summary>
    /// A component responsible for playing and managing a <see cref="Models.SoundtrackLayer"/> through a <see cref="Modules.AudioSourceContainer"/>.
    /// <para></para>
    /// Makes use of several <see cref="ISoundtrackChannelModule"/>s to manage the execution of the audio clip.
    /// </summary>
    [DisallowMultipleComponent]
    public class SoundtrackChannel : MonoBehaviour
    {

        /// <summary>
        /// An event that provides the current generated <see cref="SoundtrackFrameContext"/> of the current frame.
        /// </summary>
        /// <remarks>
        /// Invoked during the <b>Update</b> cycle.
        /// </remarks>
        public event Action<SoundtrackFrameContext> OnAudioFrame;

        public AudioMixerGroup AudioMixerGroup;

        public AudioSourceContainer AudioSourceContainer { get; private set; }
        public ChannelPlaybackModule Playback { get; private set; }
        public ChannelRhythmModule Rhythm { get; private set; }
        public ChannelSchedulerModule Scheduler { get; private set; }

        private readonly SoundtrackPlaybackEventCollector _soundtrackPlaybackEventCollector = new();

        private SoundtrackFrameContext _lastSoundtrackFrameContext;

        private SoundtrackLayer _soundtrackLayer;
        public SoundtrackLayer SoundtrackLayer
        {
            get
            {
                return _soundtrackLayer;
            }
            set
            {
                if (_soundtrackLayer == value) return;
                _soundtrackLayer = value;

                ((ISoundtrackChannelModule)AudioSourceContainer).LoadSoundtrackLayer(value);
                ((ISoundtrackChannelModule)Playback).LoadSoundtrackLayer(value);
                ((ISoundtrackChannelModule)Rhythm).LoadSoundtrackLayer(value);
                ((ISoundtrackChannelModule)Scheduler).LoadSoundtrackLayer(value);
            }
        }

        private void Awake()
        {
            Initialize();
        }

        internal void Initialize()
        {
            var primaryAudioSource = gameObject.AddComponent<AudioSource>();
            var secondaryAudioSource = gameObject.AddComponent<AudioSource>();

            primaryAudioSource.outputAudioMixerGroup = AudioMixerGroup;
            secondaryAudioSource.outputAudioMixerGroup = primaryAudioSource.outputAudioMixerGroup;

            AudioSourceContainer = new AudioSourceContainer(primaryAudioSource, secondaryAudioSource);
            Playback = new ChannelPlaybackModule(AudioSourceContainer, _soundtrackPlaybackEventCollector);
            Rhythm = new ChannelRhythmModule(_soundtrackPlaybackEventCollector);
            Scheduler = new ChannelSchedulerModule(AudioSourceContainer, _soundtrackPlaybackEventCollector);
        }

        /// <summary>
        /// Generates and caches a <see cref="SoundtrackFrameContext"/> for the current audio frame.
        /// </summary>
        internal void GenerateInternalSoundtrackFrameContext(double currentDspTime, SoundtrackClip soundtrackClip)
        {
            _lastSoundtrackFrameContext = GenerateSoundtrackFrameContext(currentDspTime, soundtrackClip);
        }

        /// <summary>
        /// Uses the cached <see cref="SoundtrackFrameContext"/> and runs the update cycle for all the underlying <see cref="ISoundtrackChannelModule"/>s.
        /// </summary>
        internal void TickChannelModules()
        {
            ((ISoundtrackChannelModule)Scheduler).Update(_lastSoundtrackFrameContext);
            ((ISoundtrackChannelModule)Playback).Update(_lastSoundtrackFrameContext);
            ((ISoundtrackChannelModule)Rhythm).Update(_lastSoundtrackFrameContext);
            ((ISoundtrackChannelModule)AudioSourceContainer).Update(_lastSoundtrackFrameContext);
        }

        /// <summary>
        /// Uses the cached <see cref="SoundtrackFrameContext"/> and invokes the <see cref="OnAudioFrame"/> event.
        /// </summary>
        internal void DispatchEvent()
        {
            OnAudioFrame?.Invoke(_lastSoundtrackFrameContext);
        }

        /// <summary>
        /// Creates and returns a new and updated <see cref="SoundtrackFrameContext"/>.
        /// </summary>
        internal SoundtrackFrameContext GenerateSoundtrackFrameContext(double currentDspTime, SoundtrackClip soundtrackClip)
        {
            return new SoundtrackFrameContext()
            {
                SoundtrackClip = soundtrackClip,
                SoundtrackLayer = SoundtrackLayer,
                EventsContainer = new SoundtrackPlaybackEventContainer(_soundtrackPlaybackEventCollector.Flush()),
                CurrentLocalSamples = Playback.CurrentLocalSamples,
                StandbyLocalSamples = Playback.StandbyLocalSamples,
                CurrentLocalSeconds = Playback.CurrentLocalTime,
                StandbyLocalSeconds = Playback.StandbyLocalTime,
                CurrentVolume = AudioSourceContainer.CurrentAudioSource.volume,
                StandbyVolume = AudioSourceContainer.StandingByAudioSource.volume,
                CurrentDspTime = currentDspTime,
                IsAudioClipLoaded = AudioSourceContainer.IsAudioClipLoaded,
                IsPlaybackPlaying = Playback.IsPlaying,
                IsPlaybackPaused = Playback.IsPaused,
                HasPlaybackStarted = Playback.HasStarted,
                HasPlaybackFinished = Playback.HasFinished
            };
        }

        internal void Dispose()
        {
            OnAudioFrame = null;
        }

    }
}
