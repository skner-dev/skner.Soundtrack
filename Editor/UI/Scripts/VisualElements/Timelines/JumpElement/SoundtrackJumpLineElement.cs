using skner.Soundtrack.Editor.Extensions;
using UnityEngine;
using UnityEngine.UIElements;

namespace skner.Soundtrack.Editor
{
    public abstract class SoundtrackJumpLineElement : VisualElement
    {

        protected VisualElement LineCapElement { get; private set; }

        protected SoundtrackJumpLineElement()
        {
            this.AddToClassList("soundtrack-jump-line");

            LineCapElement = this.AddNew<VisualElement>(name: "soundtrack-jump-line-cap", classNames: "soundtrack-jump-line-cap");
        }

        public abstract void ApplySoundtrackJumpColor(Color color);

        public void SetInverted(bool inverted)
        {
            if (inverted)
            {
                this.AddToClassList("inverted");
            }
            else
            {
                this.RemoveFromClassList("inverted");
            }
        }

    }
}
