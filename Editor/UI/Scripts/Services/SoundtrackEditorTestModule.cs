using skner.Soundtrack.Components;
using skner.Soundtrack.Extensions;
using skner.Soundtrack.Interfaces;
using skner.Soundtrack.Models;
using System.Linq;

namespace skner.Soundtrack.Editor.Services
{
    /// <summary>
    /// A fake channel module that is listening to the main <see cref="SoundtrackChannel"/> when the <see cref="SoundtrackPlayer"/> is being tested in the Editor, 
    /// so it can update all the Visual Elements with the real-time <see cref="SoundtrackFrameContext"/>.
    /// </summary>
    public class SoundtrackEditorTestModule : ISoundtrackChannelModule
    {

        private readonly TimelinePlayheadContainer _timelinePlayheadContainer;
        private readonly SoundtrackSequenceList _soundtrackSequenceList;
        private readonly SoundtrackJumpList _soundtrackJumpList;
        private readonly SoundtrackFrameContextInspector _soundtrackFrameContextInspector;
        private readonly SoundtrackJumpTimeline _soundtrackJumpTimeline;
        private readonly SoundtrackPlaybackEventsInspector _soundtrackPlaybackEventsInspector;
        private readonly SoundtrackPlaybackToolbar _soundtrackPlaybackToolbar;

        public SoundtrackEditorTestModule(TimelinePlayheadContainer timelinePlayheadContainer, SoundtrackSequenceList soundtrackSequenceList, SoundtrackJumpList soundtrackJumpList,
            SoundtrackFrameContextInspector soundtrackFrameContextInspector, SoundtrackJumpTimeline soundtrackJumpTimeline, SoundtrackPlaybackEventsInspector soundtrackPlaybackEventsInspector, 
            SoundtrackPlaybackToolbar soundtrackPlaybackToolbar)
        {
            _timelinePlayheadContainer = timelinePlayheadContainer;
            _soundtrackSequenceList = soundtrackSequenceList;
            _soundtrackJumpList = soundtrackJumpList;
            _soundtrackFrameContextInspector = soundtrackFrameContextInspector;
            _soundtrackJumpTimeline = soundtrackJumpTimeline;
            _soundtrackPlaybackEventsInspector = soundtrackPlaybackEventsInspector;
            _soundtrackPlaybackToolbar = soundtrackPlaybackToolbar;
        }

        public void LoadSoundtrackLayer(SoundtrackLayer soundtrackLayer) { }

        public void Update(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (soundtrackFrameContext.EventsContainer.HasAny<SoundtrackSequenceDisengagedEvent, NoNextSoundtrackJumpEvent>())
            {
                _soundtrackSequenceList.DisengageSoundtrackSequence();
                _soundtrackJumpList.OnSoundtrackJumpDisengaged();
            }

            if (soundtrackFrameContext.EventsContainer.Has<PlaybackFinishedEvent>())
            {
                _soundtrackPlaybackToolbar.SetPlayPauseValue(false);
            }

            if (soundtrackFrameContext.EventsContainer.TryGet<NextSoundtrackJumpEvent>(out var nextSoundtrackJumpEvent))
            {
                _soundtrackJumpList.OnSoundtrackJumpEngage(nextSoundtrackJumpEvent.Data);
            }

            if (soundtrackFrameContext.EventsContainer.TryGet<SoundtrackJumpEngagedEvent>(out var soundtrackJumpEngagedEvent))
            {
                _soundtrackJumpList.OnSoundtrackJumpEngage(soundtrackJumpEngagedEvent.Data);
            }

            if (soundtrackFrameContext.IsPlaybackPlaying)
            {
                _timelinePlayheadContainer.SetCurrentPlayheadPosition(soundtrackFrameContext.CurrentLocalSamples, alpha: 1f, bypassSnapping: true);
                _timelinePlayheadContainer.SetStandbyPlayheadPosition(soundtrackFrameContext.StandbyLocalSamples, alpha: soundtrackFrameContext.StandbyVolume * 2f);
            }
            else
            {
                _timelinePlayheadContainer.SetCurrentPlayheadPosition(soundtrackFrameContext.CurrentLocalSamples, bypassSnapping: true);
                _timelinePlayheadContainer.SetStandbyPlayheadPosition(soundtrackFrameContext.StandbyLocalSamples);
            }

            _soundtrackFrameContextInspector.UpdateContextInspector(soundtrackFrameContext);
            _soundtrackJumpTimeline.UpdateElementsWithContext(soundtrackFrameContext);

            var eventsLastFrame = soundtrackFrameContext.EventsContainer.GetAll();
            if (eventsLastFrame.Any())
            {
                var currentSeconds = soundtrackFrameContext.SoundtrackLayer.AudioClip.GetSecondsFromSamples(soundtrackFrameContext.CurrentLocalSamples);
                _soundtrackPlaybackEventsInspector.AddEvents(currentSeconds, eventsLastFrame.ToArray());
            }
        }

        public void Refresh(SoundtrackFrameContext soundtrackFrameContext)
        {
            _timelinePlayheadContainer.SetCurrentPlayheadPosition(soundtrackFrameContext.CurrentLocalSamples, bypassSnapping: true);
            _timelinePlayheadContainer.SetStandbyPlayheadPosition(soundtrackFrameContext.StandbyLocalSamples);
            _soundtrackFrameContextInspector.UpdateContextInspector(soundtrackFrameContext, forceMetronomeUpdate: true);
            _soundtrackJumpTimeline.UpdateElementsWithContext(soundtrackFrameContext);
        }

    }
}
