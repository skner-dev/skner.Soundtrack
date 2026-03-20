using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackSequenceList : SoundtrackEntityList<SoundtrackSequenceCard, SoundtrackSequenceTestCard, SerializedSoundtrackSequenceWrapper, SoundtrackSequence>
    {

        public Action<SerializedSoundtrackSequenceWrapper> OnSoundtrackSequenceSchedule;
        public Action<SerializedSoundtrackSequenceWrapper> OnSoundtrackSequenceClear;

        protected override SerializedProperty ElementListSerializedProperty => SerializedLoadedSoundtrackClip?.SerializedSoundtrackSequenceList;
        protected override IList ItemsSource => SerializedLoadedSoundtrackClip.SoundtrackClip.SoundtrackSequences;
        protected override bool Reorderable => false;

        protected override Texture2D TitleIconTexture => IconProvider.SoundtrackSequenceIcon;

        private SoundtrackSequenceTestCard _scheduledSequence;
        private int? _selectedIndexBeforeTestView;

        public SoundtrackSequenceList() : base()
        {
            name = "soundtrack-sequence-list";
            this.AddToClassList("soundtrack-sequence-list");
            this.AddToClassList("soundtrack-entity-list-left-neighbor");
        }

        public override void OnSoundtrackEditorModeChange()
        {
            if (IsInTestView) _selectedIndexBeforeTestView = ListView.selectedIndex;

            ListView.ClearSelection();
            ListView.selectionType = IsInTestView ? SelectionType.None : SelectionType.Single;

            if (!IsInTestView && _selectedIndexBeforeTestView.HasValue)
            {
                ListView.SetSelection(_selectedIndexBeforeTestView.Value);
                _selectedIndexBeforeTestView = null;
            }

            base.OnSoundtrackEditorModeChange();
        }

        public void DisengageSoundtrackSequence()
        {
            _scheduledSequence?.ClearToggle();
            _scheduledSequence = null;

            if (IsInTestView) ListView.ClearSelection();
        }

        protected override SoundtrackSequenceCard CreateEntityCard() => new SoundtrackSequenceCard();
        protected override SoundtrackSequenceTestCard CreateTestEntityCard() => new SoundtrackSequenceTestCard();

        protected override void OnEntityTestCardBind(SoundtrackSequenceTestCard entityTestCard, SerializedSoundtrackSequenceWrapper serializedPropertyWrapper, int index)
        {
            entityTestCard.OnSchedule += () => HandleOnSequenceSchedule(entityTestCard, serializedPropertyWrapper);
            entityTestCard.OnClear += () => HandleOnSequenceClear(entityTestCard, serializedPropertyWrapper);
        }

        protected override void OnEntityTestCardUnbind(SoundtrackSequenceTestCard entityTestCard, SerializedSoundtrackSequenceWrapper serializedPropertyWrapper, int index)
        {
            entityTestCard.OnSchedule -= () => HandleOnSequenceSchedule(entityTestCard, serializedPropertyWrapper);
            entityTestCard.OnClear -= () => HandleOnSequenceClear(entityTestCard, serializedPropertyWrapper);
        }

        private void HandleOnSequenceSchedule(SoundtrackSequenceTestCard entityTestCard, SerializedSoundtrackSequenceWrapper serializedPropertyWrapper)
        {
            _scheduledSequence?.ClearToggle();
            _scheduledSequence = entityTestCard;
            ListView.SetSelection(serializedPropertyWrapper.EntityIndex);

            OnSoundtrackSequenceSchedule?.Invoke(serializedPropertyWrapper);
        }

        private void HandleOnSequenceClear(SoundtrackSequenceTestCard entityTestCard, SerializedSoundtrackSequenceWrapper serializedPropertyWrapper)
        {
            _scheduledSequence = null;
            OnSoundtrackSequenceClear?.Invoke(serializedPropertyWrapper);
        }

        protected override SerializedSoundtrackSequenceWrapper GetSerializedPropertyWrapperAtIndex(int index)
        {
            return SerializedLoadedSoundtrackClip.GetSoundtrackSequenceAtIndex(index);
        }

        protected override void HandleEntityInsert()
        {
            SerializedLoadedSoundtrackClip.InsertSoundtrackSequence();
        }

        protected override void HandleEntityRemove(int index)
        {
            SerializedLoadedSoundtrackClip.DeleteSoundtrackSequenceAtIndex(index);
        }

    }
}
