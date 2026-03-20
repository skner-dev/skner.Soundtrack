using System;
using System.Collections.Generic;

namespace skner.Soundtrack.Models
{
    /// <summary>
    /// Represents a sequence of <see cref="SoundtrackJump"/>s with a optional flexible loop range defined by a <see cref="SequenceLoop"/>.
    /// </summary>
    [Serializable]
    public class SoundtrackSequence : SoundtrackEntity
    {

        public SequenceLoop Loop;

        public List<SoundtrackJump> SoundtrackJumps;

        /// <returns>The next index in the sequece or <see langword="null"/> if the sequence has ended.</returns>
        public int? GetNextIndexInSequence(int previousIndex)
        {
            if (SoundtrackJumps == null || SoundtrackJumps.Count == 0) return null;
            if (Loop.StartIndex < 0 || Loop.StartIndex >= SoundtrackJumps.Count) return null;

            int nextIndex = previousIndex + 1;

            var isNextIndexStartOfLoop = nextIndex >= SoundtrackJumps.Count;

            if (isNextIndexStartOfLoop)
                return Loop.Enabled ? Loop.StartIndex : null;

            return nextIndex;
        }

        public override string ToString()
        {
            return Loop.Enabled ? $"Looped sequence of {SoundtrackJumps.Count} jumps" : $"Sequence of {SoundtrackJumps.Count} jumps";
        }

    }
}
