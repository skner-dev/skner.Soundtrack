using skner.Soundtrack.Components;
using skner.Soundtrack.Models;

namespace skner.Soundtrack.Interfaces
{
    /// <summary>
    /// The interface for any module used by <see cref="SoundtrackChannel"/>.
    /// </summary>
    internal interface ISoundtrackChannelModule
    {
        /// <summary>
        /// Loads the provided <paramref name="soundtrackLayer"/>. 
        /// </summary>
        /// <remarks>
        /// This is called when a <see cref="SoundtrackChannel"/> loads a new <see cref="SoundtrackLayer"/>.
        /// </remarks>
        /// <param name="soundtrackLayer"></param>
        void LoadSoundtrackLayer(SoundtrackLayer soundtrackLayer);

        /// <summary>
        /// Updates the module's execution with the provided <paramref name="soundtrackFrameContext"/>.
        /// </summary>
        /// <remarks>
        /// This is called in every <see cref="SoundtrackChannel"/>'s FixedUpdate cycle.
        /// </remarks>
        /// <param name="soundtrackFrameContext"></param>
        void Update(SoundtrackFrameContext soundtrackFrameContext);
    }
}
