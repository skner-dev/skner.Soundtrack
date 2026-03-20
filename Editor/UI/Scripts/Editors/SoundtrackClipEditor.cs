using skner.Soundtrack.Editor;
using skner.Soundtrack.Models;
using UnityEditor;
using UnityEngine;

namespace skner.Soundtrack.Editors
{
    [CustomEditor(typeof(SoundtrackClip))]
    public class SoundtrackClipEditor : UnityEditor.Editor
    {

        public override void OnInspectorGUI()
        {
            EditorGUILayout.HelpBox($"This Soundtrack Clip should be edited in the Soundtrack Editor.\nBy editing it directly, no validations will take place and unexpected issues might occur.", MessageType.Info);

            if (GUILayout.Button("Open Soundtrack Editor"))
            {
                SoundtrackEditorWindow.OpenWindow();
            }
        }

    }
}
