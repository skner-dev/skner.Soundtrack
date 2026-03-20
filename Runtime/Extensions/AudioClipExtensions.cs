using UnityEngine;

namespace skner.Soundtrack.Extensions
{
    public static class AudioClipExtensions
    {

        public static int GetSamplesFromMs(this AudioClip audioClip, float milseconds)
        {
            if (audioClip == null) return 0;

            return Mathf.RoundToInt(milseconds / 1000 * audioClip.frequency);
        }

        public static float GetMsFromSamples(this AudioClip audioClip, float samples)
        {
            if (audioClip == null) return 0;

            if (samples > audioClip.samples) samples = audioClip.samples;

            return samples / audioClip.frequency * 1000;
        }

        public static int GetSamplesFromSeconds(this AudioClip audioClip, float seconds)
        {
            if (audioClip == null) return 0;

            return Mathf.RoundToInt(seconds * audioClip.frequency);
        }

        public static float GetSecondsFromSamples(this AudioClip audioClip, float samples)
        {
            if (audioClip == null) return 0;

            if (samples > audioClip.samples) samples = audioClip.samples;

            return samples / audioClip.frequency;
        }
    }
}