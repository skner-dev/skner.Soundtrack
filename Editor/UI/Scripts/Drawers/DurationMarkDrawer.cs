using skner.Soundtrack.Models;
using UnityEditor;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(DurationMark))]
    public class DurationMarkDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var durationMarkField = new DurationMarkField();
            durationMarkField.BindProperty(property);
            return durationMarkField;
        }
    }
}
