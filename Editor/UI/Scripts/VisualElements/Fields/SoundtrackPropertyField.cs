using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Styles;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{

    public class SoundtrackPropertyField : VisualElement
    {

        private readonly VisualElement _labelContainer;

        private readonly Label _label;
        private readonly Image _lockIcon;

        private readonly PropertyField _field;

        public bool AllowsLocking { get; set; } = true;

        public SoundtrackPropertyField()
        {
            name = "soundtrack-property-field";
            this.AddToClassList("soundtrack-property-field");

            _labelContainer = this.AddNew<VisualElement>(name: "soundtrack-property-field-label-container", classNames: "soundtrack-property-field-label-container");

            _label = _labelContainer.AddNew<Label>(name: "soundtrack-property-field-label", classNames: "soundtrack-property-field-label");

            _lockIcon = _labelContainer.AddNew<Image>(name: "soundtrack-property-field-lock", classNames: "soundtrack-property-field-lock");
            _lockIcon.tooltip = "This field cannot be edited while in test mode";
            _lockIcon.image = IconProvider.LockFieldIcon;

            _field = this.AddNew<PropertyField>(name: "soundtrack-property-field-field", classNames: "soundtrack-property-field-field");
            _field.label = "";

            SetLockVisibility(false);
        }

        public void BindProperty(SerializedProperty serializedProperty)
        {
            _label.text = serializedProperty.name;
            _field.BindProperty(serializedProperty);

            _field.label = "";
        }

        public void SetLockVisibility(bool visible)
        {
            _lockIcon.visible = AllowsLocking && visible;
        }

    }
}
