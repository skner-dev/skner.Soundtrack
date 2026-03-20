using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackEditorInspectorPanel : VisualElement
    {

        public SoundtrackFrameContextInspector SoundtrackFrameContextInspector { get; private set; }
        public SoundtrackPlaybackEventsInspector SoundtrackPlaybackEventsInspector { get; private set; }
        public SoundtrackLayerInspector SoundtrackLayerInspector { get; private set; }
        public SoundtrackSequenceInspector SoundtrackSequenceInspector { get; private set; }
        public SoundtrackJumpInspector SoundtrackJumpInspector { get; private set; }

        public SoundtrackEditorInspectorPanel()
        {
            name = "soundtrack-inspector-panel";
            this.AddToClassList("soundtrack-inspector-panel");

            SoundtrackFrameContextInspector = new SoundtrackFrameContextInspector();
            this.Add(SoundtrackFrameContextInspector);

            SoundtrackPlaybackEventsInspector = new SoundtrackPlaybackEventsInspector();
            this.Add(SoundtrackPlaybackEventsInspector);

            SoundtrackLayerInspector = new SoundtrackLayerInspector();
            this.Add(SoundtrackLayerInspector);

            SoundtrackSequenceInspector = new SoundtrackSequenceInspector();
            this.Add(SoundtrackSequenceInspector);

            SoundtrackJumpInspector = new SoundtrackJumpInspector();
            this.Add(SoundtrackJumpInspector);
        }

    }
}
