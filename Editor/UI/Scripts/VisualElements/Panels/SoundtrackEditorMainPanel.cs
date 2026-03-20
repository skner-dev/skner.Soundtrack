using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor.Panels
{
    public class SoundtrackEditorMainPanel : VisualElement
    {

        public SoundtrackEditorHeaderPanel SoundtrackEditorHeaderPanel { get; private set; }
        public SoundtrackTimelinePanel SoundtrackEditorTimelinePanel { get; private set; }
        public SoundtrackEditorListsPanel SoundtrackEditorListsPanel { get; private set; }

        public SoundtrackEditorMainPanel()
        {
            name = "soundtrack-main-panel";
            this.AddToClassList("soundtrack-main-panel");

            SoundtrackEditorHeaderPanel = new SoundtrackEditorHeaderPanel();
            this.Add(SoundtrackEditorHeaderPanel);

            SoundtrackEditorTimelinePanel = new SoundtrackTimelinePanel();
            this.Add(SoundtrackEditorTimelinePanel);

            SoundtrackEditorListsPanel = new SoundtrackEditorListsPanel();
            this.Add(SoundtrackEditorListsPanel);
        }

    }
}
