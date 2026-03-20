using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Models;
using UnityEditor;

namespace skner.Soundtrack.Editor.Models
{
    public class SerializedSoundtrackLayerWrapper : SerializedSoundtrackEntityWrapper<SoundtrackLayer>
    {

        public SerializedProperty AudioClipProperty => SerializedProperty.FindPropertyRelative("AudioClip");
        public SerializedProperty BpmProperty => SerializedProperty.FindPropertyRelative("Bpm");
        public SerializedProperty StartOffsetProperty => SerializedProperty.FindPropertyRelative("StartOffset");
        public SerializedProperty TimeSignatureProperty => SerializedProperty.FindPropertyRelative("TimeSignature");

        public SerializedSoundtrackLayerWrapper(SerializedProperty property, int index, SerializedSoundtrackClip serializedSoundtrackClip) : base(property, index, serializedSoundtrackClip)
        {
        }

        public override void ResetToDefaultValues()
        {
            AudioClipProperty.objectReferenceValue = null;
            BpmProperty.floatValue = 60;
            StartOffsetProperty.ResetDurationMarkProperty();
            TimeSignatureProperty.FindPropertyRelative("BeatsPerMeasure").intValue = 4;

            base.ResetToDefaultValues();
        }

    }
}
