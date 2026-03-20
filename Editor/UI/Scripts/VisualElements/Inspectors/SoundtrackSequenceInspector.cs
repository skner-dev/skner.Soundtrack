using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using UnityEngine;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackSequenceInspector : SoundtrackEntityInspector<SerializedSoundtrackSequenceWrapper, SoundtrackSequence>, ISoundtrackSequenceSelectListener
    {

        protected override Texture2D FoldoutIconTexture => IconProvider.SoundtrackSequenceIcon;

        private readonly SoundtrackPropertyField _namePropertyField;
        private readonly SoundtrackPropertyField _loopPropertyField;

        public SoundtrackSequenceInspector() : base()
        {
            name = "soundtrack-sequence-inspector";
            this.AddToClassList("soundtrack-sequence-inspector");

            _namePropertyField = AddNewPropertyField("name-property-field", allowsLocking: false);
            _loopPropertyField = AddNewPropertyField("loop-property-field");
        }

        public void OnSoundtrackSequenceSelect(SerializedSoundtrackSequenceWrapper selectedSoundtrackSequence)
        {
            OnEntitySelected(selectedSoundtrackSequence);

            _namePropertyField.BindProperty(selectedSoundtrackSequence.NameProperty);
            _loopPropertyField.BindProperty(selectedSoundtrackSequence.LoopProperty);
        }

        public void OnSoundtrackSequenceUnselect() => base.OnEntityUnselected();

    }
}
