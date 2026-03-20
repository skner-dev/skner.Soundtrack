using System;

namespace skner.Soundtrack.Enums
{
    /// <summary>
    /// Defines how a <see cref="TimeUnit"/> is interpreted relative to the current playback frame.
    /// </summary>
    [Serializable]
    public enum DurationReference
    {
        /// <summary>No duration.</summary>
        None,

        /// <summary>The duration spans over a period of time.</summary>
        Over
    }
}
