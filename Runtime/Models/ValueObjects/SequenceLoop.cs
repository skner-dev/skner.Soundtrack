using System;
using UnityEngine;
namespace skner.Soundtrack.Models
{
    /// <summary>
    /// Represents a flexible loop range, defined by a variable start index.
    /// </summary>
    [Serializable]
    public struct SequenceLoop
    {
        
        /// <summary>
        /// Determines if the loop is enabled or not.
        /// </summary>
        public bool Enabled;

        /// <summary>
        /// The index that marks the start of the loop.
        /// </summary>
        [Min(0)]
        public int StartIndex;

        public SequenceLoop(bool enabled, int startIndex)
        {
            Enabled = enabled;
            StartIndex = startIndex;
        }

        public static bool operator ==(SequenceLoop a, SequenceLoop b)
        {
            return a.Enabled == b.Enabled && a.StartIndex == b.StartIndex;
        }

        public static bool operator !=(SequenceLoop a, SequenceLoop b)
        {
            return !(a == b);
        }

        public readonly override bool Equals(object obj)
        {
            return obj is SequenceLoop sequenceLoop &&
                   Enabled == sequenceLoop.Enabled &&
                   StartIndex == sequenceLoop.StartIndex;
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(Enabled, StartIndex);
        }

    }
}
