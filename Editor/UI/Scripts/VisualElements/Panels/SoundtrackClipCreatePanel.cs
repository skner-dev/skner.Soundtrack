using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Models;
using skner.Soundtrack.Models;
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackClipCreatePanel : VisualElement
    {

        public event Action<SoundtrackClip> OnSoundtrackClipCreated;

        private const string DROP_LABEL_TEXT = "Drop AudioClip(s) to create a Soundtrack Clip";

        private readonly VisualElement _dragDropArea;
        private readonly Label _label;

        private bool _isDragValid = false;

        public SoundtrackClipCreatePanel()
        {
            name = "soundtrack-clip-drag-panel";
            this.AddToClassList("soundtrack-clip-drag-panel");

            _dragDropArea = this.AddNew<VisualElement>(name: "soundtrack-editor-drag-drop-area", classNames: "soundtrack-editor-drag-drop-area");

            _label = _dragDropArea.AddNew<Label>(name: "soundtrack-editor-drag-drop-label", classNames: "soundtrack-editor-drag-drop-label");
            _label.text = DROP_LABEL_TEXT;

            RegisterDragCallbacks();
        }

        private void RegisterDragCallbacks()
        {
            _dragDropArea.RegisterCallback<DragEnterEvent>(OnDragEnter);
            _dragDropArea.RegisterCallback<DragLeaveEvent>(OnDragLeave);
            _dragDropArea.RegisterCallback<DragUpdatedEvent>(OnDragUpdated);
            _dragDropArea.RegisterCallback<DragPerformEvent>(OnDragPerform);
        }

        private void OnDragEnter(DragEnterEvent evt)
        {
            _isDragValid = IsValidDraggedObject();
            UpdateVisualState();
        }

        private void OnDragLeave(DragLeaveEvent evt)
        {
            _isDragValid = false;
            UpdateVisualState();
        }

        private void OnDragUpdated(DragUpdatedEvent evt)
        {
            _isDragValid = IsValidDraggedObject();

            if (_isDragValid)
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            else
                DragAndDrop.visualMode = DragAndDropVisualMode.Rejected;

            UpdateVisualState();
        }

        private void OnDragPerform(DragPerformEvent evt)
        {
            if (_isDragValid)
            {
                AudioClip[] draggedAudioClips = GetAudioClipsFromDroppedObjects();

                if (draggedAudioClips != null)
                {
                    DragAndDrop.AcceptDrag();
                    CreateAndSaveSoundtrackClip(draggedAudioClips);
                }
            }

            _isDragValid = false;
            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            if (_isDragValid)
            {
                _dragDropArea.AddToClassList("valid-drag");
                _label.AddToClassList("valid-drag");
            }
            else
            {
                _dragDropArea.RemoveFromClassList("valid-drag");
                _label.RemoveFromClassList("valid-drag");
            }
        }

        private bool IsValidDraggedObject()
        {
            if (DragAndDrop.objectReferences == null || DragAndDrop.objectReferences.Length == 0)
                return false;

            return DragAndDrop.objectReferences.All(obj => obj is AudioClip);
        }

        private AudioClip[] GetAudioClipsFromDroppedObjects()
        {
            return DragAndDrop.objectReferences.Cast<AudioClip>().ToArray();
        }

        private void CreateAndSaveSoundtrackClip(AudioClip[] audioClips)
        {
            if (audioClips == null || audioClips.Length == 0) return;

            string defaultName = audioClips.First().name + "_SoundtrackClip";
            string path = EditorUtility.SaveFilePanelInProject(
                "Save Soundtrack Clip",
                defaultName,
                "asset",
                "Choose where to save the new Soundtrack Clip");

            if (!string.IsNullOrEmpty(path))
            {
                var serializedSoundtrackClip = SerializedSoundtrackClip.CreateFromAudioClips(audioClips);

                AssetDatabase.CreateAsset(serializedSoundtrackClip.SoundtrackClip, path);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                OnSoundtrackClipCreated?.Invoke(serializedSoundtrackClip.SoundtrackClip);

                EditorGUIUtility.PingObject(serializedSoundtrackClip.SoundtrackClip);
            }
        }

    }
}
