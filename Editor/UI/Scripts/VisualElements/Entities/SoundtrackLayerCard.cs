using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackLayerCard : SoundtrackEntityCard<SerializedSoundtrackLayerWrapper, SoundtrackLayer>
    {

        public SoundtrackLayerCard() : base()
        {
            name = "soundtrack-layer-card";
        }

        public override void BindSerializedPropertyWrapper(SerializedSoundtrackLayerWrapper serializedPropertyWrapper)
        {
            base.BindSerializedPropertyWrapper(serializedPropertyWrapper);

            var isMainLayer = serializedPropertyWrapper.EntityIndex == 0;
            if (isMainLayer)
                this.AddToClassList("soundtrack-layer-main-entity-card");
        }

        protected override string GetEntityCardTitle(SerializedSoundtrackLayerWrapper serializedPropertyWrapper)
        {
            var nameValue = serializedPropertyWrapper.Entity.Name;
            return string.IsNullOrEmpty(nameValue) ? $"Layer #{serializedPropertyWrapper.EntityIndex + 1}" : nameValue;
        }

        protected override string GetEntityCardDescription(SerializedSoundtrackLayerWrapper serializedPropertyWrapper)
        {
            if (serializedPropertyWrapper.Entity == null || serializedPropertyWrapper.Entity.AudioClip == null) return "No Audio Clip Assigned";
            else return serializedPropertyWrapper.Entity.AudioClip.name;
        }
    }
}
