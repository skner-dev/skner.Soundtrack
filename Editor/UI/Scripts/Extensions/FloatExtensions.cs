using UnityEngine;

namespace skner.Soundtrack.Editor.Extensions
{
    public static class FloatExtensions
    {

        /// <summary>
        /// Formats the <paramref name="seconds"/> into a string with an optional <paramref name="format"/>.
        /// </summary>
        /// <param name="seconds"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public static string FormatSeconds(this float seconds, string format = "{0:D2}:{1:D2}.{2:D3}")
        {
            int totalSeconds = Mathf.FloorToInt(seconds);
            int minutes = totalSeconds / 60;
            int secs = totalSeconds % 60;
            int millis = Mathf.FloorToInt((seconds - totalSeconds) * 1000);

            return string.Format(format, minutes, secs, millis);
        }

    }
}
