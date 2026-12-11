namespace skner.Soundtrack.Models
{

    public abstract record SoundtrackPlaybackEvent() : ISoundtrackPlaybackEvent
    {
#if UNITY_EDITOR
        public string EventDescription => $"{UnityEditor.ObjectNames.NicifyVariableName(this.GetType().Name[..^5])}";
#else
        public string EventDescription => this.GetType().Name[..^5];
#endif
    };

    public abstract record SoundtrackPlaybackEvent<TData>(TData Data) : ISoundtrackPlaybackEvent
    {
#if UNITY_EDITOR
        public string EventDescription => $"{UnityEditor.ObjectNames.NicifyVariableName(this.GetType().Name[..^5])}: {Data}";
#else
        public string EventDescription => $"{this.GetType().Name[..^5]}: {Data}";
#endif
    };

    public record PlaybackStartedEvent : SoundtrackPlaybackEvent;
    public record PlaybackResumedEvent : SoundtrackPlaybackEvent;
    public record PlaybackPausedEvent : SoundtrackPlaybackEvent;
    public record PlaybackStoppedEvent : SoundtrackPlaybackEvent;
    public record PlaybackFinishedEvent : SoundtrackPlaybackEvent;
    public record PlaybackSamplesSetEvent : SoundtrackPlaybackEvent;

    public record RhythmMetronomeEvent(int MetronomeCount) : SoundtrackPlaybackEvent<int>(MetronomeCount);
    public record RhythmBeatEvent(int TotalBeats) : SoundtrackPlaybackEvent<int>(TotalBeats);
    public record RhythmMeasureEvent(int TotalMeasures) : SoundtrackPlaybackEvent<int>(TotalMeasures);

    public record SoundtrackSequenceScheduledEvent(SoundtrackSequence SoundtrackSequence) : SoundtrackPlaybackEvent<SoundtrackSequence>(SoundtrackSequence);
    public record SoundtrackSequenceEngagedEvent(SoundtrackSequence SoundtrackSequence) : SoundtrackPlaybackEvent<SoundtrackSequence>(SoundtrackSequence);
    public record SoundtrackSequenceDisengagedEvent(SoundtrackSequence SoundtrackSequence) : SoundtrackPlaybackEvent<SoundtrackSequence>(SoundtrackSequence);
    public record SoundtrackJumpScheduledEvent(SoundtrackJump SoundtrackJump) : SoundtrackPlaybackEvent<SoundtrackJump>(SoundtrackJump);
    public record SoundtrackJumpEngagedEvent(SoundtrackJump SoundtrackJump) : SoundtrackPlaybackEvent<SoundtrackJump>(SoundtrackJump);
    public record SoundtrackJumpExecutedEvent(SoundtrackJump SoundtrackJump) : SoundtrackPlaybackEvent<SoundtrackJump>(SoundtrackJump);
    public record SoundtrackJumpDisengagedEvent(SoundtrackJump SoundtrackJump) : SoundtrackPlaybackEvent<SoundtrackJump>(SoundtrackJump);
    public record NoNextSoundtrackJumpEvent() : SoundtrackPlaybackEvent;
    public record NextSoundtrackJumpEvent(SoundtrackJump SoundtrackJump) : SoundtrackPlaybackEvent<SoundtrackJump>(SoundtrackJump);
}
