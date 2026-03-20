using skner.Soundtrack.Editor.Extensions;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class TimelinePlayhead : VisualElement
    {

        private readonly Label _playheadLabel;

        public TimelinePlayhead()
        {
            name = "soundtrack-timeline-playhead";
            this.AddToClassList("soundtrack-timeline-playhead");

            _playheadLabel = this.AddNew<Label>(name: "soundtrack-timeline-playhead-label", classNames: "soundtrack-timeline-playhead-label");
        }

        public void UpdatePlayheadPosition(float playheadPositionRatio, float opacity, string playheadText = "")
        {
            this.style.left = Length.Percent(playheadPositionRatio * 100);
            this.style.opacity = opacity;
            _playheadLabel.text = playheadText;

            if (playheadPositionRatio > 0.9f)
                _playheadLabel.AddToClassList("soundtrack-timeline-playhead-label-inverted");
            else
                _playheadLabel.RemoveFromClassList("soundtrack-timeline-playhead-label-inverted");
        }

    }
}
