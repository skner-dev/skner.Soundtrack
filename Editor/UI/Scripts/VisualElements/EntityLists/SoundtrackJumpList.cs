using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using System.Collections;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackJumpList : SoundtrackEntityList<SoundtrackJumpCard, SoundtrackJumpCard, SerializedSoundtrackJumpWrapper, SoundtrackJump>, ISoundtrackSequenceSelectListener
    {

        protected SerializedSoundtrackSequenceWrapper SelectedSoundtrackSequence { get; set; }
        protected override SerializedProperty ElementListSerializedProperty => SelectedSoundtrackSequence?.SerializedSoundtrackJumpList;
        protected override IList ItemsSource => SerializedLoadedSoundtrackClip.SoundtrackClip.SoundtrackSequences.ElementAtOrDefault(SelectedSoundtrackSequence.EntityIndex).SoundtrackJumps;

        protected override Texture2D TitleIconTexture => IconProvider.SoundtrackJumpIcon;

        public SoundtrackJumpList() : base()
        {
            name = "soundtrack-jump-list";
            this.AddToClassList("soundtrack-jump-list");
            this.AddToClassList("soundtrack-entity-list-left-neighbor");

            UnboundListNotification.SetNotificationMessage("No Soundtrack Sequence selected");
        }

        protected override void OnSoundtrackClipBind(SerializedSoundtrackClip serializedSoundtrackClip) { }

        public override void OnSoundtrackEditorModeChange()
        {
            ListView.ClearSelection();
            ListView.selectionType = IsInTestView ? SelectionType.None : SelectionType.Single;
            base.OnSoundtrackEditorModeChange();
        }

        public void OnSoundtrackSequenceSelect(SerializedSoundtrackSequenceWrapper selectedSoundtrackSequence)
        {
            ListView.ClearSelection();
            SelectedSoundtrackSequence = selectedSoundtrackSequence;
            BindListView();
        }

        public void OnSoundtrackSequenceUnselect()
        {
            base.UnbindListView("No Soundtrack Sequence Selected");
        }

        public void OnSoundtrackJumpEngage(SoundtrackJump soundtrackJump)
        {
            var index = SelectedSoundtrackSequence.GetIndexOf(soundtrackJump);

            if (index == -1) return;

            ListView.ClearSelection();
            ListView.SetSelection(index);
        }

        public void OnSoundtrackJumpDisengaged()
        {
            if (IsInTestView) ListView.ClearSelection();
        }

        protected override SoundtrackJumpCard CreateEntityCard() => new SoundtrackJumpCard();
        protected override SoundtrackJumpCard CreateTestEntityCard() => new SoundtrackJumpCard();

        protected override SerializedSoundtrackJumpWrapper GetSerializedPropertyWrapperAtIndex(int index)
        {
            return new SerializedSoundtrackJumpWrapper(ElementListSerializedProperty.GetArrayElementAtIndex(index), index, SerializedLoadedSoundtrackClip);
        }

        protected override void HandleEntityInsert() => SelectedSoundtrackSequence.InsertSoundtrackJump();
        protected override void HandleEntityRemove(int index) => SelectedSoundtrackSequence.DeleteSoundtrackJumpAtIndex(index);

    }
}
