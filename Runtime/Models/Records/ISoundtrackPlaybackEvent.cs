namespace skner.Soundtrack.Models
{
    /// <summary>
    /// A marker interface that defines a soundtrack playback event.
    /// </summary>
    /// <remarks>
    /// A soundtrack playback event is a strongly typed occurance that is attached to the <see cref="SoundtrackFrameContext"/> 
    /// when key actions occur that could be of use to other modules or external components.
    /// </remarks>
    public interface ISoundtrackPlaybackEvent
    {
        string EventDescription { get; }
    }
}
