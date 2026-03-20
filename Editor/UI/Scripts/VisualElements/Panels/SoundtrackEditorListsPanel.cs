using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackEditorListsPanel : VisualElement, ISoundtrackClipLoadListener
    {

        public SoundtrackLayerList SoundtrackLayerList { get; private set; }
        public SoundtrackSequenceList SoundtrackSequenceList { get; private set; }
        public SoundtrackJumpList SoundtrackJumpList { get; private set; }

        public SoundtrackEditorListsPanel()
        {
            name = "soundtrack-lists-panel";
            this.AddToClassList("soundtrack-lists-panel");

            SoundtrackLayerList = new SoundtrackLayerList();
            this.Add(SoundtrackLayerList);

            SoundtrackSequenceList = new SoundtrackSequenceList();
            this.Add(SoundtrackSequenceList);

            SoundtrackJumpList = new SoundtrackJumpList();
            this.Add(SoundtrackJumpList);
        }

        public void OnSoundtrackClipLoad(SerializedSoundtrackClip loadedSerializedSoundtrackClip)
        {
            SoundtrackLayerList.OnSoundtrackClipLoad(loadedSerializedSoundtrackClip);
            SoundtrackSequenceList.OnSoundtrackClipLoad(loadedSerializedSoundtrackClip);
            SoundtrackJumpList.OnSoundtrackClipLoad(loadedSerializedSoundtrackClip);
        }

    }
}
