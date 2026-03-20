using skner.Soundtrack.Models;
using UnityEditor;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(TimeMark))]
    public class TimeMarkDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var timeMarkField = new TimeMarkField();
            timeMarkField.BindProperty(property);
            return timeMarkField;
        }
    }
}
