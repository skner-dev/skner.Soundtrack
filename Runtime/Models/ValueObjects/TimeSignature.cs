using System;

namespace skner.Soundtrack.Models
{
    /// <summary>
    /// Represents a musical time signature with a fixed denominator of 4 (quarter-note beat).
    /// Only the number of beats per measure is configurable.
    /// </summary>
    /// <remarks>
    /// This type intentionally models a restricted form of a time signature (e.g. 3/4, 4/4, 5/4).
    /// Time signatures with other denominators (e.g. 6/8, 7/16) are not supported by design.
    /// </remarks>
    [Serializable]
    public struct TimeSignature
    {

        /// <summary>The number of quarter-note beats in a single measure.</summary>
        public int BeatsPerMeasure;

        public static TimeSignature Create(int beatsPerMeasure) => new() { BeatsPerMeasure = beatsPerMeasure };

        public static bool operator ==(TimeSignature a, TimeSignature b)
        {
            return a.BeatsPerMeasure == b.BeatsPerMeasure;
        }

        public static bool operator !=(TimeSignature a, TimeSignature b)
        {
            return !(a == b);
        }

        public readonly override bool Equals(object obj)
        {
            return obj is TimeSignature timeSignature && BeatsPerMeasure == timeSignature.BeatsPerMeasure;
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(BeatsPerMeasure);
        }

        public readonly override string ToString()
        {
            return $"{BeatsPerMeasure}/4";
        }

    }
}