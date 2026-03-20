using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Models;
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SequenceLoopField : BaseField<SequenceLoop>
    {

        private readonly Toggle _enabledToggle;
        private readonly IntegerField _startIndexField;

        public SequenceLoopField(string label = null) : base(label, null)
        {
            this.AddToClassList("soundtrack-sequence-loop-field");

            var input = this.Q<VisualElement>(className: inputUssClassName);
            input?.RemoveFromHierarchy();

            _enabledToggle = this.AddNew<Toggle>(name: "soundtrack-sequence-loop-enabled-field", classNames: "soundtrack-property-subfield");
            _startIndexField = this.AddNew<IntegerField>(name: "soundtrack-sequence-loop-start-index-field", classNames: new[] { "soundtrack-property-subfield", "soundtrack-property-subfield-left-neighbor" });

            _startIndexField.style.flexGrow = 1;
        }

        public void BindProperty(SerializedProperty property)
        {
            if (property.type != nameof(SequenceLoop)) throw new InvalidOperationException($"Cannot bind a {nameof(SequenceLoopField)} to a property of type {property.type}.");

            var enabledProperty = property.FindPropertyRelative("Enabled");
            var startIndexProperty = property.FindPropertyRelative("StartIndex");

            if (enabledProperty != null) _enabledToggle.BindProperty(enabledProperty);
            if (startIndexProperty != null) _startIndexField.BindProperty(startIndexProperty);

            this.TrackCustomProperty<SequenceLoop>(property, (sequenceLoop) =>
            {
                if (sequenceLoop.HasValue)
                {
                    UpdateSubfieldEnabled(sequenceLoop.Value);
                }
            });
        }

        private void UpdateSubfieldEnabled(SequenceLoop sequenceLoop)
        {
            _startIndexField.SetEnabled(sequenceLoop.Enabled);
        }
    }
}
