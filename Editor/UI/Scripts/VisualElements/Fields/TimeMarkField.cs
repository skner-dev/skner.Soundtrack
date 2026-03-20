using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Enums;
using skner.Soundtrack.Models;
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class TimeMarkField : BaseField<TimeMark>
    {

        private readonly EnumField _timeReferenceField;
        private readonly FloatField _valueField;
        private readonly EnumField _unitField;

        public TimeMarkField(string label = null) : base(label, null)
        {
            this.AddToClassList("soundtrack-time-mark-field");

            var input = this.Q<VisualElement>(className: inputUssClassName);
            input?.RemoveFromHierarchy();

            _timeReferenceField = this.AddNew<EnumField>(name: "soundtrack-time-mark-time-reference-field", classNames: "soundtrack-property-subfield");
            _valueField = this.AddNew<FloatField>(name: "soundtrack-time-mark-value-field", classNames: new[] { "soundtrack-property-subfield", "soundtrack-property-subfield-left-neighbor" });
            _unitField = this.AddNew<EnumField>(name: "soundtrack-time-mark-time-unit-field", classNames: new[] { "soundtrack-property-subfield", "soundtrack-property-subfield-left-neighbor" });

            _timeReferenceField.style.flexGrow = 1;
            _valueField.style.width = Length.Percent(40);
        }

        public void BindProperty(SerializedProperty property)
        {
            if (property.type != nameof(TimeMark)) throw new InvalidOperationException($"Cannot bind a {nameof(TimeMarkField)} to a property of type {property.type}.");

            var timeReferenceProperty = property.FindPropertyRelative("TimeReference");
            var valueProperty = property.FindPropertyRelative("Value");
            var unitProperty = property.FindPropertyRelative("Unit");

            _timeReferenceField.Unbind();
            if (timeReferenceProperty != null) _timeReferenceField.BindProperty(timeReferenceProperty);
            if (valueProperty != null) _valueField.BindProperty(valueProperty);
            if (unitProperty != null) _unitField.BindProperty(unitProperty);

            this.TrackCustomProperty<TimeMark>(property, (timeMark) =>
            {
                if (timeMark.HasValue)
                {
                    UpdateSubfieldVisibility(timeMark.Value.TimeReference);
                    UpdateSubfieldStyles(timeMark.Value.TimeReference);
                    UpdateSubfieldOrder(timeMark.Value.TimeReference);
                }
            });
        }

        private void UpdateSubfieldVisibility(TimeReference timeReference)
        {
            var isInTimeReference = timeReference == TimeReference.In;
            var isAtTimeReference = timeReference == TimeReference.At;
            _valueField.SetDisplayVisibility(isInTimeReference || isAtTimeReference);

            var isNextTimeReference = timeReference == TimeReference.Next;
            _unitField.SetDisplayVisibility(isInTimeReference || isAtTimeReference || isNextTimeReference);
        }

        private void UpdateSubfieldStyles(TimeReference timeReference)
        {
            switch (timeReference)
            {
                case TimeReference.In:
                    _unitField.style.width = Length.Percent(40);
                    break;
                case TimeReference.At:
                    _unitField.style.width = Length.Percent(40);
                    break;
                case TimeReference.Next:
                    _unitField.style.width = Length.Percent(60);
                    break;
            }
        }

        private void UpdateSubfieldOrder(TimeReference timeReference)
        {
            var isAtTimeReference = timeReference == TimeReference.At;
            if (isAtTimeReference)
                _valueField.PlaceInFront(_unitField);
            else
                _unitField.PlaceInFront(_valueField);
        }

    }
}
