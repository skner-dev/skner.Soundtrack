namespace skner.Soundtrack.Editor.Models
{
    public readonly struct PlayheadSnappingContext
    {
        public readonly bool SnappingEnabled;
        public readonly PlayheadSnapMode PlayheadSnapMode;

        public PlayheadSnappingContext(bool snappingEnabled, PlayheadSnapMode playheadSnapMode)
        {
            SnappingEnabled = snappingEnabled;
            PlayheadSnapMode = playheadSnapMode;
        }
    }
}
