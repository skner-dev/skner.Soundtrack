using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Models;
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class EventFilterPopupWindow : BaseSoundtrackEditorWindow
    {

        public static Vector2 Size => new(200, 445);

        public event Action OnFilterChanged;

        public void OnEnable()
        {
            rootVisualElement.AddToClassList("soundtrack-editor-popup");
            rootVisualElement.Add(GetPlaybackEventPanel());
        }

        public void OnDisable()
        {
            OnFilterChanged?.Invoke();
        }

        public static bool IsSelected(Type eventType)
        {
            var result = EditorPrefs.GetBool(GetKey(eventType), true);
            return result;
        }

        private static VisualElement _playbackEventPanelCache;
        private static VisualElement GetPlaybackEventPanel()
        {
            if (_playbackEventPanelCache != null) return _playbackEventPanelCache;

            _playbackEventPanelCache = new VisualElement();
            _playbackEventPanelCache.name = "soundtrack-editor-popup-panel";
            _playbackEventPanelCache.AddToClassList("soundtrack-editor-popup-panel");

            AddPlaybackEventsContainer();
            AddRhythmEventsContainer();
            AddSchedulerEventsContainer();

            return _playbackEventPanelCache;
        }

        private static void AddPlaybackEventsContainer()
        {
            var playbackEventsContainer = _playbackEventPanelCache.AddNew<VisualElement>(name: "soundtrack-editor-popup-panel-container", classNames: "soundtrack-editor-popup-panel-container");
            var playbackEventsTitle = playbackEventsContainer.AddNew<Label>(name: "playback-events-label", classNames: "soundtrack-editor-popup-panel-title");
            playbackEventsTitle.text = "Playback Events";

            playbackEventsContainer.Add(CreateToggle("Playback Started", GetKey(typeof(PlaybackStartedEvent))));
            playbackEventsContainer.Add(CreateToggle("Playback Resumed", GetKey(typeof(PlaybackResumedEvent))));
            playbackEventsContainer.Add(CreateToggle("Playback Paused", GetKey(typeof(PlaybackPausedEvent))));
            playbackEventsContainer.Add(CreateToggle("Playback Stopped", GetKey(typeof(PlaybackStoppedEvent))));
            playbackEventsContainer.Add(CreateToggle("Playback Finished", GetKey(typeof(PlaybackFinishedEvent))));
            playbackEventsContainer.Add(CreateToggle("Playback Samples Set", GetKey(typeof(PlaybackSamplesSetEvent))));
        }

        private static void AddRhythmEventsContainer()
        {
            var rhythmEventsContainer = _playbackEventPanelCache.AddNew<VisualElement>(name: "soundtrack-editor-popup-panel-container", classNames: "soundtrack-editor-popup-panel-container");
            var rhythmEventsTitle = rhythmEventsContainer.AddNew<Label>(name: "rhythm-events-label", classNames: "soundtrack-editor-popup-panel-title");
            rhythmEventsTitle.text = "Rhythm Events";

            rhythmEventsContainer.Add(CreateToggle("Rhythm Metronome", GetKey(typeof(RhythmMetronomeEvent))));
            rhythmEventsContainer.Add(CreateToggle("Rhythm Beat", GetKey(typeof(RhythmBeatEvent))));
            rhythmEventsContainer.Add(CreateToggle("Rhythm Measure", GetKey(typeof(RhythmMeasureEvent))));
        }

        private static void AddSchedulerEventsContainer()
        {
            var schedulerEventsContainer = _playbackEventPanelCache.AddNew<VisualElement>(name: "soundtrack-editor-popup-panel-container", classNames: "soundtrack-editor-popup-panel-container");
            var rhythmEventsTitle = schedulerEventsContainer.AddNew<Label>(name: "rhythm-events-label", classNames: "soundtrack-editor-popup-panel-title");
            rhythmEventsTitle.text = "Scheduler Events";

            schedulerEventsContainer.Add(CreateToggle("Sequence Scheduled", GetKey(typeof(SoundtrackSequenceScheduledEvent))));
            schedulerEventsContainer.Add(CreateToggle("Sequence Engaged", GetKey(typeof(SoundtrackSequenceEngagedEvent))));
            schedulerEventsContainer.Add(CreateToggle("Sequence Disengaged", GetKey(typeof(SoundtrackSequenceDisengagedEvent))));
            schedulerEventsContainer.Add(CreateToggle("Jump Scheduled", GetKey(typeof(SoundtrackJumpScheduledEvent))));
            schedulerEventsContainer.Add(CreateToggle("Jump Engaged", GetKey(typeof(SoundtrackJumpEngagedEvent))));
            schedulerEventsContainer.Add(CreateToggle("Jump Executed", GetKey(typeof(SoundtrackJumpExecutedEvent))));
            schedulerEventsContainer.Add(CreateToggle("Jump Disengaged", GetKey(typeof(SoundtrackJumpDisengagedEvent))));
            schedulerEventsContainer.Add(CreateToggle("No Next Jump", GetKey(typeof(NoNextSoundtrackJumpEvent))));
            schedulerEventsContainer.Add(CreateToggle("Next Jump", GetKey(typeof(NextSoundtrackJumpEvent))));
        }

        private static VisualElement CreateToggle(string label, string editorPrefsKey)
        {
            var toggleContainer = new VisualElement();
            toggleContainer.style.flexDirection = FlexDirection.Row;

            var toggle = new Toggle(label);
            toggle.name = "soundtrack-editor-popup-toggle";
            toggle.AddToClassList("soundtrack-editor-popup-toggle");
            toggle.RegisterValueChangedCallback(evt => EditorPrefs.SetBool(editorPrefsKey, evt.newValue));
            toggle.value = EditorPrefs.GetBool(editorPrefsKey, true);

            toggleContainer.Add(toggle);

            return toggle;
        }

        private static string GetKey(Type eventType)
        {
            if (eventType.IsAssignableFrom(typeof(ISoundtrackPlaybackEvent))) throw new ArgumentException($"Type {eventType.Name} does not implement {nameof(ISoundtrackPlaybackEvent)}");

            return $"Soundtrack-Events-Filter-{eventType.Name}";
        }

    }
}
