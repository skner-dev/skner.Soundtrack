using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Editor.Utils;
using skner.Soundtrack.Models;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackMetronomeProgressBar : BindableElement
    {

        private const string MetronomeMeasureAudioClipGuid = "674ca6602e960fa4a9e8a193c633b439";
        private const string MetronomeBeatAudioClipGuid = "62baf404cda39f94ead647f17dccecf3";

        private readonly AudioClip _metronomeMeasureAudioClip;
        private readonly AudioClip _metronomeBeatAudioClip;

        private readonly VisualElement _nodeContainer;

        private readonly SoundtrackIconToggle _toggleMetronomeSound;

        private readonly AudioSource _audioSource;

        public SoundtrackMetronomeProgressBar()
        {
            name = "soundtrack-metronome-progress-bar";
            this.AddToClassList("soundtrack-metronome-progress-bar");

            var labelElement = this.InsertNew<Label>(index: 0, name: "soundtrack-metronome-progress-bar-label", classNames: "soundtrack-metronome-progress-bar-label");
            labelElement.text = "Metronome";

            _nodeContainer = this.AddNew<VisualElement>(name: "soundtrack-metronome-progress-bar-node-container", classNames: "soundtrack-metronome-progress-bar-node-container");

            _toggleMetronomeSound = this.AddNew<SoundtrackIconToggle>(name: "soundtrack-metronome-sound-toggle", classNames: "soundtrack-metronome-sound-toggle");
            _toggleMetronomeSound.OnIcon = IconProvider.MetronomeSoundOnIcon;
            _toggleMetronomeSound.OffIcon = IconProvider.MetronomeSoundOffIcon;

            var gameObject = new GameObject("Metronome Audio Source");
            gameObject.hideFlags = HideFlags.HideAndDontSave;
            _audioSource = gameObject.AddComponent<AudioSource>();
            _audioSource.volume = 0.3f;

            _metronomeMeasureAudioClip = ResourceLoader.Load<AudioClip>(MetronomeMeasureAudioClipGuid);
            _metronomeBeatAudioClip = ResourceLoader.Load<AudioClip>(MetronomeBeatAudioClipGuid);
        }

        ~SoundtrackMetronomeProgressBar()
        {
            Dispose();
        }

        public void BindToTimeSignature(SerializedSoundtrackLayerWrapper serializedSoundtrackLayerWrapper)
        {
            this.BindProperty(serializedSoundtrackLayerWrapper.TimeSignatureProperty);
            this.TrackCustomProperty<TimeSignature>(serializedSoundtrackLayerWrapper.TimeSignatureProperty, (timeSignature) =>
            {
                if (timeSignature.HasValue)
                    UpdateMetronomeNodeListCount(timeSignature.Value.BeatsPerMeasure);
            });
        }

        private void UpdateMetronomeNodeListCount(int beatsPerMeasure)
        {
            _nodeContainer.Clear();

            for (int index = 0; index < beatsPerMeasure; index++)
            {
                var node = new VisualElement();
                node.AddToClassList("soundtrack-metronome-progress-node");
                _nodeContainer.Add(node);

                if (index == 0)
                    node.AddToClassList("soundtrack-metronome-first-progress-node");
            }
        }

        public void UpdateMetronomeCount(int metronomeCount, bool bypassMetronomeSound = false)
        {
            for (int nodeIndex = 0; nodeIndex < _nodeContainer.childCount; nodeIndex++)
            {
                var node = _nodeContainer[nodeIndex];
                if (metronomeCount + 1 > nodeIndex)
                    node.AddToClassList("soundtrack-metronome-progress-node-filled");
                else
                    node.RemoveFromClassList("soundtrack-metronome-progress-node-filled");
            }

            if (_toggleMetronomeSound.value && !bypassMetronomeSound)
            {
                if (metronomeCount == 0)
                    _audioSource.PlayOneShot(_metronomeMeasureAudioClip);
                else
                    _audioSource.PlayOneShot(_metronomeBeatAudioClip);
            }
        }

        public void Dispose()
        {
            if (_audioSource != null && _audioSource.gameObject != null)
            {
                Object.DestroyImmediate(_audioSource.gameObject);
            }
        }
    }
}
