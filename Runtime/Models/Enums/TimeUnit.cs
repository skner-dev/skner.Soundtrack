using System;

namespace skner.Soundtrack.Enums
{
    /// <summary>
    /// Units of time used to specify the magnitude of timing values.
    /// </summary>
    [Serializable]
    public enum TimeUnit
    {
        /// <summary>Represents time in seconds.</summary>
        Second,

        /// <summary>Represents time in PCM audio samples.</summary>
        PcmSample,

        /// <summary>Represents time in musical beats.</summary>
        Beat,

        /// <summary>Represents time in musical measures.</summary>
        Measure
    }
}
