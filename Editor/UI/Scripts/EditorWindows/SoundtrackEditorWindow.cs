using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Editor.Panels;
using skner.Soundtrack.Editor.Services;
using skner.Soundtrack.Models;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackEditorWindow : BaseSoundtrackEditorWindow
    {

        private static readonly string EDITOR_WINDOW_NAME = "Soundtrack Editor";
        private static readonly Vector2 EDITOR_WINDOW_MINIMUM_SIZE = new(1650, 750);

        private static readonly int TARGET_UPDATE_FREQUENCY = 60;
        private static readonly float UPDATE_INTERVAL = 1f / TARGET_UPDATE_FREQUENCY;

        private SoundtrackClipCreatePanel _clipCreatePanel;
        private SoundtrackEditorMainPanel _mainPanel;
        private SoundtrackEditorInspectorPanel _inspectorPanel;

        private SoundtrackTestPlaybackService _soundtrackTestPlaybackService;
        private SoundtrackEditorTestModule _soundtrackEditorTestModule;

        private SerializedSoundtrackClip _serializedSelectedSoundtrackClip;

        private float _lastUpdateTime = 0f;

        [MenuItem("Window/skner's Soundtrack/Soundtrack Editor")]
        public static void OpenWindow()
        {
            var window = CreateWindow();

            if (Selection.activeObject is SoundtrackClip clip)
            {
                window.SetTargetSoundtrackClip(clip);
            }
        }

        [UnityEditor.Callbacks.OnOpenAsset]
        public static bool OnOpenAsset(int instanceID, int line)
        {
            var soundtrackClip = EditorUtility.InstanceIDToObject(instanceID) as SoundtrackClip;
            if (soundtrackClip != null)
            {
                var window = CreateWindow(show: false);
                window.SetTargetSoundtrackClip(soundtrackClip);
                return true;
            }
            return false;
        }

        private void SetTargetSoundtrackClip(SoundtrackClip soundtrackClip)
        {
            _serializedSelectedSoundtrackClip = new SerializedSoundtrackClip(soundtrackClip);

            _clipCreatePanel.SetDisplayVisibility(false);
            _mainPanel.SetDisplayVisibility(true);
            _inspectorPanel.SetDisplayVisibility(true);

            _mainPanel.SoundtrackEditorHeaderPanel.SoundtrackClipInspector.OnSoundtrackClipLoad(_serializedSelectedSoundtrackClip);
            _mainPanel.SoundtrackEditorListsPanel.OnSoundtrackClipLoad(_serializedSelectedSoundtrackClip);

            _soundtrackTestPlaybackService = new SoundtrackTestPlaybackService(soundtrackClip);
            _soundtrackEditorTestModule = new SoundtrackEditorTestModule(
                _mainPanel.SoundtrackEditorTimelinePanel.SoundtrackAudioTimelineElement.TimelinePlayheadContainer,
                _mainPanel.SoundtrackEditorListsPanel.SoundtrackSequenceList,
                _mainPanel.SoundtrackEditorListsPanel.SoundtrackJumpList,
                _inspectorPanel.SoundtrackFrameContextInspector,
                _mainPanel.SoundtrackEditorTimelinePanel.SoundtrackJumpTimelineElement,
                _inspectorPanel.SoundtrackPlaybackEventsInspector,
                _mainPanel.SoundtrackEditorTimelinePanel.SoundtrackPlaybackToolbar);

            _soundtrackTestPlaybackService.SubscribeToOnFixedUpdate(_soundtrackEditorTestModule.Update);
            _soundtrackTestPlaybackService.OnForceRefresh += _soundtrackEditorTestModule.Refresh;
            SubscribeToOnLayerSelected(_soundtrackTestPlaybackService);
            SubscribeToTestManipulatorChange(_soundtrackTestPlaybackService);
            SubscribeToEditorViewChange(_soundtrackTestPlaybackService);

            var initialSoundtrackFrameContext = _soundtrackTestPlaybackService.ExtractContextFromCurrentFrame();
        }

        private static SoundtrackEditorWindow CreateWindow(bool show = true)
        {
            var existingWindow = Resources.FindObjectsOfTypeAll<SoundtrackEditorWindow>().FirstOrDefault();
            if (existingWindow != null)
            {
                existingWindow.Close();
            }

            var window = GetWindow<SoundtrackEditorWindow>(EDITOR_WINDOW_NAME);
            window.minSize = EDITOR_WINDOW_MINIMUM_SIZE;
            if (show) window.Show();

            return window;
        }

        public override void CreateGUI()
        {
            base.CreateGUI();

            rootVisualElement.AddToClassList("soundtrack-editor-root");

            SetupSoundtrackClipCreatePanel();
            SetupMainPanel();
            SetupInspectorPanel();

            SetupEventCallbacks();
        }

        private void SetupSoundtrackClipCreatePanel()
        {
            _clipCreatePanel = new SoundtrackClipCreatePanel();
            rootVisualElement.Add(_clipCreatePanel);

            _clipCreatePanel.OnSoundtrackClipCreated += SetTargetSoundtrackClip;
        }

        private void SetupMainPanel()
        {
            _mainPanel = new SoundtrackEditorMainPanel();
            _mainPanel.SetDisplayVisibility(false);
            rootVisualElement.Add(_mainPanel);
        }

        private void SetupInspectorPanel()
        {
            _inspectorPanel = new SoundtrackEditorInspectorPanel();
            _inspectorPanel.SetDisplayVisibility(false);
            rootVisualElement.Add(_inspectorPanel);
        }

        private void OnEnable()
        {
            AssemblyReloadEvents.beforeAssemblyReload += Dispose;
            EditorApplication.update += UpdateLoop;
        }

        private void OnDisable()
        {
            Dispose();
        }

        private void OnDestroy()
        {
            Dispose();
        }

        private void UpdateLoop()
        {
            float currentTime = (float)EditorApplication.timeSinceStartup;

            if (currentTime - _lastUpdateTime < UPDATE_INTERVAL)
                return;

            _lastUpdateTime = currentTime;

            _soundtrackTestPlaybackService?.Update();
        }

        private void SetupEventCallbacks()
        {
            SubscribeToEditorViewChange(_inspectorPanel.SoundtrackLayerInspector);
            SubscribeToEditorViewChange(_inspectorPanel.SoundtrackSequenceInspector);
            SubscribeToEditorViewChange(_inspectorPanel.SoundtrackJumpInspector);
            SubscribeToEditorViewChange(_inspectorPanel.SoundtrackPlaybackEventsInspector);
            SubscribeToEditorViewChange(_mainPanel.SoundtrackEditorListsPanel.SoundtrackLayerList);
            SubscribeToEditorViewChange(_mainPanel.SoundtrackEditorListsPanel.SoundtrackSequenceList);
            SubscribeToEditorViewChange(_mainPanel.SoundtrackEditorListsPanel.SoundtrackJumpList);
            SubscribeToEditorViewChange(_mainPanel.SoundtrackEditorTimelinePanel.SoundtrackPlaybackToolbar);

            SubscribeToOnLayerSelected(_inspectorPanel.SoundtrackFrameContextInspector);
            SubscribeToOnLayerSelected(_inspectorPanel.SoundtrackLayerInspector);
            SubscribeToOnLayerSelected(_mainPanel.SoundtrackEditorTimelinePanel.SoundtrackAudioTimelineElement.WaveformMeshElement);
            SubscribeToOnLayerSelected(_mainPanel.SoundtrackEditorTimelinePanel.SoundtrackAudioTimelineElement.TimelinePlayheadContainer);
            SubscribeToOnLayerSelected(_mainPanel.SoundtrackEditorHeaderPanel.SoundtrackClipInspector);
            SubscribeToOnLayerSelected(_mainPanel.SoundtrackEditorTimelinePanel.SoundtrackJumpTimelineElement);

            SusbcribeToOnJumpSelected(_mainPanel.SoundtrackEditorTimelinePanel.SoundtrackJumpTimelineElement);
            SusbcribeToOnJumpSelected(_inspectorPanel.SoundtrackJumpInspector);

            SubscribeToOnSequenceSelected(_mainPanel.SoundtrackEditorTimelinePanel.SoundtrackJumpTimelineElement);
            SubscribeToOnSequenceSelected(_mainPanel.SoundtrackEditorListsPanel.SoundtrackJumpList);
            SubscribeToOnSequenceSelected(_inspectorPanel.SoundtrackSequenceInspector);
        }

        private void SubscribeToEditorViewChange(ISoundtrackEditorViewUpdateListener listener)
        {
            _mainPanel.SoundtrackEditorHeaderPanel.SoundtrackViewToggle.OnSoundtrackEditorEditView += listener.OnSoundtrackEditorEditView;
            _mainPanel.SoundtrackEditorHeaderPanel.SoundtrackViewToggle.OnSoundtrackEditorTestView += listener.OnSoundtrackEditorTestView;
        }

        private void SubscribeToOnLayerSelected(ISoundtrackLayerSelectListener listener)
        {
            _mainPanel.SoundtrackEditorListsPanel.SoundtrackLayerList.OnElementSelected += listener.OnSoundtrackLayerSelect;
            _mainPanel.SoundtrackEditorListsPanel.SoundtrackLayerList.OnElementUnselected += listener.OnSoundtrackLayerUnselect;
        }

        private void SusbcribeToOnJumpSelected(ISoundtrackJumpSelectListener listener)
        {
            _mainPanel.SoundtrackEditorListsPanel.SoundtrackJumpList.OnElementSelected += listener.OnSoundtrackJumpSelect;
            _mainPanel.SoundtrackEditorListsPanel.SoundtrackJumpList.OnElementUnselected += listener.OnSoundtrackJumpUnselect;
        }

        private void SubscribeToOnSequenceSelected(ISoundtrackSequenceSelectListener listener)
        {
            _mainPanel.SoundtrackEditorListsPanel.SoundtrackSequenceList.OnElementSelected += listener.OnSoundtrackSequenceSelect;
            _mainPanel.SoundtrackEditorListsPanel.SoundtrackSequenceList.OnElementUnselected += listener.OnSoundtrackSequenceUnselect;
        }

        private void SubscribeToTestManipulatorChange(ISoundtrackTestManipulationListener listener)
        {
            _mainPanel.SoundtrackEditorTimelinePanel.SoundtrackAudioTimelineElement.TimelinePlayheadContainer.OnSetSamples += listener.OnSoundtrackPlaybackSetSamples;
            _mainPanel.SoundtrackEditorTimelinePanel.SoundtrackPlaybackToolbar.OnSetSamples += listener.OnSoundtrackPlaybackSetSamples;
            _mainPanel.SoundtrackEditorTimelinePanel.SoundtrackPlaybackToolbar.OnIncrementSamples += listener.OnSoundtrackPlaybackIncrementSamples;
            _mainPanel.SoundtrackEditorTimelinePanel.SoundtrackPlaybackToolbar.OnResumePlayback += listener.OnSoundtrackPlaybackResume;
            _mainPanel.SoundtrackEditorTimelinePanel.SoundtrackPlaybackToolbar.OnPausePlayback += listener.OnSoundtrackPlaybackPause;
            _mainPanel.SoundtrackEditorListsPanel.SoundtrackLayerList.OnSoundtrackLayerVolumeChange += listener.OnSoundtrackLayerVolumeChange;
            _mainPanel.SoundtrackEditorListsPanel.SoundtrackSequenceList.OnSoundtrackSequenceSchedule += listener.OnSoundtrackSequenceSchedule;
            _mainPanel.SoundtrackEditorListsPanel.SoundtrackSequenceList.OnSoundtrackSequenceClear += listener.OnSoundtrackSequenceClear;
        }

        private void Dispose()
        {
            AssemblyReloadEvents.beforeAssemblyReload -= Dispose;
            EditorApplication.update -= UpdateLoop;

            _soundtrackTestPlaybackService?.Dispose();
            _inspectorPanel?.SoundtrackFrameContextInspector?.Dispose();
        }

    }
}