using skner.Soundtrack.Components;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace skner.Soundtrack.Editors
{
    [CustomEditor(typeof(SoundtrackPlayer))]
    public class SoundtrackPlayerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            SoundtrackPlayer soundtrackPlayer = (SoundtrackPlayer)target;

            SoundtrackChannel[] soundtrackChannels = soundtrackPlayer.GetComponentsInChildren<SoundtrackChannel>();

            for (int channelIndex = 0; channelIndex < soundtrackChannels.Length; channelIndex++)
            {
                var soundtrackChannel = soundtrackChannels[channelIndex];

                GUILayout.BeginHorizontal();

                GUILayout.Label($"Channel #{channelIndex + 1}", EditorStyles.boldLabel);

                if (GUILayout.Button("Remove"))
                {
                    DestroyImmediate(soundtrackChannel.gameObject);
                }

                GUILayout.EndHorizontal();

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);

                soundtrackChannel.AudioMixerGroup = (AudioMixerGroup)EditorGUILayout.ObjectField("Output", soundtrackChannel.AudioMixerGroup, typeof(AudioMixerGroup), allowSceneObjects: false);

                EditorGUILayout.EndVertical();
            }

            if (GUILayout.Button("New Channel"))
            {
                var gameObject = new GameObject($"Soundtrack Channel #{soundtrackChannels.Length + 1}");
                gameObject.transform.parent = soundtrackPlayer.transform;
                gameObject.AddComponent<SoundtrackChannel>();
                Undo.RegisterCreatedObjectUndo(gameObject, $"Added {gameObject.name} to {soundtrackPlayer.name}");
            }

        }
    }
}
