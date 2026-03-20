using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackJumpElement : BindableElement, ISoundtrackJumpFilterUpdateListener
    {

        private readonly SerializedSoundtrackJumpWrapper _serializedSoundtrackJumpWrapper;

        private readonly SoundtrackJumpFromLineElement _fromLineElement;
        private readonly SoundtrackJumpToLineElement _toLineElement;

        private readonly VisualElement _connectorElement;

        private readonly SoundtrackJumpBlendElement _blendFadeOutElement;
        private readonly SoundtrackJumpBlendElement _blendFadeInElement;

        private bool _isSelected;
        private TimeMark _lastFromTimeMark;
        private TimeMark _lastToTimeMark;
        private DurationMark _lastFadeInDurationMark;
        private DurationMark _lastFadeOutDurationMark;
        private SoundtrackFrameContext _lastSoundtrackFrameContext;
        private SoundtrackJumpFilterContext _lastSoundtrackJumpFilterContext;

        private bool _isHidden = false;

        // Sadly, Unity does not provide robust means to unregister a TrackPropertyValue without risking exceptions, such as Unbind.
        // So, I'm forced to keep a state of disposing that prevents any updates originating from TrackPropertyValue from proceeding.
        private bool _isDisposed = false;

        public SoundtrackJumpElement(SerializedSoundtrackJumpWrapper serializedSoundtrackJumpWrapper, SoundtrackFrameContext soundtrackFrameContext, SoundtrackJumpFilterContext soundtrackJumpFilterContext)
        {
            name = "soundtrack-jump-element";
            this.AddToClassList("soundtrack-jump-element");

            _fromLineElement = new SoundtrackJumpFromLineElement();
            this.Add(_fromLineElement);

            _toLineElement = new SoundtrackJumpToLineElement();
            this.Add(_toLineElement);

            _connectorElement = this.AddNew<VisualElement>(name: "soundtrack-jump-connector-line", classNames: "soundtrack-jump-connector-line");

            _blendFadeOutElement = new SoundtrackJumpBlendElement();
            _blendFadeOutElement.name = "soundtrack-jump-blend-fade-out";
            _blendFadeOutElement.transform.scale = new Vector3(1, 1, 1);
            this.Add(_blendFadeOutElement);

            _blendFadeInElement = new SoundtrackJumpBlendElement();
            _blendFadeInElement.name = "soundtrack-jump-blend-fade-in";
            _blendFadeInElement.transform.scale = new Vector3(-1, 1, 1);
            this.Add(_blendFadeInElement);

            _isSelected = false;

            _serializedSoundtrackJumpWrapper = serializedSoundtrackJumpWrapper;

            _lastFromTimeMark = serializedSoundtrackJumpWrapper.Entity.From;
            _lastToTimeMark = serializedSoundtrackJumpWrapper.Entity.To;

            _lastFadeInDurationMark = serializedSoundtrackJumpWrapper.Entity.BlendSettings.FadeInDuration;
            _lastFadeOutDurationMark = serializedSoundtrackJumpWrapper.Entity.BlendSettings.FadeOutDuration;

            BindSoundtrackJump(_serializedSoundtrackJumpWrapper);

            _lastSoundtrackFrameContext = soundtrackFrameContext;
            _lastSoundtrackJumpFilterContext = soundtrackJumpFilterContext;
        }

        private void BindSoundtrackJump(SerializedSoundtrackJumpWrapper serializedSoundtrackJumpWrapper)
        {
            this.Unbind();
            this.TrackCustomProperty<SoundtrackJump>(serializedSoundtrackJumpWrapper.SerializedProperty, (soundtrackJump) =>
            {
                if (_isDisposed) return;
                if (soundtrackJump is null) return;

                _lastFromTimeMark = soundtrackJump.From;
                _lastToTimeMark = soundtrackJump.To;
                _lastFadeInDurationMark = soundtrackJump.BlendSettings.FadeInDuration;
                _lastFadeOutDurationMark = soundtrackJump.BlendSettings.FadeOutDuration;
                ApplySoundtrackJumpColor(serializedSoundtrackJumpWrapper);
                UpdateVisuals();
            },
            executeCallbackAfterAssignment: false);

            _blendFadeOutElement.OnSoundtrackJumpSelect(serializedSoundtrackJumpWrapper);
            _blendFadeInElement.OnSoundtrackJumpSelect(serializedSoundtrackJumpWrapper);

            ApplySoundtrackJumpColor(_serializedSoundtrackJumpWrapper);
        }

        public void UnbindSoundtrackJump()
        {
            _isDisposed = true;
        }

        private void ApplySoundtrackJumpColor(SerializedSoundtrackJumpWrapper serializedSoundtrackJumpWrapper)
        {
            var soundtrackJumpColor = serializedSoundtrackJumpWrapper.ColorTagProperty.colorValue;

            _fromLineElement.ApplySoundtrackJumpColor(soundtrackJumpColor);
            _toLineElement.ApplySoundtrackJumpColor(soundtrackJumpColor);

            _connectorElement.style.backgroundColor = soundtrackJumpColor;
        }

        public void UpdateWithSoundtrackFrameContext(SoundtrackFrameContext soundtrackFrameContext)
        {
            _lastSoundtrackFrameContext = soundtrackFrameContext;
            UpdateVisuals();
        }

        public void OnSoundtrackJumpFilterContextUpdate(SoundtrackJumpFilterContext soundtrackJumpFilterContext)
        {
            _lastSoundtrackJumpFilterContext = soundtrackJumpFilterContext;
            UpdateVisuals();
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;

            if (_isSelected) this.AddToClassList("selected");
            else this.RemoveFromClassList("selected");

            UpdateVisuals();
        }

        public void SetHidden(bool hidden)
        {
            _isHidden = hidden;
            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            if (_isHidden)
            {
                this.SetDisplayVisibility(false);
                return;
            }

            if (_lastSoundtrackFrameContext.SoundtrackLayer?.AudioClip == null) return;

            this.SetDisplayVisibility(true);

            var totalSamples = _lastSoundtrackFrameContext.SoundtrackLayer.AudioClip.samples;

            float fromSamples = _lastFromTimeMark.GetSamplesFrom(_lastSoundtrackFrameContext);
            var normalizedFromPoint = fromSamples / totalSamples;

            float toSamples = _lastToTimeMark.GetSamplesFrom(_lastSoundtrackFrameContext);
            var normalizedToPoint = toSamples / totalSamples;

            this.style.left = Length.Percent(Mathf.Clamp01(Mathf.Min(normalizedFromPoint, normalizedToPoint)) * 100);
            this.style.right = Length.Percent(Mathf.Clamp01(1 - Mathf.Max(normalizedFromPoint, normalizedToPoint)) * 100);

            var isJumpElementInverted = normalizedFromPoint > normalizedToPoint;

            UpdateInvertedLineElements(isJumpElementInverted);

            UpdateBlendElements(totalSamples, isJumpElementInverted);

            UpdateElementVisibility();
        }

        private void UpdateElementVisibility()
        {
            var isFromLineVisible = _isSelected || _lastSoundtrackJumpFilterContext.IsFromLineVisible;
            var isConnectorElementVisible = _isSelected || _lastSoundtrackJumpFilterContext.IsFromLineVisible && _lastSoundtrackJumpFilterContext.IsToLineVisible;
            var isToLineVisible = _isSelected || _lastSoundtrackJumpFilterContext.IsToLineVisible;

            _fromLineElement.visible = isFromLineVisible;
            _connectorElement.visible = isConnectorElementVisible;
            _toLineElement.visible = isToLineVisible;

            _blendFadeInElement.visible = isFromLineVisible;
            _blendFadeOutElement.visible = isToLineVisible;
        }

        private void UpdateInvertedLineElements(bool isJumpElementInverted)
        {
            _fromLineElement.SetInverted(isJumpElementInverted);
            _toLineElement.SetInverted(isJumpElementInverted);
        }

        private void UpdateBlendElements(int totalSamples, bool isJumpElementInverted)
        {
            float fadeOutSamples = _lastFadeOutDurationMark.GetSamplesFrom(_lastSoundtrackFrameContext);
            var normalizedFadeOutDuration = fadeOutSamples / totalSamples;

            float fadeInSamples = _lastFadeInDurationMark.GetSamplesFrom(_lastSoundtrackFrameContext);
            var normalizedFadeInDuration = fadeInSamples / totalSamples;

            var fadeOutWidth = normalizedFadeOutDuration * this.parent.contentRect.width;
            var fadeInWidth = normalizedFadeInDuration * this.parent.contentRect.width;

            _blendFadeOutElement.style.width = fadeOutWidth;
            _blendFadeInElement.style.width = fadeInWidth;

            _blendFadeOutElement.style.left = isJumpElementInverted ? 0 : Length.Auto();
            _blendFadeOutElement.style.right = isJumpElementInverted ? Length.Auto() : -fadeOutWidth;
            _blendFadeInElement.style.left = isJumpElementInverted ? Length.Auto() : -fadeInWidth;
            _blendFadeInElement.style.right = isJumpElementInverted ? 0 : Length.Auto();
        }
    }
}
