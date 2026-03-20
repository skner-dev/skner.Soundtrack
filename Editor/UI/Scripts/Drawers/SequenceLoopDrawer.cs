using skner.Soundtrack.Models;
using UnityEditor;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(SequenceLoop))]
    public class SequenceLoopDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var sequenceLoopField = new SequenceLoopField();
            sequenceLoopField.BindProperty(property);
            return sequenceLoopField;
        }
    }
}
