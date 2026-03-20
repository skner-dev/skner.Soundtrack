using skner.Soundtrack.Extensions;
using skner.Soundtrack.Interfaces;
using skner.Soundtrack.Models;
using skner.Soundtrack.Services.Interfaces;
using System;
using UnityEngine;

namespace skner.Soundtrack.Modules
{
    /// <summary>
    /// Handles the scheduling and execution of <see cref="SoundtrackJump"/>s of the parent <see cref="Components.SoundtrackChannel"/>.
    /// </summary>
    public class ChannelSchedulerModule : ISoundtrackChannelModule
    {

        public event Action<SoundtrackSequence> OnSoundtrackSequenceScheduled;
        public event Action<SoundtrackSequence> OnSoundtrackSequenceDisengaged;
        public event Action<SoundtrackJump> OnSoundtrackJumpScheduled;
        public event Action<SoundtrackJump> OnSoundtrackJumpEngaged;
        public event Action<SoundtrackJump> OnSoundtrackJumpExecuted;
        public event Action<SoundtrackJump> OnSoundtrackJumpDisengaged;
        public event Action<SoundtrackJump> OnNextSoundtrackJump;
        public event Action OnNoNextSoundtrackJump;

        /*
         * Terminology:
         * Scheduled: Means it's ready to be engaged when possible
         * Engaged: Applied to Channel and will be executed when possible (next frame after scheduling)
         * 
         * SoundtrackSequence Flow: Scheduled -> Engaged -> Schedule Next Jump (possible loop) -> Dispose (when no next jumps)
         * SoundtrackJump Flow: Scheduled -> Engaged -> Executed -> Disposed
         */

        public SoundtrackSequence ScheduledSoundtrackSequence { get; private set; }
        public SoundtrackSequence EngagedSoundtrackSequence { get; private set; }
        public SoundtrackJump ScheduledSoundtrackJump { get; private set; }
        public SoundtrackJump EngagedSoundtrackJump { get; private set; }
        public DspTimeAudioJump? EngagedAudioJump { get; private set; }

        private readonly AudioSourceContainer _audioSourceContainer;

        private readonly ISoundtrackPlaybackEventCollector _soundtrackPlaybackEventCollector;

        private int? _currentSoundtrackSequenceIndex;
        private bool _wasTimeJumpExecuted = false;

        internal ChannelSchedulerModule(AudioSourceContainer audioSourceContainer, ISoundtrackPlaybackEventCollector eventCollector)
        {
            _audioSourceContainer = audioSourceContainer;
            _soundtrackPlaybackEventCollector = eventCollector;
        }

        void ISoundtrackChannelModule.LoadSoundtrackLayer(SoundtrackLayer soundtrackLayer) { }

        void ISoundtrackChannelModule.Update(SoundtrackFrameContext soundtrackFrameContext)
        {
            HandleJumpReengagement(soundtrackFrameContext);
            HandleSequenceEngagement(soundtrackFrameContext);
            HandleJumpEngagement(soundtrackFrameContext);
            HandleJumpExecution(soundtrackFrameContext);
        }

        internal void ScheduleSoundtrackSequence(SoundtrackSequence soundtrackSequence)
        {
            ScheduledSoundtrackSequence = soundtrackSequence;

            _soundtrackPlaybackEventCollector.AddEvent(new SoundtrackSequenceScheduledEvent(soundtrackSequence));
            OnSoundtrackSequenceScheduled?.Invoke(soundtrackSequence);
        }

        internal void ClearSoundtrackSequence()
        {
            DisengageSoundtrackSequence();
        }

        private void HandleJumpReengagement(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (EngagedSoundtrackJump is null) return;

            if (soundtrackFrameContext.EventsContainer.HasAny<PlaybackStoppedEvent, PlaybackPausedEvent, PlaybackSamplesSetEvent>() && EngagedAudioJump is not null)
            {
                DisengageAudioJump();
            }

            if (soundtrackFrameContext.EventsContainer.HasAny<PlaybackStartedEvent, PlaybackResumedEvent>())
            {
                ReengageSoundtrackJump(soundtrackFrameContext);
            }

            if (soundtrackFrameContext.EventsContainer.Has<PlaybackSamplesSetEvent>() && !soundtrackFrameContext.IsPlaybackPaused)
            {
                ReengageSoundtrackJump(soundtrackFrameContext);
            }
        }

        private void HandleSequenceEngagement(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (ScheduledSoundtrackSequence is not null && !soundtrackFrameContext.IsPlaybackPaused)
            {
                EngageScheduledSoundtrackSequence(soundtrackFrameContext);
            }

            // Engage Jump from Engaged Sequence
            if (EngagedSoundtrackSequence is not null && EngagedSoundtrackJump is null)
            {
                ScheduleNextSoundtrackJumpFromEngagedSequence(soundtrackFrameContext);
            }
        }

