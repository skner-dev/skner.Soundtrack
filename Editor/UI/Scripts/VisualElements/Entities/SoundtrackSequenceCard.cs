using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackSequenceCard : SoundtrackEntityCard<SerializedSoundtrackSequenceWrapper, SoundtrackSequence>
    {

        public SoundtrackSequenceCard() : base()
        {
            name = "soundtrack-sequence-card";
        }

        protected override string GetEntityCardTitle(SerializedSoundtrackSequenceWrapper serializedPropertyWrapper)
        {
            var nameValue = serializedPropertyWrapper.Entity.Name;
            return string.IsNullOrEmpty(nameValue) ? $"Soundtrack Sequence #{serializedPropertyWrapper.EntityIndex + 1}" : nameValue;
        }

        protected override string GetEntityCardDescription(SerializedSoundtrackSequenceWrapper serializedPropertyWrapper)
        {
            var soundtrackSequence = serializedPropertyWrapper.Entity;
            var loopRangeString = soundtrackSequence.Loop.Enabled ? $"[{soundtrackSequence.Loop.StartIndex + 1}, {soundtrackSequence.SoundtrackJumps.Count}]" : "disabled";
            return $"{soundtrackSequence.SoundtrackJumps.Count} Soundtrack Jumps • Loop Range: {loopRangeString}";
        }
    }
}
