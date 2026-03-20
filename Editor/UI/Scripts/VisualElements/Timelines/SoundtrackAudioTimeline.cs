using skner.Soundtrack.Editor.Extensions;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackAudioTimeline : VisualElement
    {

        public WaveformMeshRenderer WaveformMeshElement { get; private set; }
        public TimelinePlayheadContainer TimelinePlayheadContainer { get; private set; }

        public SoundtrackAudioTimeline(SoundtrackTimelineToolbar soundtrackTimelineToolbar)
        {
            name = "soundtrack-audio-timeline";
            this.AddManyToClassList("soundtrack-timeline", "soundtrack-audio-timeline");

            WaveformMeshElement = new WaveformMeshRenderer();
            this.Add(WaveformMeshElement);

            TimelinePlayheadContainer = new TimelinePlayheadContainer(soundtrackTimelineToolbar);
            this.Add(TimelinePlayheadContainer);
        }

    }
}
