using skner.Soundtrack.Components;
using UnityEditor;
using UnityEngine;

namespace skner.Soundtrack.Editors
{
    [CustomEditor(typeof(SoundtrackChannel))]
    public class SoundtrackChannelEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            SoundtrackChannel soundtrackChannel = (SoundtrackChannel)target;

            SoundtrackPlayer parentSoundtrackPlayer = soundtrackChannel.transform.parent?.GetComponent<SoundtrackPlayer>();
            if (parentSoundtrackPlayer != null) 
            {
                EditorGUILayout.HelpBox($"This channel is managed by the parent SoundtrackPlayer \"{parentSoundtrackPlayer.name}\". Editing is disabled.", MessageType.Info);
                GUI.enabled = false;
            }
            else
            {
                EditorGUILayout.HelpBox($"This channel must have a parent SoundtrackPlayer to function properly.", MessageType.Error);
                return;
            }

            DrawDefaultInspector();
        }
    }
}