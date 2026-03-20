using skner.Soundtrack.Editor.Models;

namespace skner.Soundtrack.Editor.Interfaces
{
    public interface ISoundtrackSequenceSelectListener
    {
        void OnSoundtrackSequenceSelect(SerializedSoundtrackSequenceWrapper selectedSoundtrackSequence);
        void OnSoundtrackSequenceUnselect();
    }
}
