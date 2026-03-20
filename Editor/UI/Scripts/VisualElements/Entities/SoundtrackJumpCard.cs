using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackJumpCard : SoundtrackEntityCard<SerializedSoundtrackJumpWrapper, SoundtrackJump>
    {

        public SoundtrackJumpCard() : base()
        {
            name = "soundtrack-jump-card";
        }

        protected override string GetEntityCardTitle(SerializedSoundtrackJumpWrapper serializedPropertyWrapper)
        {
            var nameValue = serializedPropertyWrapper.Entity.Name;
            return string.IsNullOrEmpty(nameValue) ? $"Soundtrack Jump #{serializedPropertyWrapper.EntityIndex + 1}" : nameValue;
        }

        protected override string GetEntityCardDescription(SerializedSoundtrackJumpWrapper serializedPropertyWrapper)
        {
            var soundtrackJump = serializedPropertyWrapper.Entity;
            return $"Jump to: {soundtrackJump.To} • From: {soundtrackJump.From} • Blend: {soundtrackJump.BlendSettings}";
        }

    }
}
