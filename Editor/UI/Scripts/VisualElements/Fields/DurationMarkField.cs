using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Enums;
using skner.Soundtrack.Models;
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class DurationMarkField : BaseField<DurationMark>
    {

        private readonly EnumField _durationReferenceField;
        private readonly FloatField _valueField;
        private readonly EnumField _unitField;

        public DurationMarkField(string label = null) : base(label, null)
        {
            this.AddToClassList("soundtrack-duration-mark-field");

            var input = this.Q<VisualElement>(className: inputUssClassName);
            input?.RemoveFromHierarchy();

            _durationReferenceField = this.AddNew<EnumField>(name: "soundtrack-duration-mark-duration-reference-field", classNames: "soundtrack-property-subfield");
            _valueField = this.AddNew<FloatField>(name: "soundtrack-duration-mark-value-field", classNames: new[] { "soundtrack-property-subfield", "soundtrack-property-subfield-left-neighbor" });
            _unitField = this.AddNew<EnumField>(name: "soundtrack-duration-mark-time-unit-field", classNames: new[] { "soundtrack-property-subfield", "soundtrack-property-subfield-left-neighbor" });

            _durationReferenceField.style.flexGrow = 1;
            _valueField.style.width = Length.Percent(30);
            _unitField.style.width = Length.Percent(40);
        }

        public void BindProperty(SerializedProperty property)
        {
            if (property.type != nameof(DurationMark)) throw new InvalidOperationException($"Cannot bind a {nameof(DurationMarkField)} to a property of type {property.type}.");

            var durationReferenceProperty = property.FindPropertyRelative("DurationReference");
            var valueProperty = property.FindPropertyRelative("Value");
            var unitProperty = property.FindPropertyRelative("Unit");

            if (durationReferenceProperty != null) _durationReferenceField.BindProperty(durationReferenceProperty);
            if (valueProperty != null) _valueField.BindProperty(valueProperty);
            if (unitProperty != null) _unitField.BindProperty(unitProperty);

            this.TrackCustomProperty<DurationMark>(property, (durationMark) =>
            {
                if (durationMark.HasValue)
                {
                    UpdateSubfieldVisibility(durationMark.Value);
                }
            });
        }

        private void UpdateSubfieldVisibility(DurationMark durationMark)
        {
            var isOverDurationReference = durationMark.DurationReference == DurationReference.Over;

            _valueField.SetDisplayVisibility(isOverDurationReference);
            _unitField.SetDisplayVisibility(isOverDurationReference);
        }

    }
}
