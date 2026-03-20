using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Models;
using UnityEditor;

namespace skner.Soundtrack.Editor.Models
{
    public class SerializedSoundtrackJumpWrapper : SerializedSoundtrackEntityWrapper<SoundtrackJump>
    {

        public SerializedProperty FromProperty => SerializedProperty.FindPropertyRelative("From");
        public SerializedProperty ToProperty => SerializedProperty.FindPropertyRelative("To");
        public SerializedProperty BlendSettingsProperty => SerializedProperty.FindPropertyRelative("BlendSettings");

        public SerializedSoundtrackJumpWrapper(SerializedProperty property, int index, SerializedSoundtrackClip serializedSoundtrackClip) : base(property, index, serializedSoundtrackClip)
        {
        }

        public override void ResetToDefaultValues()
        {
            FromProperty.ResetTimeMarkProperty();
            ToProperty.ResetTimeMarkProperty();
            BlendSettingsProperty.FindPropertyRelative("FadeInDuration").ResetDurationMarkProperty();
            BlendSettingsProperty.FindPropertyRelative("FadeOutDuration").ResetDurationMarkProperty();

            base.ResetToDefaultValues();
        }

    }
}
