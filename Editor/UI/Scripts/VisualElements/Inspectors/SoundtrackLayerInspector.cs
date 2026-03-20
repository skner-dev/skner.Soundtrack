using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using UnityEngine;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackLayerInspector : SoundtrackEntityInspector<SerializedSoundtrackLayerWrapper, SoundtrackLayer>, ISoundtrackLayerSelectListener
    {

        protected override Texture2D FoldoutIconTexture => IconProvider.SoundtrackLayerIcon;

        private readonly SoundtrackPropertyField _namePropertyField;
        private readonly SoundtrackPropertyField _audioClipPropertyField;
        private readonly SoundtrackPropertyField _bpmPropertyField;
        private readonly SoundtrackPropertyField _offsetPropertyField;
        private readonly SoundtrackPropertyField _timeSignatureField;

        public SoundtrackLayerInspector() : base()
        {
            name = "soundtrack-layer-inspector";
            this.AddToClassList("soundtrack-layer-inspector");

            _namePropertyField = AddNewPropertyField("name-property-field", allowsLocking: false);
            _audioClipPropertyField = AddNewPropertyField("audio-clip-property-field");
            _bpmPropertyField = AddNewPropertyField("bpm-property-field");
            _offsetPropertyField = AddNewPropertyField("offset-property-field");
            _timeSignatureField = AddNewPropertyField("time-signature-field");
        }

        public void OnSoundtrackLayerSelect(SerializedSoundtrackLayerWrapper selectedSoundtrackLayer)
        {
            OnEntitySelected(selectedSoundtrackLayer);

            _namePropertyField.BindProperty(selectedSoundtrackLayer.NameProperty);
            _audioClipPropertyField.BindProperty(selectedSoundtrackLayer.AudioClipProperty);
            _bpmPropertyField.BindProperty(selectedSoundtrackLayer.BpmProperty);
            _offsetPropertyField.BindProperty(selectedSoundtrackLayer.StartOffsetProperty);
            _timeSignatureField.BindProperty(selectedSoundtrackLayer.TimeSignatureProperty);
        }

        public void OnSoundtrackLayerUnselect() => base.OnEntityUnselected();

    }
}
