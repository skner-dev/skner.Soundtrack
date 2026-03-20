using skner.Soundtrack.Enums;
using System;

namespace skner.Soundtrack.Models
{
    /// <summary>
    /// Defines an audio transition that allows jumping from one time position to another within the same audio clip.
    /// </summary>
    [Serializable]
    public class SoundtrackJump : SoundtrackEntity, IEquatable<SoundtrackJump>
    {

        /// <summary>
        /// The source time position where this jump can be triggered from.
        /// </summary>
        public TimeMark From;

        /// <summary>
        /// The destination time position where playback will continue after the jump.
        /// </summary>
        public TimeMark To;

        /// <summary>
        /// The transition settings that control how the audio crossfades during the jump.
        /// </summary>
        public BlendSettings BlendSettings;

        public override string ToString()
        {
            var timeReference = From.TimeReference != TimeReference.Next ? $"{From.TimeReference.ToString().ToLower()} " : "in the ";
            return $"Jump to {To} {timeReference}{From}";
        }

        public override bool Equals(object obj) => Equals(obj as SoundtrackJump);

        public bool Equals(SoundtrackJump other)
        {
            return other is not null && Name == other.Name && From == other.From && To == other.To && BlendSettings == other.BlendSettings;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, From, To, BlendSettings);
        }

    }
}
