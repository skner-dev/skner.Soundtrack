using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Styles;
using System;
using UnityEditor.Toolbars;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackPlaybackToolbar : Toolbar, ISoundtrackEditorViewUpdateListener
    {

        private const int REWIND_FORWARD_STEP_LENGTH = 100_000;

        public event Action<int> OnSetSamples;
        public event Action<int> OnIncrementSamples;
        public event Action OnResumePlayback;
        public event Action OnPausePlayback;

        private readonly EditorToolbarButton _fullRewindButton;
        private readonly EditorToolbarButton _rewindButton;
        private readonly EditorToolbarToggle _playPauseToggle;
        private readonly EditorToolbarButton _forwardButton;

        public SoundtrackPlaybackToolbar()
        {
            this.name = "soundtrack-editor-playback-toolbar";
            this.AddManyToClassList("soundtrack-editor-toolbar", "soundtrack-editor-playback-toolbar");

            _fullRewindButton = CreateButton("soundtrack-editor-full-rewind-button", IconProvider.FullRewindIcon, FullRewindPlayback);
            _fullRewindButton.AddManyToClassList("soundtrack-timeline-toolbar-button", "soundtrack-timeline-toolbar-button--left", "soundtrack-editor-playback-toolbar-button");

            _rewindButton = CreateButton("soundtrack-editor-rewind-button", IconProvider.RewindIcon, RewindPlayback);
            _rewindButton.AddManyToClassList("soundtrack-timeline-toolbar-button", "soundtrack-editor-playback-toolbar-button");

            _playPauseToggle = this.AddNew<EditorToolbarToggle>(name: "soundtrack-editor-play-toggle", classNames: "soundtrack-editor-play-toggle");
            _playPauseToggle.AddManyToClassList("soundtrack-timeline-toolbar-button", "soundtrack-editor-playback-toolbar-button");
            _playPauseToggle.onIcon = IconProvider.PauseIcon;
            _playPauseToggle.offIcon = IconProvider.PlayIcon;
            _playPauseToggle.RegisterValueChangedCallback(OnPlayToggleClick);

            _forwardButton = CreateButton("soundtrack-editor-forward-button", IconProvider.ForwardIcon, ForwardPlayback);
            _forwardButton.AddManyToClassList("soundtrack-timeline-toolbar-button", "soundtrack-timeline-toolbar-button--right", "soundtrack-editor-playback-toolbar-button");

            SetButtonsEnabled(false);
        }

        private EditorToolbarButton CreateButton(string name, Texture2D icon, Action onClicked)
        {
            var button = this.AddNew<EditorToolbarButton>(name: name, classNames: name);
            button.iconImage = icon;
            button.clicked += onClicked;

            return button;
        }

        public void SetPlayPauseValue(bool value)
        {
            _playPauseToggle.SetValueWithoutNotify(value);
        }

        public void OnSoundtrackEditorEditView()
        {
            _playPauseToggle.SetValueWithoutNotify(false);
            SetButtonsEnabled(false);
        }

        public void OnSoundtrackEditorTestView()
        {
            SetButtonsEnabled(true);
        }

        private void SetButtonsEnabled(bool enabled)
        {
            _fullRewindButton.SetEnabled(enabled);
            _rewindButton.SetEnabled(enabled);
            _playPauseToggle.SetEnabled(enabled);
            _forwardButton.SetEnabled(enabled);
        }

        private void FullRewindPlayback()
        {
            OnSetSamples?.Invoke(0);
        }

        private void RewindPlayback()
        {
            OnIncrementSamples?.Invoke(-REWIND_FORWARD_STEP_LENGTH);
        }

        private void OnPlayToggleClick(ChangeEvent<bool> evt)
        {
            if (evt.newValue)
            {
                OnResumePlayback?.Invoke();
            }
            else
            {
                OnPausePlayback?.Invoke();
            }
        }

        private void ForwardPlayback()
        {
            OnIncrementSamples?.Invoke(REWIND_FORWARD_STEP_LENGTH);
        }

    }
}
