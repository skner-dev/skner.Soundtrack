using System;
using UnityEngine;

namespace skner.Soundtrack.Models
{
    /// <summary>
    /// A layer of a <see cref="SoundtrackClip"/> which holds a particular <see cref="UnityEngine.AudioClip"/> and its metadata.
    /// </summary>
    [Serializable]
    public class SoundtrackLayer : SoundtrackEntity
    {

        public AudioClip AudioClip;

        [Min(1)]
        public float Bpm;

        /// <summary>
        /// The offset in which the clip should start. Used to skip empty silence at the beginning of audio clips.
        /// </summary>
        public DurationMark StartOffset;

        public TimeSignature TimeSignature;

        public int SamplesPerBeat => AudioClip != null ? Mathf.RoundToInt(60f / Bpm * AudioClip.frequency) : 0;
        public int SamplesPerMeasure => SamplesPerBeat * TimeSignature.BeatsPerMeasure;
        public int SamplesPerSecond => AudioClip != null ? AudioClip.frequency : 0;
        public float SecondsPerBeat => AudioClip != null ? 60f / Bpm : 0;
        public float SecondsPerMeasure => SecondsPerBeat * TimeSignature.BeatsPerMeasure;
        public int StartOffsetSamples => StartOffset.GetSamplesFrom(this);

    }
}
