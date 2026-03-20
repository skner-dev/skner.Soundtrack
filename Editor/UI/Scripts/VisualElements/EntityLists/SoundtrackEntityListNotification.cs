using skner.Soundtrack.Editor.Extensions;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackEntityListNotification : VisualElement
    {

        private readonly VisualElement _leftLine;
        private readonly VisualElement _rightLine;

        private readonly Label _label;

        public SoundtrackEntityListNotification()
        {
            name = "soundtrack-entity-list-notification";
            this.AddToClassList("soundtrack-entity-list-notification");

            _leftLine = this.AddNew<VisualElement>(name: "soundtrack-entity-list-line", classNames: "soundtrack-entity-list-line");
            _label = this.AddNew<Label>(name: "soundtrack-entity-list-notification-label", classNames: "soundtrack-entity-list-notification-label");
            _rightLine = this.AddNew<VisualElement>(name: "soundtrack-entity-list-line", classNames: "soundtrack-entity-list-line");
        }

        public void SetNotificationMessage(string message)
        {
            _label.text = message;
        }

    }
}
