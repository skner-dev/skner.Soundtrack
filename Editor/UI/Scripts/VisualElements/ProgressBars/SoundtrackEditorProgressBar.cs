using skner.Soundtrack.Editor.Extensions;
using System.Linq;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackEditorProgressBar : ProgressBar
    {

        public SoundtrackEditorProgressBar(string label) : base()
        {
            this.AddToClassList("soundtrack-editor-progress-bar-container");
            highValue = 1;
            lowValue = 0;

            this.Children().FirstOrDefault()?.AddToClassList("soundtrack-editor-progress-bar");

            var labelElement = this.InsertNew<Label>(index: 0, name: "soundtrack-editor-progress-bar-label", classNames: "soundtrack-editor-progress-bar-label");
            labelElement.text = label;
        }

        public void UpdateValue(float value, string text)
        {
            this.value = value;
            this.title = text;
        }

    }
}
