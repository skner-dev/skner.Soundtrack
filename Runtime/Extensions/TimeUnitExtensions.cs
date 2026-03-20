using skner.Soundtrack.Enums;
using System;

namespace skner.Soundtrack.Extensions
{
    public static class TimeUnitExtensions
    {

        /// <summary>
        /// Gets a friendly string of the given <paramref name="timeUnit"/>.
        /// </summary>
        /// <param name="timeUnit"></param>
        /// <param name="isSingular"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static string ToUnitName(this TimeUnit timeUnit, bool isSingular)
        {
            return timeUnit switch
            {
                TimeUnit.Second => isSingular ? "second" : "seconds",
                TimeUnit.Beat => isSingular ? "beat" : "beats",
                TimeUnit.Measure => isSingular ? "measure" : "measures",
                TimeUnit.PcmSample => isSingular ? "sample" : "samples",
                _ => throw new ArgumentOutOfRangeException()
            };
        }

    }
}
