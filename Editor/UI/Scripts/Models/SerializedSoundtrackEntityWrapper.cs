using skner.Soundtrack.Models;
using System;
using UnityEditor;
using UnityEngine;
using Random = UnityEngine.Random;

namespace skner.Soundtrack.Editor.Models
{
    /// <remarks>
    /// Unfortunately, Unity does not allow classes to extend <see cref="UnityEditor.SerializedProperty"/>. So the pattern used is a wrapper and not an extension type.
    /// </remarks>
    public abstract class SerializedSoundtrackEntityWrapper<TSoundtrackEntity> where TSoundtrackEntity : SoundtrackEntity
    {

        public SerializedSoundtrackClip SerializedSoundtrackClip { get; }
        public SerializedProperty SerializedProperty { get; }

        public TSoundtrackEntity Entity => SerializedProperty.boxedValue as TSoundtrackEntity ?? throw new ArgumentException("Could not extract Soundtrackjump from SerializedSoundtrackJumpWrapper.boxedValue");
        public int EntityIndex { get; }

        public SerializedProperty NameProperty => SerializedProperty.FindPropertyRelative("Name");
        public SerializedProperty ColorTagProperty => SerializedProperty.FindPropertyRelative("ColorTag");

        public SerializedSoundtrackEntityWrapper(SerializedProperty property, int index, SerializedSoundtrackClip serializedSoundtrackClip)
        {
            if (property.boxedValue is TSoundtrackEntity)
            {
                SerializedProperty = property;
                SerializedSoundtrackClip = serializedSoundtrackClip;

                EntityIndex = index;
            }
            else
            {
                throw new ArgumentException($"Property {property} is not holding a property of type {typeof(TSoundtrackEntity).Name}.");
            }
        }

        /// <summary>
        /// Resets all values of the underlying property to the default ones.
        /// </summary>
        /// <remarks>
        /// When overriding, ensure the base call is done at the end, since it calls the ApplyModifiedProperties over the serialized object.
        /// </remarks>
        public virtual void ResetToDefaultValues()
        {
            SerializedProperty.FindPropertyRelative("ColorTag").colorValue = GetRandomColor();
            SerializedProperty.serializedObject.ApplyModifiedProperties();
        }

        private static Color GetRandomColor()
        {
            float hue = Random.value;
            float saturation = Random.Range(0.7f, 0.9f);
            float value = Random.Range(0.8f, 0.9f);
            return Color.HSVToRGB(hue, saturation, value);
        }

    }
}
