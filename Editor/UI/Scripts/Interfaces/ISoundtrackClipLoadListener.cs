using skner.Soundtrack.Editor.Models;

namespace skner.Soundtrack.Editor.Interfaces
{
    public interface ISoundtrackClipLoadListener
    {
        void OnSoundtrackClipLoad(SerializedSoundtrackClip loadedSerializedSoundtrackClip);
    }
}
