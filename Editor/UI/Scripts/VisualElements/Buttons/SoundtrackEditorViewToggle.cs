using skner.Soundtrack.Editor.Extensions;
using System;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackEditorViewToggle : VisualElement
    {

        public event Action OnSoundtrackEditorEditView;
        public event Action OnSoundtrackEditorTestView;

        private readonly VisualElement _backgroundContainer;
        private readonly VisualElement _foregroundContainer;

        private bool _isTestView = false;
        public bool IsTestView
        {
            get => _isTestView;
            set
            {
                if (_isTestView != value)
                {
                    _isTestView = value;
                    UpdateVisualState();

                    if (_isTestView)
                        OnSoundtrackEditorTestView?.Invoke();
                    else
                        OnSoundtrackEditorEditView?.Invoke();
                }
            }
        }

        public SoundtrackEditorViewToggle()
        {
            name = "soundtrack-editor-view-toggle";
            this.AddToClassList("soundtrack-editor-view-toggle");

            _backgroundContainer = this.AddNew<VisualElement>(name: "soundtrack-editor-view-toggle-background", classNames: "soundtrack-editor-view-toggle-background");
            _foregroundContainer = this.AddNew<VisualElement>(name: "soundtrack-editor-view-toggle-foreground", classNames: "soundtrack-editor-view-toggle-foreground");

            var editLabel = _foregroundContainer.AddNew<Label>(name: "soundtrack-editor-view-toggle-edit-label", classNames: "soundtrack-editor-view-toggle-label");
            editLabel.text = "EDIT";

            var testIcon = _foregroundContainer.AddNew<Label>(name: "soundtrack-editor-view-toggle-test-label", classNames: "soundtrack-editor-view-toggle-label");
            testIcon.text = "TEST";

            _backgroundContainer.AddNew<VisualElement>(name: "soundtrack-editor-view-toggle-thumb", classNames: "soundtrack-editor-view-toggle-thumb");

            this.RegisterCallback<ClickEvent>(_ => IsTestView = !IsTestView);

            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            _backgroundContainer.EnableInClassList("soundtrack-editor-view-toggle-test", _isTestView);
            _backgroundContainer.EnableInClassList("soundtrack-editor-view-toggle-edit", !_isTestView);
        }

    }
}
