using skner.Soundtrack.Editor.Models;

namespace skner.Soundtrack.Editor.Interfaces
{
    public interface ISoundtrackLayerSelectListener
    {
        void OnSoundtrackLayerSelect(SerializedSoundtrackLayerWrapper selectedSoundtrackLayer);
        void OnSoundtrackLayerUnselect();
    }
}
