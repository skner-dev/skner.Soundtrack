using skner.Soundtrack.Enums;
using skner.Soundtrack.Models;
using System;
using UnityEditor;

namespace skner.Soundtrack.Editor.Extensions
{
    public static class SerializedPropertyExtensions
    {

        /// <returns>The index of the newly added element.</returns>
        public static int AddElementToSerializedSoundtrackEntityList(this SerializedProperty serializedList)
        {
            if (!serializedList.isArray) throw new InvalidOperationException("Cannot add elements to a SerializedProperty that is not a list or array.");

            serializedList.InsertArrayElementAtIndex(serializedList.arraySize);
            serializedList.serializedObject.ApplyModifiedProperties();

            return serializedList.arraySize - 1;
        }

        public static void DeleteElementFromSerializedSoundtrackEntityList(this SerializedProperty serializedList, int index)
        {
            serializedList.DeleteArrayElementAtIndex(index);
            serializedList.serializedObject.ApplyModifiedProperties();
        }

        public static void ResetTimeMarkProperty(this SerializedProperty property)
        {
            if (property.type != nameof(TimeMark)) return;

            property.FindPropertyRelative("TimeReference").enumValueIndex = (int)TimeReference.Instantly;
            property.FindPropertyRelative("Value").floatValue = 0;
            property.FindPropertyRelative("Unit").enumValueIndex = (int)TimeUnit.PcmSample;
        }

        public static void ResetDurationMarkProperty(this SerializedProperty property)
        {
            if (property.type != nameof(DurationMark)) return;

            property.FindPropertyRelative("DurationReference").enumValueIndex = (int)DurationReference.None;
            property.FindPropertyRelative("Value").floatValue = 0;
            property.FindPropertyRelative("Unit").enumValueIndex = (int)TimeUnit.PcmSample;
        }

    }
}
