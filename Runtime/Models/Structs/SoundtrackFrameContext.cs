using System;
using UnityEngine;

namespace skner.Soundtrack.Models
{
    /// <summary>
    /// Holds contextual information about the current audio frame of a <see cref="Models.SoundtrackLayer"/>.
    /// <para></para>
    /// Can be used to calculate absolute time positions when provided to relative audio positions (<see cref="TimeMark"/>) or durations (<see cref="DurationMark"/>).
    /// </summary>
    [Serializable]
    public struct SoundtrackFrameContext
    {

        public SoundtrackClip SoundtrackClip;
        public SoundtrackLayer SoundtrackLayer;

        public SoundtrackPlaybackEventContainer EventsContainer;

        public int CurrentLocalSamples;
        public int StandbyLocalSamples;
        public readonly int OffsetLocalSamples => CurrentLocalSamples - SoundtrackLayer.StartOffsetSamples;

        public float CurrentLocalSeconds;
        public float StandbyLocalSeconds;

        public float CurrentVolume;
        public float StandbyVolume;

        public double CurrentDspTime;
        public bool IsAudioClipLoaded;
        public bool IsPlaybackPlaying;
        public bool IsPlaybackPaused;
        public bool HasPlaybackStarted;
        public bool HasPlaybackFinished;

        /// <remarks>Starts at 0.</remarks>
        public readonly int CurrentBeat => Mathf.FloorToInt((float)OffsetLocalSamples / SoundtrackLayer.SamplesPerBeat);

        /// <remarks>Starts at 0.</remarks>
        public readonly int CurrentMeasure => Mathf.FloorToInt((float)OffsetLocalSamples / SoundtrackLayer.SamplesPerMeasure);

        /// <remarks>Starts at 0.</remarks>
        public readonly int CurrentMetronome
        {
            get
            {
                int totalBeats = Mathf.Max(0, Mathf.FloorToInt((float)OffsetLocalSamples / SoundtrackLayer.SamplesPerBeat));
                return (totalBeats % SoundtrackLayer.TimeSignature.BeatsPerMeasure);
            }
        }

        public readonly int SamplesForNextSecond => SoundtrackLayer.SamplesPerSecond * (Mathf.RoundToInt(CurrentLocalSeconds) + 1) + SoundtrackLayer.StartOffset.GetSamplesFrom(this);
        public readonly int SamplesForNextBeat => SoundtrackLayer.SamplesPerBeat * (CurrentBeat + 1) + SoundtrackLayer.StartOffset.GetSamplesFrom(this);
        public readonly int SamplesForNextMeasure => SoundtrackLayer.SamplesPerMeasure * (CurrentMeasure + 1) + SoundtrackLayer.StartOffset.GetSamplesFrom(this);

        public readonly int SamplesUntilNextSecond => SamplesForNextSecond - CurrentLocalSamples;
        public readonly int SamplesUntilNextBeat => SamplesForNextBeat - CurrentLocalSamples;
        public readonly int SamplesUntilNextMeasure
        {
            get
            {
                int nextMeasureCount = CurrentMeasure + 1;
                int nextMeasureStart = nextMeasureCount * SoundtrackLayer.SamplesPerMeasure + SoundtrackLayer.StartOffset.GetSamplesFrom(this);
                return nextMeasureStart - CurrentLocalSamples;
            }
        }

    }
}
