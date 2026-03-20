using UnityEngine;

namespace skner.Soundtrack.Editor
{
    public class SoundtrackJumpFromLineElement : SoundtrackJumpLineElement
    {

        public SoundtrackJumpFromLineElement()
        {
            this.name = "soundtrack-jump-from-line";
            this.AddToClassList("soundtrack-jump-from-line");

            LineCapElement.name = "soundtrack-jump-origin";
            LineCapElement.AddToClassList("soundtrack-jump-origin");
        }

        public override void ApplySoundtrackJumpColor(Color color)
        {
            this.style.backgroundColor = color;
            LineCapElement.style.backgroundColor = color;
        }
    }
}
