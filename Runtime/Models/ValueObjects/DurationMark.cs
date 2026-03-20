using skner.Soundtrack.Enums;
using skner.Soundtrack.Extensions;
using System;
using UnityEngine;

namespace skner.Soundtrack.Models
{

    /// <summary>
    /// Represents a duration of time for audio processing operations.
    /// </summary>
    [Serializable]
    public struct DurationMark
    {

        /// <summary>
        /// Specifies how the time value should be interpreted relative to the current playback state.
        /// </summary>
        public DurationReference DurationReference;

        /// <summary>
        /// The numeric value of the duration mark. Interpretation depends on <see cref="DurationReference"/> and <see cref="Unit"/>.
        /// </summary>
        [Min(0)]
        public float Value;

        /// <summary>
        /// The unit of measurement for the <see cref="Value"/>.
        /// Determines whether the value represents seconds, samples, beats, or measures.
        /// </summary>
        public TimeUnit Unit;

        public DurationMark(DurationReference durationReference, float value, TimeUnit unit)
        {
            DurationReference = durationReference;
            Value = value;
            Unit = unit;
        }

        public readonly int GetSamplesFrom(SoundtrackLayer soundtrackLayer)
        {
            return DurationReference switch
            {
                DurationReference.None => 0,
                DurationReference.Over => ConvertValueToSamples(soundtrackLayer),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        public readonly int GetSamplesFrom(SoundtrackFrameContext soundtrackFrameContext)
        {
            return DurationReference switch
            {
                DurationReference.None => 0,
                DurationReference.Over => ConvertValueToSamples(soundtrackFrameContext.SoundtrackLayer),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private readonly int ConvertValueToSamples(SoundtrackLayer soundtrackLayer)
        {
            return Unit switch
            {
                TimeUnit.PcmSample => (int)Value,
                TimeUnit.Second => Mathf.RoundToInt(soundtrackLayer.SamplesPerSecond * Value),
                TimeUnit.Beat => soundtrackLayer.SamplesPerBeat * (int)Value,
                TimeUnit.Measure => soundtrackLayer.SamplesPerMeasure * (int)Value,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        public static bool operator ==(DurationMark a, DurationMark b)
        {
            return a.DurationReference == b.DurationReference && a.Value == b.Value && a.Unit == b.Unit;
        }

        public static bool operator !=(DurationMark a, DurationMark b)
        {
            return !(a == b);
        }

        public readonly override bool Equals(object obj)
        {
            return obj is DurationMark mark &&
                   DurationReference == mark.DurationReference &&
                   Value == mark.Value &&
                   Unit == mark.Unit;
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(DurationReference, Value, Unit);
        }

        public readonly override string ToString()
        {
            return DurationReference switch
            {
                DurationReference.None => $"None",
                DurationReference.Over => Value switch
                {
                    1f => $"1 {Unit.ToUnitName(isSingular: true)}",
                    _ => $"{FormatValue(Value)} {Unit.ToUnitName(isSingular: false)}"
                },
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private readonly string FormatValue(float value)
        {
            // Remove unnecessary decimal places
            return value % 1 == 0 ? ((int)value).ToString() : value.ToString("0.##");
        }

    }
}
