using skner.Soundtrack.Interfaces;
using skner.Soundtrack.Models;

namespace skner.Soundtrack.Services.Interfaces
{
    /// <summary>
    /// Defines a collector of <see cref="ISoundtrackPlaybackEvent"/>s. It's passed to <see cref="ISoundtrackChannelModule"/>s so they can register events throughout processing. 
    /// <para></para>
    /// These events are then flushed to the next frame on a new <see cref="SoundtrackFrameContext"/>.
    /// </summary>
    public interface ISoundtrackPlaybackEventCollector
    {
        void AddEvent(ISoundtrackPlaybackEvent e);
    }
}
