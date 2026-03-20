using skner.Soundtrack.Enums;
using System;
using UnityEngine;

namespace skner.Soundtrack.Models
{
    /// <summary>
    /// Defines the fade-in and fade-out transition settings for an audio transition. 
    /// </summary>
    [Serializable]
    public struct BlendSettings
    {
        /// <summary>
        /// The duration over which the audio fades in when transitioning to the new position.
        /// </summary>
        public DurationMark FadeInDuration;

        /// <summary>
        /// The duration over which the audio fades out when leaving the current position.
        /// </summary>
        public DurationMark FadeOutDuration;

        public readonly int GetBlendStartOffsetSamples(SoundtrackFrameContext soundtrackFrameContext) => 0 - FadeInDuration.GetSamplesFrom(soundtrackFrameContext);
        public readonly int GetBlendEndOffsetSamples(SoundtrackFrameContext soundtrackFrameContext) => 0 + FadeOutDuration.GetSamplesFrom(soundtrackFrameContext);

        public readonly float GetCurrentVolumeMultiplier(int relativeSamples, SoundtrackFrameContext soundtrackFrameContext)
        {
            float fadeRatio = GetFadeRatio(relativeSamples, soundtrackFrameContext);

            if (relativeSamples < 0)
                return Mathf.Lerp(1, 0, fadeRatio);
            else
                return Mathf.Lerp(0, 1, fadeRatio);
        }

        public readonly float GetStandingByVolumeMultiplier(int relativeSamples, SoundtrackFrameContext soundtrackFrameContext)
        {
            float fadeRatio = GetFadeRatio(relativeSamples, soundtrackFrameContext);

            if (relativeSamples >= 0)
                return Mathf.Lerp(1, 0, fadeRatio);
            else
                return Mathf.Lerp(0, 1, fadeRatio);
        }

        private readonly float GetFadeRatio(int relativeSamples, SoundtrackFrameContext soundtrackFrameContext)
        {
            int fadeStartSamples = 0 - FadeInDuration.GetSamplesFrom(soundtrackFrameContext);

            int fadeEndSamples = 0 + FadeOutDuration.GetSamplesFrom(soundtrackFrameContext);

            float fadeRatio = (float)(relativeSamples - fadeStartSamples) / (-fadeStartSamples + fadeEndSamples);
            return Mathf.Clamp01(fadeRatio);
        }

        public static bool operator ==(BlendSettings a, BlendSettings b)
        {
            return a.FadeInDuration == b.FadeInDuration && a.FadeOutDuration == b.FadeOutDuration;
        }

        public static bool operator !=(BlendSettings a, BlendSettings b)
        {
            return !(a == b);
        }

        public readonly override string ToString()
        {
            if ((FadeInDuration.Value == 0 || FadeInDuration.DurationReference == DurationReference.None) && (FadeOutDuration.Value == 0 || FadeOutDuration.DurationReference == DurationReference.None))
                return "Snap";
            else
                return $"Fade [{FadeInDuration}, {FadeOutDuration}]";
        }

        public readonly override bool Equals(object obj)
        {
            return obj is BlendSettings blendMode && FadeInDuration == blendMode.FadeInDuration && FadeOutDuration == blendMode.FadeInDuration;
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(FadeInDuration, FadeOutDuration);
        }
    }

}
