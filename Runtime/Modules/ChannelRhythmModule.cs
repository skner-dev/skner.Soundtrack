using skner.Soundtrack.Interfaces;
using skner.Soundtrack.Models;
using skner.Soundtrack.Services.Interfaces;
using System;

namespace skner.Soundtrack.Modules
{
    /// <summary>
    /// Handles the rhythm of the parent <see cref="Components.SoundtrackChannel"/>.
    /// </summary>
    public class ChannelRhythmModule : ISoundtrackChannelModule
    {

        public event Action<int> OnBeat;
        public event Action<int> OnMetronome;
        public event Action<int> OnMeasure;

        private readonly ISoundtrackPlaybackEventCollector _soundtrackPlaybackEventCollector;

        private SoundtrackFrameContext? _previousSoundtrackFrameContext;

        internal ChannelRhythmModule(ISoundtrackPlaybackEventCollector soundtrackPlaybackEventCollector)
        {
            _soundtrackPlaybackEventCollector = soundtrackPlaybackEventCollector;
        }

        void ISoundtrackChannelModule.LoadSoundtrackLayer(SoundtrackLayer soundtrackLayer) { }

        void ISoundtrackChannelModule.Update(SoundtrackFrameContext soundtrackFrameContext)
        {
            var wasNextBeatReached = WasNextBeatReached(soundtrackFrameContext);

            if (wasNextBeatReached)
            {
                _soundtrackPlaybackEventCollector.AddEvent(new RhythmBeatEvent(soundtrackFrameContext.CurrentBeat));
                OnBeat?.Invoke(soundtrackFrameContext.CurrentBeat);
                _soundtrackPlaybackEventCollector.AddEvent(new RhythmMetronomeEvent(soundtrackFrameContext.CurrentMetronome));
                OnMetronome?.Invoke(soundtrackFrameContext.CurrentMetronome);

                if (soundtrackFrameContext.CurrentMetronome == 0)
                {
                    _soundtrackPlaybackEventCollector.AddEvent(new RhythmMeasureEvent(soundtrackFrameContext.CurrentMeasure));
                    OnMeasure?.Invoke(soundtrackFrameContext.CurrentMeasure);
                }
            }

            _previousSoundtrackFrameContext = soundtrackFrameContext;
        }

        private bool WasNextBeatReached(SoundtrackFrameContext soundtrackFrameContext)
        {
            if (soundtrackFrameContext.HasPlaybackStarted && soundtrackFrameContext.IsPlaybackPlaying)
            {
                var previousSamplesForNextBeat = _previousSoundtrackFrameContext?.SamplesForNextBeat ?? 0;

                if (soundtrackFrameContext.CurrentLocalSamples > previousSamplesForNextBeat)
                {
                    return true;
                }
            }
            else if (soundtrackFrameContext.HasPlaybackStarted && soundtrackFrameContext.HasPlaybackFinished)
            {
                // Last beat when song ends
                return true;
            }

            return false;
        }

    }
}
