using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackJumpTimeline : BindableElement, ISoundtrackLayerSelectListener, ISoundtrackSequenceSelectListener, ISoundtrackJumpSelectListener
    {

        private readonly SoundtrackTimelineToolbar _soundtrackTimelineToolbar;

        private readonly VisualElement _soundtrackjumpElementsContainer;

        private readonly List<SoundtrackJumpElement> _jumpElements;

        private SerializedSoundtrackSequenceWrapper _selectedSoundtrackSequence;
        private SerializedSoundtrackJumpWrapper _selectedSoundtrackJump;

        private bool _isAudioClipLoaded = false;

        private SoundtrackFrameContext _lastSoundtrackFrameContext;

        public SoundtrackJumpTimeline(SoundtrackTimelineToolbar soundtrackTimelineToolbar)
        {
            name = "soundtrack-jump-timeline";
            this.AddManyToClassList("soundtrack-timeline", "soundtrack-jump-timeline");

            _soundtrackjumpElementsContainer = this.AddNew<VisualElement>(name: "soundtrack-jump-elements-container", classNames: "soundtrack-jump-elements-container");

            _jumpElements = new List<SoundtrackJumpElement>();

            _soundtrackTimelineToolbar = soundtrackTimelineToolbar;
        }

        public void OnSoundtrackLayerSelect(SerializedSoundtrackLayerWrapper selectedSoundtrackLayer)
        {
            this.Unbind();
            this.TrackCustomProperty<SoundtrackLayer>(selectedSoundtrackLayer.SerializedProperty, (soundtrackLayer) =>
            {
                _isAudioClipLoaded = soundtrackLayer.AudioClip != null;
                UpdateJumpElementsHiddenFlag();
            });
        }

        public void OnSoundtrackLayerUnselect()
        {
            this.Unbind();
            _isAudioClipLoaded = false;
            UpdateJumpElementsHiddenFlag();
        }

        public void OnSoundtrackSequenceSelect(SerializedSoundtrackSequenceWrapper selectedSoundtrackSequence)
        {
            _selectedSoundtrackSequence = selectedSoundtrackSequence;

            var originalArraySizeProperty = selectedSoundtrackSequence.SerializedSoundtrackJumpList.FindPropertyRelative("Array.size");

            _soundtrackjumpElementsContainer.Unbind();
            _soundtrackjumpElementsContainer.TrackPropertyValue(originalArraySizeProperty, (arraySizeProperty) =>
            {
                ClearSoundtrackJumpTimelineElements();
                CreateSoundtrackJumpTimelineElements(arraySizeProperty.intValue);
            });

            _selectedSoundtrackJump = null;
            ClearSoundtrackJumpTimelineElements();
            CreateSoundtrackJumpTimelineElements(originalArraySizeProperty.intValue);
        }

        public void OnSoundtrackSequenceUnselect()
        {
            ClearSoundtrackJumpTimelineElements();
        }

        public void OnSoundtrackJumpSelect(SerializedSoundtrackJumpWrapper selectedSoundtrackJump)
        {
            if (_selectedSoundtrackJump == selectedSoundtrackJump) return;

            if (_selectedSoundtrackJump != null && _selectedSoundtrackJump.EntityIndex < _jumpElements.Count)
            {
                _jumpElements.ElementAtOrDefault(_selectedSoundtrackJump.EntityIndex)?.SetSelected(false);
            }

            _jumpElements.ElementAtOrDefault(selectedSoundtrackJump.EntityIndex)?.SetSelected(true);

            _selectedSoundtrackJump = selectedSoundtrackJump;
        }

        public void OnSoundtrackJumpUnselect()
        {
            if (_selectedSoundtrackJump == null) return;

            _jumpElements.ElementAtOrDefault(_selectedSoundtrackJump.EntityIndex)?.SetSelected(false);
            _selectedSoundtrackJump = null;
        }

        public void UpdateElementsWithContext(SoundtrackFrameContext soundtrackFrameContext)
        {
            _lastSoundtrackFrameContext = soundtrackFrameContext;

            foreach (var soundtrackJumpElement in _jumpElements)
            {
                soundtrackJumpElement.UpdateWithSoundtrackFrameContext(soundtrackFrameContext);
            }
        }

        private void UpdateJumpElementsHiddenFlag()
        {
            foreach (var soundtrackJumpElement in _jumpElements)
            {
                soundtrackJumpElement.SetHidden(!_isAudioClipLoaded);
                soundtrackJumpElement.UpdateWithSoundtrackFrameContext(_lastSoundtrackFrameContext);
            }
        }

        private void CreateSoundtrackJumpTimelineElements(int arraySize)
        {
            var currentSoundtrackJumpFilterContext = _soundtrackTimelineToolbar.CurrentSoundtrackJumpFilterContext;

            for (int i = 0; i < arraySize; i++)
            {
                var serializedSoundtrackJump = _selectedSoundtrackSequence.GetSoundtrackJumpAtIndex(i);
                var soundtrackJumpElement = new SoundtrackJumpElement(serializedSoundtrackJump, _lastSoundtrackFrameContext, currentSoundtrackJumpFilterContext);

                _jumpElements.Add(soundtrackJumpElement);
                _soundtrackjumpElementsContainer.Add(soundtrackJumpElement);

                _soundtrackTimelineToolbar.OnJumpFilterChange += soundtrackJumpElement.OnSoundtrackJumpFilterContextUpdate;

                soundtrackJumpElement.SetHidden(!_isAudioClipLoaded);
                soundtrackJumpElement.UpdateWithSoundtrackFrameContext(_lastSoundtrackFrameContext);
            }

            if (_selectedSoundtrackJump != null && _jumpElements.Count > 0)
            {
                int previousSelectedIndex = _selectedSoundtrackJump.EntityIndex;
                if (previousSelectedIndex >= _jumpElements.Count)
                    previousSelectedIndex = _jumpElements.Count - 1;

                OnSoundtrackJumpSelect(_selectedSoundtrackSequence.GetSoundtrackJumpAtIndex(previousSelectedIndex));
            }
        }

        private void ClearSoundtrackJumpTimelineElements()
        {
            foreach (var jumpTimelineElement in _jumpElements)
            {
                _soundtrackTimelineToolbar.OnJumpFilterChange -= jumpTimelineElement.OnSoundtrackJumpFilterContextUpdate;
                jumpTimelineElement.UnbindSoundtrackJump();
            }

            _soundtrackjumpElementsContainer.Clear();
            _jumpElements.Clear();
        }

    }
}
