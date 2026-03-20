using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Styles;
using skner.Soundtrack.Models;
using UnityEngine;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackJumpInspector : SoundtrackEntityInspector<SerializedSoundtrackJumpWrapper, SoundtrackJump>, ISoundtrackJumpSelectListener
    {

        protected override Texture2D FoldoutIconTexture => IconProvider.SoundtrackJumpIcon;

        protected override string UnselectedEntityTitle => IsInEditMode ? base.UnselectedEntityTitle : "No Soundtrack Jump Queued";

        private readonly SoundtrackPropertyField _namePropertyField;
        private readonly SoundtrackPropertyField _fromPropertyField;
        private readonly SoundtrackPropertyField _toPropertyField;
        private readonly SoundtrackPropertyField _fadeInPropertyField;
        private readonly SoundtrackPropertyField _fadeOutPropertyField;

        public SoundtrackJumpInspector() : base()
        {
            name = "soundtrack-jump-inspector";
            this.AddToClassList("soundtrack-jump-inspector");

            _namePropertyField = AddNewPropertyField("name-property-field", allowsLocking: false);
            _fromPropertyField = AddNewPropertyField("from-property-field");
            _toPropertyField = AddNewPropertyField("to-property-field");
            _fadeInPropertyField = AddNewPropertyField("fade-in-property-field");
            _fadeOutPropertyField = AddNewPropertyField("fade-out-property-field");
        }

        public void OnSoundtrackJumpSelect(SerializedSoundtrackJumpWrapper selectedSoundtrackJump)
        {
            OnEntitySelected(selectedSoundtrackJump);

            _namePropertyField.BindProperty(selectedSoundtrackJump.NameProperty);
            _fromPropertyField.BindProperty(selectedSoundtrackJump.FromProperty);
            _toPropertyField.BindProperty(selectedSoundtrackJump.ToProperty);
            _fadeInPropertyField.BindProperty(selectedSoundtrackJump.BlendSettingsProperty.FindPropertyRelative("FadeInDuration"));
            _fadeOutPropertyField.BindProperty(selectedSoundtrackJump.BlendSettingsProperty.FindPropertyRelative("FadeOutDuration"));
        }

        public void OnSoundtrackJumpUnselect()
        {
            base.OnEntityUnselected();
        }

        public override void OnSoundtrackEditorEditView()
        {
            base.OnSoundtrackEditorEditView();
            Foldout.text = UnselectedEntityTitle;
        }

        public override void OnSoundtrackEditorTestView()
        {
            base.OnSoundtrackEditorTestView();
            Foldout.text = UnselectedEntityTitle;
        }
    }
}
