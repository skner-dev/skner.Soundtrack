using skner.Soundtrack.Editor.Interfaces;
using skner.Soundtrack.Editor.Models;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackJumpBlendElement : VisualElement, ISoundtrackJumpSelectListener
    {

        private SerializedSoundtrackJumpWrapper _selectedSoundtrackJump;

        public SoundtrackJumpBlendElement()
        {
            this.AddToClassList("soundtrack-jump-blend");
            generateVisualContent += OnGenerateVisualContent;
        }

        public void OnSoundtrackJumpSelect(SerializedSoundtrackJumpWrapper selectedSoundtrackJump)
        {
            _selectedSoundtrackJump = selectedSoundtrackJump;
        }

        public void OnSoundtrackJumpUnselect()
        {
            _selectedSoundtrackJump = null;
        }

        private void OnGenerateVisualContent(MeshGenerationContext meshGenerationContext)
        {
            if (_selectedSoundtrackJump == null) return;

            int width = Mathf.RoundToInt(contentRect.width);
            int height = Mathf.RoundToInt(contentRect.height);

            var painter = meshGenerationContext.painter2D;
            painter.strokeGradient = new Gradient
            {
                alphaKeys = new[] { new GradientAlphaKey(0.6f, 0), new GradientAlphaKey(0, 0.8f) },
                colorKeys = new[] { new GradientColorKey(_selectedSoundtrackJump.ColorTagProperty.colorValue, 0) }
            };
            painter.lineWidth = height;

            painter.BeginPath();
            painter.MoveTo(new Vector2(0, height / 2));
            painter.LineTo(new Vector2(width, height / 2));
            painter.Stroke();
        }

    }
}
