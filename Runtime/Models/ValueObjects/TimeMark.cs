using skner.Soundtrack.Enums;
using skner.Soundtrack.Extensions;
using System;
using UnityEngine;

namespace skner.Soundtrack.Models
{

    /// <summary>
    /// Represents a specific point in time within an audio playback context.
    /// </summary>
    [Serializable]
    public struct TimeMark
    {

        /// <summary>
        /// Specifies how the time value should be interpreted relative to the current playback state.
        /// </summary>
        public TimeReference TimeReference;

        /// <summary>
        /// The numeric value of the time mark. Interpretation depends on <see cref="TimeReference"/> and <see cref="Unit"/>.
        /// </summary>
        public float Value;

        /// <summary>
        /// The unit of measurement for the <see cref="Value"/>.
        /// Determines whether the value represents seconds, samples, beats, or measures.
        /// </summary>
        public TimeUnit Unit;

        public TimeMark(TimeReference timeReference, float value, TimeUnit unit)
        {
            TimeReference = timeReference;
            Value = value;
            Unit = unit;
        }

        /// <summary>
        /// Extracts an absolute sample position within the given playback context.
        /// </summary>
        /// <param name="soundtrackFrameContext"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public readonly int GetSamplesFrom(SoundtrackFrameContext soundtrackFrameContext)
        {
            return TimeReference switch
            {
                TimeReference.Instantly => soundtrackFrameContext.CurrentLocalSamples,
                TimeReference.In => soundtrackFrameContext.CurrentLocalSamples + ConvertValueToSamples(soundtrackFrameContext),
                TimeReference.At => ConvertValueToSamples(soundtrackFrameContext) + soundtrackFrameContext.SoundtrackLayer.StartOffsetSamples,
                TimeReference.Next => CalculateNextBoundarySamples(soundtrackFrameContext),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private readonly int ConvertValueToSamples(SoundtrackFrameContext soundtrackFrameContext)
        {
            return Unit switch
            {
                TimeUnit.PcmSample => (int)Value,
                TimeUnit.Second => Mathf.RoundToInt(soundtrackFrameContext.SoundtrackLayer.SamplesPerSecond * Value),
                TimeUnit.Beat => soundtrackFrameContext.SoundtrackLayer.SamplesPerBeat * (int)Value,
                TimeUnit.Measure => soundtrackFrameContext.SoundtrackLayer.SamplesPerMeasure * (int)Value,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private readonly int CalculateNextBoundarySamples(SoundtrackFrameContext soundtrackFrameContext)
        {
            return Unit switch
            {
                TimeUnit.PcmSample => soundtrackFrameContext.CurrentLocalSamples + 1,
                TimeUnit.Second => soundtrackFrameContext.CurrentLocalSamples + soundtrackFrameContext.SamplesUntilNextSecond,
                TimeUnit.Beat => soundtrackFrameContext.CurrentLocalSamples + soundtrackFrameContext.SamplesUntilNextBeat,
                TimeUnit.Measure => soundtrackFrameContext.CurrentLocalSamples + soundtrackFrameContext.SamplesUntilNextMeasure,
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        public static bool operator ==(TimeMark a, TimeMark b)
        {
            return a.TimeReference == b.TimeReference && a.Value == b.Value && a.Unit == b.Unit;
        }

        public static bool operator !=(TimeMark a, TimeMark b)
        {
            return !(a == b);
        }

        public readonly override bool Equals(object obj)
        {
            return obj is TimeMark mark &&
                   TimeReference == mark.TimeReference &&
                   Value == mark.Value &&
                   Unit == mark.Unit;
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(TimeReference, Value, Unit);
        }

        public readonly override string ToString()
        {
            return TimeReference switch
            {
                TimeReference.Instantly => "instantly",

                TimeReference.In => Value switch
                {
                    1f => $"1 {Unit.ToUnitName(isSingular: true)}",
                    _ => $"{FormatValue(Value)} {Unit.ToUnitName(isSingular: false)}"
                },

                TimeReference.At => Value switch
                {
                    1f => $"{Unit.ToUnitName(isSingular: true)} 1",
                    _ => $"{Unit.ToUnitName(isSingular: true)} {FormatValue(Value)}"
                },

                TimeReference.Next => $"next {Unit.ToUnitName(isSingular: true)}",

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
