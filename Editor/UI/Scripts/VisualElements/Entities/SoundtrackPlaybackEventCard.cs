using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Models;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackPlaybackEventCard : BindableElement
    {

        private readonly Label _eventCardTimestamp;

        private readonly Label _eventCardTitle;

        public SoundtrackPlaybackEventCard()
        {
            name = "soundtrack-playback-event-card";
            this.AddToClassList("soundtrack-playback-event-card");

            _eventCardTimestamp = this.AddNew<Label>(name: "soundtrack-playback-event-card-timestamp", classNames: "soundtrack-playback-event-card-timestamp");
            _eventCardTitle = this.AddNew<Label>(name: "soundtrack-playback-event-card-title", classNames: "soundtrack-playback-event-card-title");
        }

        public void BindPlaybackEvent(float seconds, ISoundtrackPlaybackEvent soundtrackPlaybackEvent)
        {
            _eventCardTimestamp.text = seconds.FormatSeconds();
            _eventCardTitle.text = soundtrackPlaybackEvent.EventDescription;
        }

    }
}
