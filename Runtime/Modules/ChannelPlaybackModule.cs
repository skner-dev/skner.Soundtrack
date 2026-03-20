using skner.Soundtrack.Components;
using skner.Soundtrack.Extensions;
using skner.Soundtrack.Interfaces;
using skner.Soundtrack.Models;
using skner.Soundtrack.Services.Interfaces;
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace skner.Soundtrack.Modules
{
    /// <summary>
    /// Handles the playback of the parent <see cref="SoundtrackChannel"/>.
    /// </summary>
    public class ChannelPlaybackModule : ISoundtrackChannelModule
    {

        public event Action OnPlaybackFinished;
        public event Action OnPlaybackStarted;
        public event Action OnPlaybackResumed;
        public event Action OnPlaybackPaused;
        public event Action OnPlaybackStopped;
        public event Action OnPlaybackSamplesSet;

        public bool IsPlaying => _audioSourceContainer.CurrentAudioSource.isPlaying;
        public bool IsPaused { get; private set; }
        public bool HasFinished { get; private set; }
        public bool HasStarted { get; private set; }

        public int CurrentLocalSamples
        {
            get
            {
                AudioSource currentAudioSource = _audioSourceContainer.CurrentAudioSource;
                if (currentAudioSource.clip == null) return _soundtrackLayer.StartOffsetSamples;
                else return _prestartSchedule != null ? currentAudioSource.clip.GetSamplesFromSeconds((float)(AudioSettings.dspTime - _prestartSchedule.ScheduledStartDspTime)) : currentAudioSource.timeSamples;
            }
        }

        internal int StandbyLocalSamples
        {
            get
            {
                AudioSource standingByAudioSource = _audioSourceContainer.StandingByAudioSource;
                if (standingByAudioSource.clip == null) return _soundtrackLayer.StartOffsetSamples;
                else return _audioSourceContainer.StandingByAudioSource.timeSamples;
            }
        }

        public float CurrentLocalTime
        {
            get
            {
                AudioSource currentAudioSource = _audioSourceContainer.CurrentAudioSource;
                if (currentAudioSource.clip == null)
                    return currentAudioSource.clip.GetSecondsFromSamples(_soundtrackLayer.StartOffsetSamples);
                else
                    return _prestartSchedule != null ? (float)(AudioSettings.dspTime - _prestartSchedule.ScheduledStartDspTime) : currentAudioSource.clip.GetSecondsFromSamples(currentAudioSource.timeSamples);
            }
        }

        internal float StandbyLocalTime
        {
            get
            {
                AudioSource standingByAudioSource = _audioSourceContainer.StandingByAudioSource;
                if (standingByAudioSource.clip == null) return standingByAudioSource.clip.GetSecondsFromSamples(_soundtrackLayer.StartOffsetSamples);
                else return standingByAudioSource.clip.GetSecondsFromSamples(standingByAudioSource.timeSamples);
            }
        }

        private readonly AudioSourceContainer _audioSourceContainer;
        private readonly ISoundtrackPlaybackEventCollector _soundtrackPlaybackEventCollector;

        private SoundtrackLayer _soundtrackLayer;

        /// <summary>
        /// Defines the time of a scheduled play when a delay was passed.
        /// </summary>
        /// <remarks>
        /// Defines a <paramref name="ScheduledStartDspTime"/> which represents when in the AudioSettings.dspTime the playback is scheduled to start playing.
        /// <para></para>
        /// With this, the <see cref="CurrentLocalSamples"/> and <see cref="CurrentLocalTime"/> can calculate a negative timeSamples to represent this prestart "countdown",
        /// which isn't supported natively by Unity's <see cref="AudioSource"/>.
        /// </remarks>
        /// <param name="ScheduledStartDspTime">The dspTime that the playback is scheduled to start playing.</param>
        private record PrestartSchedule(double ScheduledStartDspTime);
        private PrestartSchedule _prestartSchedule;

        internal ChannelPlaybackModule(AudioSourceContainer audioSourceContainer, ISoundtrackPlaybackEventCollector eventCollector)
        {
            _audioSourceContainer = audioSourceContainer;
            _soundtrackPlaybackEventCollector = eventCollector;
        }

        void ISoundtrackChannelModule.LoadSoundtrackLayer(SoundtrackLayer soundtrackLayer)
        {
            if (IsPlaying) StopAudio();
            _soundtrackLayer = soundtrackLayer;

            _prestartSchedule = null;
            IsPaused = false;
            HasFinished = false;
            HasStarted = false;
        }

        void ISoundtrackChannelModule.Update(SoundtrackFrameContext soundtrackFrameContext)
        {
            HandlePlaybackFinished();
        }

        private void HandlePlaybackFinished()
        {
            var hasFinishedClip = HasStarted && !HasFinished && !IsPlaying && !IsPaused;
            if (hasFinishedClip)
            {
                HasFinished = true;
                HasStarted = false;
                _soundtrackPlaybackEventCollector.AddEvent(new PlaybackFinishedEvent());
                OnPlaybackFinished?.Invoke();
            }
        }

        internal async Task PlayAudioAsync(double currentDspTime, int startSamples, float delaySeconds = 0f, float fadeinSeconds = 0f)
        {
            await AudioClipBeingLoadedAsync();

            IsPaused = false;
            _soundtrackPlaybackEventCollector.AddEvent(new PlaybackStartedEvent());
            OnPlaybackStarted?.Invoke();

            await ScheduleAudioAsync(currentDspTime, startSamples, delaySeconds, fadeinSeconds);
        }

        internal async Task ResumeAudioAsync(double currentDspTime, float fadeInSeconds = 0f)
        {
            if (IsPlaying) return;
            await AudioClipBeingLoadedAsync();

            IsPaused = false;
            _soundtrackPlaybackEventCollector.AddEvent(new PlaybackResumedEvent());
            OnPlaybackResumed?.Invoke();

            await ScheduleAudioAsync(currentDspTime, fadeInSeconds: fadeInSeconds);
        }

        internal async Task PauseAudioAsync(float fadeOutSeconds = 0f)
        {
            await InterruptAudioAsync(audioSource => audioSource.Pause(), fadeOutSeconds);
            IsPaused = true;
            _soundtrackPlaybackEventCollector.AddEvent(new PlaybackPausedEvent());
            OnPlaybackPaused?.Invoke();
        }

        internal async Task StopAudioAsync(float fadeOutSeconds = 0f)
        {
            await InterruptAudioAsync(audioSource => audioSource.Stop(), fadeOutSeconds);
            _soundtrackPlaybackEventCollector.AddEvent(new PlaybackStoppedEvent());
            OnPlaybackStopped?.Invoke();
        }

        private async Task InterruptAudioAsync(Action<AudioSource> action, float fadeOutSeconds)
        {
            if (!IsPlaying) return;

            if (fadeOutSeconds > 0f)
                await _audioSourceContainer.AdjustVolumeOvertimeAsync(0f, fadeOutSeconds);

            await MuteAndExecuteAsync(action);
        }

        private async Task MuteAndExecuteAsync(Action<AudioSource> action)
        {
            _audioSourceContainer.CurrentAudioSource.mute = true;

            await Task.Delay(10);
            action(_audioSourceContainer.CurrentAudioSource);
            _audioSourceContainer.CurrentAudioSource.mute = false;
            action(_audioSourceContainer.StandingByAudioSource);
        }

        internal void StopAudio()
        {
            _audioSourceContainer.CurrentAudioSource.Stop();
            _audioSourceContainer.StandingByAudioSource.Stop();

            _soundtrackPlaybackEventCollector.AddEvent(new PlaybackStoppedEvent());
            OnPlaybackStopped?.Invoke();
        }

        /// <summary>
        /// Sets the playback samples to the <paramref name="localSamples"/> without playing the audio.
        /// </summary>
        /// <param name="localSamples"></param>
        internal void SetAudioSamples(int localSamples)
        {
            if (_audioSourceContainer.CurrentAudioSource.clip == null) return;

            // The magic number '2' is because Unity throws exceptions if we set it to the last 2 samples of the audio clip. We clip it here to avoid those exceptions.
            localSamples = Mathf.Clamp(localSamples, _soundtrackLayer.StartOffsetSamples, _audioSourceContainer.CurrentAudioSource.clip.samples - 2);

            _audioSourceContainer.CurrentAudioSource.timeSamples = localSamples;

            _soundtrackPlaybackEventCollector.AddEvent(new PlaybackSamplesSetEvent());
            OnPlaybackSamplesSet?.Invoke();
        }

        /// <summary>
        /// Schedules the audio to play. It accepts an optional start point, a delay for the scheduler and a fade-in duration.
        /// </summary>
        private async Task ScheduleAudioAsync(double currentDspTime, int? startSamples = null, float delaySeconds = 0f, float fadeInSeconds = 0f)
        {
            if (startSamples.HasValue)
            {
                if (startSamples.Value < _soundtrackLayer.StartOffsetSamples) startSamples = _soundtrackLayer.StartOffsetSamples;
                _audioSourceContainer.CurrentAudioSource.timeSamples = startSamples.Value;
            }

            _audioSourceContainer.CurrentAudioSource.PlayScheduled(currentDspTime + delaySeconds);

            if (delaySeconds > 0f)
            {
                _prestartSchedule = new PrestartSchedule(currentDspTime + delaySeconds);
                await Task.Delay((int)(delaySeconds * 1000));
                _prestartSchedule = null;
            }
            else
            {
                _prestartSchedule = null;
            }

            HasFinished = false;
            HasStarted = true;

            if (fadeInSeconds > 0f)
            {
                _audioSourceContainer.MainVolumeMultiplier = 0f;
                await _audioSourceContainer.AdjustVolumeOvertimeAsync(1f, fadeInSeconds);
            }
            else
            {
                _audioSourceContainer.MainVolumeMultiplier = 1f;
            }
        }

        private async Task AudioClipBeingLoadedAsync()
        {
            while (!_audioSourceContainer.IsAudioClipLoaded)
            {
                await Task.Yield();
            }
        }

    }
}
