using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Models;
using UnityEditor;

namespace skner.Soundtrack.Editor.Models
{
    public class SerializedSoundtrackSequenceWrapper : SerializedSoundtrackEntityWrapper<SoundtrackSequence>
    {

        public SerializedProperty LoopProperty => SerializedProperty.FindPropertyRelative("Loop");
        public SerializedProperty SerializedSoundtrackJumpList => SerializedProperty.FindPropertyRelative("SoundtrackJumps");

        public SerializedSoundtrackSequenceWrapper(SerializedProperty property, int index, SerializedSoundtrackClip serializedSoundtrackClip) : base(property, index, serializedSoundtrackClip)
        {
        }

        public SerializedSoundtrackJumpWrapper GetSoundtrackJumpAtIndex(int index)
        {
            return new SerializedSoundtrackJumpWrapper(SerializedSoundtrackJumpList.GetArrayElementAtIndex(index), index, SerializedSoundtrackClip);
        }

        public void InsertSoundtrackJump()
        {
            var indexOfAddedElement = SerializedSoundtrackJumpList.AddElementToSerializedSoundtrackEntityList();
            var addedSerializedSoundtrackJump = GetSoundtrackJumpAtIndex(indexOfAddedElement);
            addedSerializedSoundtrackJump.ResetToDefaultValues();
        }

        public void DeleteSoundtrackJumpAtIndex(int index) => SerializedSoundtrackJumpList.DeleteElementFromSerializedSoundtrackEntityList(index);

        public int GetIndexOf(SoundtrackJump soundtrackJump)
        {
            var serializedList = SerializedSoundtrackJumpList;

            for (int index = 0; index < serializedList.arraySize; index++)
            {
                var property = serializedList.GetArrayElementAtIndex(index);
                var element = property.boxedValue as SoundtrackJump;

                if (element.Equals(soundtrackJump)) return index;
            }

            return -1;
        }

        public override void ResetToDefaultValues()
        {
            LoopProperty.FindPropertyRelative("Enabled").boolValue = false;
            LoopProperty.FindPropertyRelative("StartIndex").intValue = 0;
            SerializedSoundtrackJumpList.ClearArray();

            base.ResetToDefaultValues();
        }

    }
}
