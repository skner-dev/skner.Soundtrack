using skner.Soundtrack.Editor.Models;

namespace skner.Soundtrack.Editor.Interfaces
{
    public interface ISoundtrackJumpSelectListener
    {
        void OnSoundtrackJumpSelect(SerializedSoundtrackJumpWrapper selectedSoundtrackJump);
        void OnSoundtrackJumpUnselect();
    }
}
