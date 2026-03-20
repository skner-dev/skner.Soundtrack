using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using System;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackSequenceTestCard : SoundtrackEntityCard<SerializedSoundtrackSequenceWrapper, SoundtrackSequence>
    {

        public Action OnSchedule;
        public Action OnClear;

        protected SoundtrackIconToggle ScheduleSequenceToggle { get; private set; }

        public SoundtrackSequenceTestCard()
        {
            name = "soundtrack-sequence-test-card";

            ScheduleSequenceToggle = Body.AddNew<SoundtrackIconToggle>(name: "soundtrack-sequence-test-card-schedule-toggle", classNames: "soundtrack-sequence-test-card-schedule-toggle");
            ScheduleSequenceToggle.Icon = IconProvider.SoundtrackSequenceScheduleIcon;
            ScheduleSequenceToggle.RegisterValueChangedCallback(OnScheduleToggle);

            this.RegisterCallback<ClickEvent>(evt =>
            {
                if (evt.clickCount == 2)
                {
                    ScheduleSequenceToggle.value = !ScheduleSequenceToggle.value;
                    evt.StopPropagation();
                }
            });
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

        public void ClearToggle()
        {
            ScheduleSequenceToggle.SetValueWithoutNotify(false);
        }

        private void OnScheduleToggle(ChangeEvent<bool> evt)
        {
            if (evt.newValue == true)
            {
                OnSchedule?.Invoke();
            }
            else
            {
                OnClear?.Invoke();
            }
        }
    }
}
