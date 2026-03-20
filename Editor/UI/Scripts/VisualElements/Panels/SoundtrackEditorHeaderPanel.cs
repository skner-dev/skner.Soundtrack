using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor.Panels
{
    public class SoundtrackEditorHeaderPanel : VisualElement
    {

        public SoundtrackClipInspector SoundtrackClipInspector { get; private set; }
        public SoundtrackEditorViewToggle SoundtrackViewToggle { get; private set; }

        public SoundtrackEditorHeaderPanel()
        {
            name = "soundtrack-header-panel";
            this.AddToClassList("soundtrack-header-panel");

            SoundtrackClipInspector = new SoundtrackClipInspector();
            this.Add(SoundtrackClipInspector);

            SoundtrackViewToggle = new SoundtrackEditorViewToggle();
            this.Add(SoundtrackViewToggle);
        }

    }
}
