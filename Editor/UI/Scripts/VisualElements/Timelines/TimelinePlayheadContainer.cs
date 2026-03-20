using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Extensions;
using skner.Soundtrack.Models;
using System;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class TimelinePlayheadContainer : BindableElement, ISoundtrackLayerSelectListener
    {

        public Action<int> OnSetSamples;

        private readonly SoundtrackTimelineToolbar _soundtrackTimelineToolbar;

        private SerializedSoundtrackLayerWrapper _selectedSoundtrackLayer;

        private readonly TimelinePlayhead _currentTimelinePlayhead;
        private readonly TimelinePlayhead _standbyTimelinePlayhead;

        private readonly VisualElement _leftOffsetLimitArea;
        private readonly VisualElement _rightOffsetLimitArea;

        private int _currentPlayheadSamples = 0;
        private int _standbyPlayheadSamples = 0;

        private float _currentPlayheadAlpha = 1;
        private float _standbyPlayheadAlpha = 0;

        private bool _isMouseCaptured = false;

        private int _startOffsetSamples = 0;
        private int _totalSamples = 0;

        public TimelinePlayheadContainer(SoundtrackTimelineToolbar soundtrackTimelineToolbar)
        {
            name = "soundtrack-timeline-playhead-container";
            this.AddToClassList("soundtrack-timeline-playhead-container");

            _leftOffsetLimitArea = this.AddNew<VisualElement>(name: "soundtrack-timeline-left-offset-limit", classNames: new[] { "soundtrack-timeline-offset-limit", "soundtrack-timeline-offset-limit-left" });
            _rightOffsetLimitArea = this.AddNew<VisualElement>(name: "soundtrack-timeline-left-offset-limit", classNames: new[] { "soundtrack-timeline-offset-limit", "soundtrack-timeline-offset-limit-right" });

            _currentTimelinePlayhead = this.AddNew<TimelinePlayhead>(name: "soundtrack-current-timeline-playhead");
            _currentTimelinePlayhead.visible = false;

            _standbyTimelinePlayhead = this.AddNew<TimelinePlayhead>(name: "soundtrack-standby-timeline-playhead");
            _standbyTimelinePlayhead.visible = false;

            RegisterCallback<MouseDownEvent>(OnMouseDown);
            RegisterCallback<MouseMoveEvent>(OnMouseMove);
            RegisterCallback<MouseUpEvent>(OnMouseUp);
            RegisterCallback<MouseCaptureOutEvent>(OnMouseCaptureOut);
            RegisterCallback<WheelEvent>(OnMouseScroll);

            _soundtrackTimelineToolbar = soundtrackTimelineToolbar;
        }

        public void OnSoundtrackLayerSelect(SerializedSoundtrackLayerWrapper selectedSoundtrackLayer)
        {
            _selectedSoundtrackLayer = selectedSoundtrackLayer;

            this.Unbind();
            this.TrackCustomProperty<SoundtrackLayer>(_selectedSoundtrackLayer.SerializedProperty, (soundtrackLayer) =>
            {
                var isAudioClipSet = soundtrackLayer.AudioClip != null;
                this.SetDisplayVisibility(isAudioClipSet);

                _currentTimelinePlayhead.visible = isAudioClipSet;
                _standbyTimelinePlayhead.visible = isAudioClipSet;

                _startOffsetSamples = soundtrackLayer.StartOffsetSamples;
                _totalSamples = isAudioClipSet ? soundtrackLayer.AudioClip.samples : 0;

                var previousPlayheadSamples = _currentPlayheadSamples;

                SetCurrentPlayheadPosition(_currentPlayheadSamples);
                UpdateOffsetLimitAreas();

                if (previousPlayheadSamples != _currentPlayheadSamples)
                    OnSetSamples?.Invoke(_currentPlayheadSamples);
            });
        }

        public void OnSoundtrackLayerUnselect()
        {
            _currentTimelinePlayhead.visible = false;
            _standbyTimelinePlayhead.visible = false;
        }

        private void OnMouseDown(MouseDownEvent evt)
        {
            if (!_currentTimelinePlayhead.visible) return;
            if (evt.button != 0) return;

            _isMouseCaptured = true;

            SetPlayheadPositionFromMousePosition(evt.localMousePosition);

            this.CaptureMouse();
            evt.StopPropagation();
        }

        private void OnMouseMove(MouseMoveEvent evt)
        {
            if (!_isMouseCaptured) return;

            SetPlayheadPositionFromMousePosition(evt.localMousePosition);

            evt.StopPropagation();
        }

        private void OnMouseUp(MouseUpEvent evt)
        {
            if (!_isMouseCaptured) return;

            _isMouseCaptured = false;

            this.ReleaseMouse();
            evt.StopPropagation();
        }

        private void OnMouseCaptureOut(MouseCaptureOutEvent evt)
        {
            if (_isMouseCaptured)
                _isMouseCaptured = false;
        }

        private void OnMouseScroll(WheelEvent evt)
        {
            var verticalScrollValue = evt.delta.y;

            if (verticalScrollValue == 0) return;

            bool isScrollUp = verticalScrollValue > 0;
            var newSamples = isScrollUp ? _currentPlayheadSamples + GetScrollSamplesDelta() : _currentPlayheadSamples - GetScrollSamplesDelta();

            SetCurrentPlayheadPosition(newSamples);

            OnSetSamples?.Invoke(_currentPlayheadSamples);
        }

        private int GetScrollSamplesDelta()
        {
            var playheadSnappingContext = _soundtrackTimelineToolbar.CurrentPlayheadSnappingContext;

            if (!playheadSnappingContext.SnappingEnabled) return _selectedSoundtrackLayer.Entity.SamplesPerSecond;
            else return playheadSnappingContext.PlayheadSnapMode switch
            {
                PlayheadSnapMode.Second => _selectedSoundtrackLayer.Entity.SamplesPerSecond,
                PlayheadSnapMode.Beat => _selectedSoundtrackLayer.Entity.SamplesPerBeat,
                PlayheadSnapMode.Measure => _selectedSoundtrackLayer.Entity.SamplesPerMeasure,
                _ => throw new ArgumentOutOfRangeException($"{playheadSnappingContext.PlayheadSnapMode} is not a valid expected PlayheadSnapMode"),
            };
        }

        private void SetPlayheadPositionFromMousePosition(Vector2 localMousePosition)
        {
            var playheadSamples = GetPlayheadSamplesFromMousePosition(localMousePosition);
            SetCurrentPlayheadPosition(playheadSamples);

            OnSetSamples?.Invoke(_currentPlayheadSamples);
        }

        private int GetPlayheadSamplesFromMousePosition(Vector2 localMousePosition)
        {
            var parentRect = parent.localBound;
            var newPositionPixels = Mathf.Clamp(localMousePosition.x, 0, parentRect.width);
            var totalParentWidth = parentRect.width - parent.resolvedStyle.paddingLeft - parent.resolvedStyle.paddingRight;

            return Mathf.RoundToInt(_totalSamples * newPositionPixels / totalParentWidth);
        }

        public void SetCurrentPlayheadPosition(int playheadSamples, float alpha = 1f, bool bypassSnapping = false)
        {
            if (!_currentTimelinePlayhead.visible) return;

            _currentPlayheadSamples = Mathf.Clamp(playheadSamples, _startOffsetSamples, _totalSamples);
            _currentPlayheadAlpha = alpha;

            if (!bypassSnapping) SnapPosition();

            UpdateVisualPosition();
        }

        public void SetStandbyPlayheadPosition(int playheadSamples, float alpha = 0f)
        {
            if (!_standbyTimelinePlayhead.visible) return;

            _standbyPlayheadSamples = playheadSamples;
            _standbyPlayheadAlpha = alpha;

            UpdateVisualPosition();
        }

        private void UpdateOffsetLimitAreas()
        {
            _leftOffsetLimitArea.style.right = Length.Percent(100 - Mathf.Clamp01((float)_startOffsetSamples / _totalSamples) * 100);
        }

        private void SnapPosition()
        {
            var playheadSnappingContext = _soundtrackTimelineToolbar.CurrentPlayheadSnappingContext;
            if (!playheadSnappingContext.SnappingEnabled) return;

            var samplesPerSnapUnit = playheadSnappingContext.PlayheadSnapMode switch
            {
                PlayheadSnapMode.Second => _selectedSoundtrackLayer.Entity.SamplesPerSecond,
                PlayheadSnapMode.Beat => _selectedSoundtrackLayer.Entity.SamplesPerBeat,
                PlayheadSnapMode.Measure => _selectedSoundtrackLayer.Entity.SamplesPerMeasure,
                _ => throw new ArgumentOutOfRangeException($"{playheadSnappingContext.PlayheadSnapMode} is not a valid expected PlayheadSnapMode"),
            };

            var snapUnitMultiplier = Mathf.RoundToInt(((float)_currentPlayheadSamples - _selectedSoundtrackLayer.Entity.StartOffsetSamples) / samplesPerSnapUnit);

            var snappedSamples = snapUnitMultiplier * samplesPerSnapUnit + _selectedSoundtrackLayer.Entity.StartOffsetSamples;
            _currentPlayheadSamples = snappedSamples;
        }

        private void UpdateVisualPosition()
        {
            if (parent == null) return;

            var currentPlayheadPositionRatio = Mathf.Clamp01((float)_currentPlayheadSamples / _totalSamples);
            _currentTimelinePlayhead.UpdatePlayheadPosition(currentPlayheadPositionRatio, _currentPlayheadAlpha, _selectedSoundtrackLayer.Entity.AudioClip.GetSecondsFromSamples(_currentPlayheadSamples).FormatSeconds());

            var standbyPlayheadPositionRatio = Mathf.Clamp01((float)_standbyPlayheadSamples / _totalSamples);
            _standbyTimelinePlayhead.UpdatePlayheadPosition(standbyPlayheadPositionRatio, _standbyPlayheadAlpha, _selectedSoundtrackLayer.Entity.AudioClip.GetSecondsFromSamples(_standbyPlayheadSamples).FormatSeconds());
        }

    }
}