        private void HandleJumpEngagement(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (ScheduledSoundtrackJump is not null)
            {
                EngageScheduledSoundtrackJump(soundtrackFrameContext);
            }
        }

        private void HandleJumpExecution(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (EngagedSoundtrackJump is not null)
            {
                if (IsAudioJumpExecuting())
                    UpdateVolumeBlendForSountrackJump(soundtrackFrameContext);

                if (WasAudioJumpPointReached())
                    ExecuteSoundtrackJump();

                if (WasAudioJumpEndReached())
                    DisengageSoundtrackJump();
            }
        }

        private void EngageScheduledSoundtrackSequence(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (ScheduledSoundtrackSequence is null) return;
            if (!_audioSourceContainer.IsAudioClipLoaded) return;

            if (EngagedSoundtrackJump is not null)
            {
                DisengageSoundtrackJump();
            }

            EngagedSoundtrackSequence = ScheduledSoundtrackSequence;
            _currentSoundtrackSequenceIndex = -1;
            ScheduledSoundtrackSequence = null;
        }

        private void ScheduleNextSoundtrackJumpFromEngagedSequence(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (EngagedSoundtrackSequence is null) return;
            if (_currentSoundtrackSequenceIndex is null) return;

            var nextSoundtrackJumpIndex = EngagedSoundtrackSequence.GetNextIndexInSequence(_currentSoundtrackSequenceIndex.Value);
            if (nextSoundtrackJumpIndex is null)
            {
                DisengageSoundtrackSequence();
                return;
            }

            _currentSoundtrackSequenceIndex = nextSoundtrackJumpIndex;
            var soundtrackJump = EngagedSoundtrackSequence.SoundtrackJumps[nextSoundtrackJumpIndex.Value];

            ScheduleSoundtrackJump(soundtrackJump);
        }

        private void ScheduleSoundtrackJump(SoundtrackJump soundtrackJump)
        {
            ScheduledSoundtrackJump = soundtrackJump;

            _soundtrackPlaybackEventCollector.AddEvent(new SoundtrackJumpScheduledEvent(soundtrackJump));
            OnSoundtrackJumpScheduled?.Invoke(soundtrackJump);
        }

        private void EngageScheduledSoundtrackJump(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (ScheduledSoundtrackJump is null) return;
            if (!_audioSourceContainer.IsAudioClipLoaded) return;

            EngagedSoundtrackJump = ScheduledSoundtrackJump;
            EngageAudioJump(soundtrackFrameContext);

            ScheduledSoundtrackJump = null;
        }

        private void ReengageSoundtrackJump(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (EngagedSoundtrackJump is null) return;
            if (!_audioSourceContainer.IsAudioClipLoaded) return;

            EngageAudioJump(soundtrackFrameContext);
        }

        private void EngageAudioJump(SoundtrackFrameContext soundtrackFrameContext)
        {
            var audioClip = soundtrackFrameContext.SoundtrackLayer.AudioClip;

            int samplesUntilJump = EngagedSoundtrackJump.From.GetSamplesFrom(soundtrackFrameContext) - soundtrackFrameContext.CurrentLocalSamples;
            float secondsUntilJump = audioClip.GetMsFromSamples(samplesUntilJump) / 1000;
            double jumpTime = AudioSettings.dspTime + secondsUntilJump;

            int startOffsetSamples = EngagedSoundtrackJump.BlendSettings.GetBlendStartOffsetSamples(soundtrackFrameContext);
            if (samplesUntilJump < Mathf.Abs(startOffsetSamples))
                startOffsetSamples = -samplesUntilJump;

            float startOffsetSeconds = audioClip.GetMsFromSamples(startOffsetSamples) / 1000;

            int endOffsetSamples = EngagedSoundtrackJump.BlendSettings.GetBlendEndOffsetSamples(soundtrackFrameContext);
            float endOffsetSeconds = audioClip.GetMsFromSamples(endOffsetSamples) / 1000;

            _audioSourceContainer.CurrentAudioSource.SetScheduledEndTime(jumpTime + endOffsetSeconds);

            _audioSourceContainer.StandingByAudioSource.timeSamples = EngagedSoundtrackJump.To.GetSamplesFrom(soundtrackFrameContext) + startOffsetSamples;
            _audioSourceContainer.StandingByAudioSource.PlayScheduled(jumpTime + startOffsetSeconds);

            EngagedAudioJump = new DspTimeAudioJump(jumpTime + startOffsetSeconds, jumpTime, jumpTime + endOffsetSeconds);

            _soundtrackPlaybackEventCollector.AddEvent(new SoundtrackJumpEngagedEvent(EngagedSoundtrackJump));
            OnSoundtrackJumpEngaged?.Invoke(EngagedSoundtrackJump);
        }

