namespace skner.Soundtrack.Editor.Models
{
    public readonly struct SoundtrackJumpFilterContext
    {
        public readonly bool IsFromLineVisible;
        public readonly bool IsToLineVisible;

        public SoundtrackJumpFilterContext(bool isFromLineVisible, bool isToLineVisible)
        {
            IsFromLineVisible = isFromLineVisible;
            IsToLineVisible = isToLineVisible;
        }
    }
}
