using System.ComponentModel;

namespace skner.Soundtrack.Editor
{
    public enum PlayheadSnapMode
    {
        [Description("Snap to Seconds")]
        Second, 
        [Description("Snap to Beats")]
        Beat,
        [Description("Snap to Measures")]
        Measure
    }
}