        private bool IsAudioJumpExecuting()
        {
            return EngagedAudioJump.HasValue && AudioSettings.dspTime >= EngagedAudioJump.Value.JumpStartDspTime;
        }

        private void UpdateVolumeBlendForSountrackJump(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (EngagedSoundtrackJump is null) return;

            double relativeTime = AudioSettings.dspTime - EngagedAudioJump.Value.JumpPointDspTime;

            int relativeSamples = soundtrackFrameContext.SoundtrackLayer.AudioClip.GetSamplesFromMs((float)relativeTime * 1000);

            var engagedBlendMode = EngagedSoundtrackJump.BlendSettings;
            _audioSourceContainer.CurrentVolumeBlendMultiplier = engagedBlendMode.GetCurrentVolumeMultiplier(relativeSamples, soundtrackFrameContext);
            _audioSourceContainer.StandingByVolumeBlendMultiplier = engagedBlendMode.GetStandingByVolumeMultiplier(relativeSamples, soundtrackFrameContext);
        }

        /// <summary>
        /// Validates if a previously engaged <see cref="DspTimeAudioJump"/> has been reached by the <see cref="AudioSettings"/> DSP Time Scheduler.
        /// </summary>
        private bool WasAudioJumpPointReached()
        {
            return !_wasTimeJumpExecuted && EngagedAudioJump.HasValue && AudioSettings.dspTime >= EngagedAudioJump.Value.JumpPointDspTime;
        }

        private void ExecuteSoundtrackJump()
        {
            _audioSourceContainer.SwitchAudioSourcePolarity();
            _wasTimeJumpExecuted = true;

            _soundtrackPlaybackEventCollector.AddEvent(new SoundtrackJumpExecutedEvent(EngagedSoundtrackJump));
            OnSoundtrackJumpExecuted?.Invoke(EngagedSoundtrackJump);

            HandleNextSoundtrackJumpEvent();
        }

        private void HandleNextSoundtrackJumpEvent()
        {
            // Isolated event because the next soundtrack jump only gets engaged after the blend is done
            // With these events, any listeners can know if there's any upcoming SoundtrackJump from the SoundtrackSequence at the execution point
            var nextSoundtrackJumpIndex = EngagedSoundtrackSequence?.GetNextIndexInSequence(_currentSoundtrackSequenceIndex.Value);
            if (nextSoundtrackJumpIndex != null)
            {
                var nextSoundtrackJump = EngagedSoundtrackSequence.SoundtrackJumps[nextSoundtrackJumpIndex.Value];
                _soundtrackPlaybackEventCollector.AddEvent(new NextSoundtrackJumpEvent(nextSoundtrackJump));
                OnNextSoundtrackJump?.Invoke(nextSoundtrackJump);
            }
            else
            {
                _soundtrackPlaybackEventCollector.AddEvent(new NoNextSoundtrackJumpEvent());
                OnNoNextSoundtrackJump?.Invoke();
            }
        }

        private bool WasAudioJumpEndReached()
        {
            return EngagedAudioJump.HasValue && AudioSettings.dspTime >= EngagedAudioJump.Value.JumpEndDspTime;
        }

        private void DisengageSoundtrackSequence()
        {
            _soundtrackPlaybackEventCollector.AddEvent(new SoundtrackSequenceDisengagedEvent(EngagedSoundtrackSequence));
            OnSoundtrackSequenceDisengaged?.Invoke(EngagedSoundtrackSequence);

            _currentSoundtrackSequenceIndex = null;
            EngagedSoundtrackSequence = null;

            if (EngagedSoundtrackJump is not null) DisengageSoundtrackJump();
        }

        private void DisengageSoundtrackJump()
        {
            _soundtrackPlaybackEventCollector.AddEvent(new SoundtrackJumpDisengagedEvent(EngagedSoundtrackJump));
            OnSoundtrackJumpDisengaged?.Invoke(EngagedSoundtrackJump);

            EngagedSoundtrackJump = null;
            _wasTimeJumpExecuted = false;

            if (EngagedAudioJump is not null) DisengageAudioJump();
        }

        private void DisengageAudioJump()
        {
            EngagedAudioJump = null;
            _wasTimeJumpExecuted = false;
            _audioSourceContainer.CurrentAudioSource.SetScheduledEndTime(double.MaxValue); // Workaround. A better solution would be to cancel the schedule, but not available...
            _audioSourceContainer.StandingByAudioSource.Stop();

            _audioSourceContainer.CurrentVolumeBlendMultiplier = 1f;
            _audioSourceContainer.StandingByVolumeBlendMultiplier = 0f;
        }
    }
}
