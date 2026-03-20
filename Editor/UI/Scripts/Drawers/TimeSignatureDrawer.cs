using skner.Soundtrack.Models;
using UnityEditor;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(TimeSignature))]
    public class TimeSignatureDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var timeSignatureField = new TimeSignatureField();
            timeSignatureField.BindProperty(property);
            return timeSignatureField;
        }
    }
}
