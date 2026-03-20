using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackFrameContextInspector : SoundtrackEditorInspector, ISoundtrackLayerSelectListener
    {

        protected override Texture2D FoldoutIconTexture => IconProvider.SoundtrackFrameContextIcon;

        protected VisualElement PropertyContainer { get; private set; }

        private readonly SoundtrackEditorProgressBar _samplesProgressBar;
        private readonly SoundtrackEditorProgressBar _secondsProgressBar;
        private readonly SoundtrackEditorProgressBar _beatProgressBar;
        private readonly SoundtrackEditorProgressBar _measureProgressBar;
        private readonly SoundtrackMetronomeProgressBar _metronomeProgressBar;

        private bool _isAudioClipLoaded = false;

        public SoundtrackFrameContextInspector() : base()
        {
            name = "soundtrack-frame-context-inspector";
            this.AddToClassList("soundtrack-frame-context-inspector");

            PropertyContainer = Foldout.AddNew<VisualElement>(name: "soundtrack-inspector-property-container", classNames: "soundtrack-inspector-property-container");

            _samplesProgressBar = new SoundtrackEditorProgressBar("Samples");
            PropertyContainer.Add(_samplesProgressBar);

            _secondsProgressBar = new SoundtrackEditorProgressBar("Seconds");
            PropertyContainer.Add(_secondsProgressBar);

            _beatProgressBar = new SoundtrackEditorProgressBar("Beats");
            PropertyContainer.Add(_beatProgressBar);

            _measureProgressBar = new SoundtrackEditorProgressBar("Measures");
            PropertyContainer.Add(_measureProgressBar);

            _metronomeProgressBar = new SoundtrackMetronomeProgressBar();
            PropertyContainer.Add(_metronomeProgressBar);

            UpdateInspectorVisibility(_isAudioClipLoaded);
        }

        public void OnSoundtrackLayerSelect(SerializedSoundtrackLayerWrapper selectedSoundtrackLayer)
        {
            this.Unbind();
            this.TrackCustomProperty<AudioClip>(selectedSoundtrackLayer.AudioClipProperty, (audioClip) =>
            {
                UpdateInspectorVisibility(audioClip != null);
            });

            _metronomeProgressBar.BindToTimeSignature(selectedSoundtrackLayer);
        }

        public void OnSoundtrackLayerUnselect() { }

        private void UpdateInspectorVisibility(bool isAudioClipLoaded)
        {
            _isAudioClipLoaded = isAudioClipLoaded;

            Foldout.text = _isAudioClipLoaded ? "Soundtrack Frame Context" : "No AudioClip Loaded";
            PropertyContainer.SetDisplayVisibility(_isAudioClipLoaded);
        }

        public void UpdateContextInspector(SoundtrackFrameContext soundtrackFrameContext, bool forceMetronomeUpdate = false)
        {
            if (!_isAudioClipLoaded) return;

            _samplesProgressBar.UpdateValue((float)soundtrackFrameContext.CurrentLocalSamples / soundtrackFrameContext.SoundtrackLayer.AudioClip.samples, soundtrackFrameContext.CurrentLocalSamples.ToString());
            _secondsProgressBar.UpdateValue(soundtrackFrameContext.CurrentLocalSeconds / soundtrackFrameContext.SoundtrackLayer.AudioClip.length, soundtrackFrameContext.CurrentLocalSeconds.FormatSeconds());
            _beatProgressBar.UpdateValue(1 - ((float)soundtrackFrameContext.SamplesUntilNextBeat / soundtrackFrameContext.SoundtrackLayer.SamplesPerBeat), soundtrackFrameContext.CurrentBeat.ToString());
            _measureProgressBar.UpdateValue(1 - ((float)soundtrackFrameContext.SamplesUntilNextMeasure / soundtrackFrameContext.SoundtrackLayer.SamplesPerMeasure), soundtrackFrameContext.CurrentMeasure.ToString());

            if (soundtrackFrameContext.EventsContainer.Has<RhythmMetronomeEvent>())
            {
                _metronomeProgressBar.UpdateMetronomeCount(soundtrackFrameContext.CurrentMetronome);
            }

            if (forceMetronomeUpdate || soundtrackFrameContext.EventsContainer.Has<PlaybackSamplesSetEvent>())
            {
                _metronomeProgressBar.UpdateMetronomeCount(soundtrackFrameContext.CurrentMetronome, bypassMetronomeSound: true);
            }
        }

        public void Dispose()
        {
            _metronomeProgressBar.Dispose();
        }
    }
}
