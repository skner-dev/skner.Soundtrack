using System;

namespace skner.Soundtrack.Enums
{
    /// <summary>
    /// Defines how a specific <see cref="TimeUnit"/> is positioned relative to the current playback frame.
    /// </summary>
    [Serializable]
    public enum TimeReference
    {
        /// <summary>Occurs immediately at the current playback position.</summary>
        Instantly,

        /// <summary>Occurs after a relative offset from the current playback position.</summary>
        In,

        /// <summary>Occurs at a specific absolute time.</summary>
        At,

        /// <summary>Occurs at the next logical boundary (e.g., next beat or measure) according to <see cref="TimeUnit"/>.</summary>
        Next
    }
}
