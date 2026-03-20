using skner.Soundtrack.Editor.Extensions;
using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class WaveformMeshRenderer : VisualElement, ISoundtrackLayerSelectListener
    {

        private const int PrecomputedResolution = 2048;
        private float[] _amplitudeCache;

        private Label _emptyAudioClipLabel;

        public WaveformMeshRenderer()
        {
            name = "soundtrack-waveform-renderer";
            this.AddToClassList("soundtrack-waveform-renderer");

            _emptyAudioClipLabel = this.AddNew<Label>(name: "soundtrack-waveform-renderer-empty-label", "soundtrack-waveform-renderer-empty-label");
            _emptyAudioClipLabel.text = "No Audio Clip Loaded";

            generateVisualContent += OnGenerateVisualContent;
        }

        ~WaveformMeshRenderer()
        {
            generateVisualContent -= OnGenerateVisualContent;
        }

        public void OnSoundtrackLayerSelect(SerializedSoundtrackLayerWrapper selectedSoundtrackLayer)
        {
            this.Unbind();
            this.TrackCustomProperty<AudioClip>(selectedSoundtrackLayer.AudioClipProperty, (audioClip) =>
            {
                SetAudioClip(audioClip);
            });
        }

        public void OnSoundtrackLayerUnselect()
        {
            this.Unbind();
            SetAudioClip(null);
        }

        private void SetAudioClip(AudioClip audioClip)
        {
            if (audioClip == null) this.AddToClassList("soundtrack-waveform-renderer-empty");
            else this.RemoveFromClassList("soundtrack-waveform-renderer-empty");

            _emptyAudioClipLabel.SetDisplayVisibility(audioClip == null);

            MarkDirtyRepaint();
            ClearAmplitudeCache();
            TryGenerateAmplitudeCache(audioClip);
        }

        private void ClearAmplitudeCache()
        {
            _amplitudeCache = null;
        }

        private void TryGenerateAmplitudeCache(AudioClip audioClip)
        {
            if (audioClip == null) return;

            var channelCount = audioClip.channels;
            int totalSamples = audioClip.samples * channelCount;

            var interleavedSamples = new float[totalSamples - 1];
            audioClip.GetData(interleavedSamples, 0);

            if (interleavedSamples == null || interleavedSamples.Length == 0 || channelCount <= 0) return;

            int totalFrames = interleavedSamples.Length / channelCount;
            _amplitudeCache = new float[PrecomputedResolution];

            float step = (float)totalFrames / PrecomputedResolution;
            int subsampleStep = 50;

            for (int i = 0; i < PrecomputedResolution; i++)
            {
                int startFrame = Mathf.FloorToInt(i * step);
                int endFrame = Mathf.Min(totalFrames, Mathf.FloorToInt((i + 1) * step));
                float max = 0f;

                for (int frame = startFrame; frame < endFrame; frame += subsampleStep)
                {
                    int sampleIndex = frame * channelCount;
                    float abs = Mathf.Abs(interleavedSamples[sampleIndex]);
                    if (abs > max) max = abs;
                }

                _amplitudeCache[i] = max;
            }
        }

        private void OnGenerateVisualContent(MeshGenerationContext meshGenerationContext)
        {
            var painter = meshGenerationContext.painter2D;
            var rect = contentRect;

            if (_amplitudeCache != null)
            {
                DrawAmplitudeWaveform(painter, rect);
            }

            DrawWaveformLine(painter, rect);
        }

        private void DrawAmplitudeWaveform(Painter2D painter, Rect rect)
        {
            int width = Mathf.RoundToInt(rect.width);
            int height = Mathf.RoundToInt(rect.height);

            if (width <= 0 || height <= 0) return;

            painter.strokeColor = EditorGUIUtility.isProSkin ? new Color(0.8f, 0.46f, 0) : new Color(0, 0.45f, 1);
            painter.lineWidth = 2f;

            for (int x = 0; x < width; x++)
            {
                float t = (float)x / (float)width;
                int index = Mathf.Clamp(Mathf.FloorToInt(t * (_amplitudeCache.Length - 1)), 0, _amplitudeCache.Length - 1);

                float max = _amplitudeCache[index];

                float yOffset = max * (height / 1.5f);
                float y1 = (height / 2f) - yOffset;
                float y2 = (height / 2f) + yOffset;

                painter.BeginPath();
                painter.MoveTo(new Vector2(rect.x + x, rect.y + y1));
                painter.LineTo(new Vector2(rect.x + x, rect.y + y2));
                painter.Stroke();
            }
        }

        private void DrawWaveformLine(Painter2D painter, Rect rect)
        {
            painter.strokeColor = EditorGUIUtility.isProSkin ? new Color(1, 0.55f, 0) : new Color(0, 0.35f, 1);
            painter.lineWidth = 2f;

            painter.BeginPath();
            painter.MoveTo(new Vector2(-15, rect.height / 2));
            painter.LineTo(new Vector2(rect.width + 15, rect.height / 2));
            painter.Stroke();
        }

    }

}
