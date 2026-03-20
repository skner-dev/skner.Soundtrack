using System;
using UnityEngine;

namespace skner.Soundtrack.Samples.SimpleRhythmGame
{
    [Serializable]
    public struct GameNote
    {
        [Range(0, 3)]
        public int Track;
        public float BeatPosition;

        public readonly override bool Equals(object obj)
        {
            return obj is GameNote note && Track == note.Track && BeatPosition == note.BeatPosition;
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(Track, BeatPosition);
        }
    }
}
