using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using System;
using System.Collections;
using UnityEditor;
using UnityEngine;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackLayerList : SoundtrackEntityList<SoundtrackLayerCard, SoundtrackLayerTestCard, SerializedSoundtrackLayerWrapper, SoundtrackLayer>
    {

        public Action<SerializedSoundtrackLayerWrapper, float> OnSoundtrackLayerVolumeChange;

        protected override SerializedProperty ElementListSerializedProperty => SerializedLoadedSoundtrackClip?.SerializedSoundtrackLayerList;
        protected override IList ItemsSource => SerializedLoadedSoundtrackClip.SoundtrackClip.SoundtrackLayers;
        protected override bool Reorderable => false;

        protected override Texture2D TitleIconTexture => IconProvider.SoundtrackLayerIcon;

        public SoundtrackLayerList() : base()
        {
            name = "soundtrack-layer-list";
            this.AddToClassList("soundtrack-layer-list");
        }

        protected override SoundtrackLayerCard CreateEntityCard() => new SoundtrackLayerCard();
        protected override SoundtrackLayerTestCard CreateTestEntityCard() => new SoundtrackLayerTestCard();

        protected override void OnEntityTestCardBind(SoundtrackLayerTestCard entityTestCard, SerializedSoundtrackLayerWrapper serializedPropertyWrapper, int index)
        {
            entityTestCard.OnVolumeChange += (newVolume) => OnSoundtrackLayerVolumeChange?.Invoke(serializedPropertyWrapper, newVolume);
        }

        protected override void OnEntityTestCardUnbind(SoundtrackLayerTestCard entityTestCard, SerializedSoundtrackLayerWrapper serializedPropertyWrapper, int index)
        {
            entityTestCard.OnVolumeChange -= (newVolume) => OnSoundtrackLayerVolumeChange?.Invoke(serializedPropertyWrapper, newVolume);
        }

        protected override SerializedSoundtrackLayerWrapper GetSerializedPropertyWrapperAtIndex(int index)
        {
            return SerializedLoadedSoundtrackClip.GetSoundtrackLayerAtIndex(index);
        }

        protected override void HandleEntityCardSelect(int selectedEntityIndex)
        {
            base.HandleEntityCardSelect(selectedEntityIndex);

            RemoveButton.SetEnabled(RemoveButtonEnabled);
        }

        protected override void HandleEntityInsert() => SerializedLoadedSoundtrackClip.InsertSoundtrackLayer();

        protected override bool RemoveButtonEnabled => ListView.selectedIndex != 0 && base.RemoveButtonEnabled;

        protected override void HandleEntityRemove(int index) => SerializedLoadedSoundtrackClip.DeleteSoundtrackLayerAtIndex(index);

    }
}
