using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Models;
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class TimeSignatureField : BaseField<TimeSignature>
    {

        private readonly IntegerField _beatsPerMeasureField;
        private readonly TextField _slashLabel;

        public TimeSignatureField(string label = null) : base(label, null)
        {
            this.AddToClassList("soundtrack-time-signature-field");

            var input = this.Q<VisualElement>(className: inputUssClassName);
            input?.RemoveFromHierarchy();

            _beatsPerMeasureField = this.AddNew<IntegerField>(name: "soundtrack-time-signature-beats-field", classNames: "soundtrack-property-subfield");
            _beatsPerMeasureField.style.flexGrow = 1;

            _slashLabel = this.AddNew<TextField>(name: "soundtrack-time-signature-slash-label", classNames: new[] { "soundtrack-property-subfield", "soundtrack-time-signature-slash-label", "soundtrack-property-subfield-left-neighbor" });
            _slashLabel.value = "/";
            _slashLabel.SetEnabled(false);
            _slashLabel.style.unityTextAlign = TextAnchor.MiddleCenter;

            var beatDurationField = this.AddNew<IntegerField>(name: "soundtrack-time-signature-beat-duration-field", classNames: new[] { "soundtrack-property-subfield", "soundtrack-property-subfield-left-neighbor" });
            beatDurationField.SetEnabled(false);
            beatDurationField.style.flexGrow = 1;
            beatDurationField.value = 4;
        }

        public void BindProperty(SerializedProperty property)
        {
            if (property.type != nameof(TimeSignature)) throw new InvalidOperationException($"Cannot bind a {nameof(SequenceLoopField)} to a property of type {property.type}.");

            var beatsPerMeasureProperty = property.FindPropertyRelative("BeatsPerMeasure");

            if (beatsPerMeasureProperty != null) _beatsPerMeasureField.BindProperty(beatsPerMeasureProperty);
        }

    }
}
