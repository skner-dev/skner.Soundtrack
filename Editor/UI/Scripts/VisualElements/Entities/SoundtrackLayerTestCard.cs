using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using System;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackLayerTestCard : SoundtrackEntityCard<SerializedSoundtrackLayerWrapper, SoundtrackLayer>
    {

        public Action<float> OnVolumeChange;

        private readonly Image _volumeIcon;
        private readonly Slider _volumeSlider;

        public SoundtrackLayerTestCard() : base()
        {
            name = "soundtrack-layer-test-card";

            var volumeSliderContainer = LabelContainer.AddNew<VisualElement>(name: "soundtrack-layer-test-card-volume-slider-container", "soundtrack-layer-test-card-volume-slider-container");

            _volumeIcon = volumeSliderContainer.AddNew<Image>(name: "soundtrack-layer-test-card-volume-icon", "soundtrack-layer-test-card-volume-icon");
            _volumeIcon.image = IconProvider.MetronomeSoundOnIcon;

            _volumeSlider = volumeSliderContainer.AddNew<Slider>(name: "soundtrack-layer-test-card-volume-slider", "soundtrack-layer-test-card-volume-slider");
            _volumeSlider.lowValue = 0;
            _volumeSlider.highValue = 1;
            _volumeSlider.value = 1;
            _volumeSlider.RegisterValueChangedCallback((evt) => OnVolumeChange?.Invoke(evt.newValue));

            DescriptionLabel.SetDisplayVisibility(false);
        }

        public float Value { get => _volumeSlider.value; set => _volumeSlider.value = value; }

        protected override string GetEntityCardTitle(SerializedSoundtrackLayerWrapper serializedPropertyWrapper)
        {
            var nameValue = serializedPropertyWrapper.Entity.Name;
            return string.IsNullOrEmpty(nameValue) ? $"Layer #{serializedPropertyWrapper.EntityIndex + 1}" : nameValue;
        }

        protected override string GetEntityCardDescription(SerializedSoundtrackLayerWrapper serializedPropertyWrapper) => string.Empty;
    }
}
