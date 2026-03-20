using skner.Soundtrack.Editor.Extensions;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackTimelinePanel : VisualElement
    {

        public SoundtrackTimelineToolbar SoundtrackTimelineToolbar { get; private set; }
        public SoundtrackPlaybackToolbar SoundtrackPlaybackToolbar { get; private set; }
        public SoundtrackAudioTimeline SoundtrackAudioTimelineElement { get; private set; }
        public SoundtrackJumpTimeline SoundtrackJumpTimelineElement { get; private set; }

        public SoundtrackTimelinePanel()
        {
            name = "soundtrack-timeline-panel";
            this.AddToClassList("soundtrack-timeline-panel");

            var toolbarContainer = this.AddNew<VisualElement>(name: "soundtrack-timeline-toolbar-container", classNames: "soundtrack-timeline-toolbar-container");

            SoundtrackTimelineToolbar = new SoundtrackTimelineToolbar();
            toolbarContainer.Add(SoundtrackTimelineToolbar);

            SoundtrackAudioTimelineElement = new SoundtrackAudioTimeline(SoundtrackTimelineToolbar);
            this.Add(SoundtrackAudioTimelineElement);

            SoundtrackJumpTimelineElement = new SoundtrackJumpTimeline(SoundtrackTimelineToolbar);
            this.Add(SoundtrackJumpTimelineElement);

            SoundtrackPlaybackToolbar = new SoundtrackPlaybackToolbar();
            toolbarContainer.Add(SoundtrackPlaybackToolbar);
        }

    }
}
